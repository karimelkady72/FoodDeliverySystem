using System.Net;
using System.Text;
using System.Text.Json;

namespace FoodDeliverySystem.WebUI;

public static class WebServer
{
    public static void Start()
    {
        var facade = new OrderFacade();
        var listener = new HttpListener();
        string url = "http://localhost:5050/";
        listener.Prefixes.Add(url);
        listener.Start();

        Console.WriteLine($"GUI Running at: {url}");
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch { }

        while (true)
        {
            var context = listener.GetContext();
            var request = context.Request;
            var response = context.Response;

            if (request.HttpMethod == "POST" && request.Url?.AbsolutePath == "/api/order")
            {
                using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                var body = reader.ReadToEnd();
                var data = JsonSerializer.Deserialize<OrderRequestDto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

                var category = data.Category == "Healthy" ? MealCategory.Healthy : MealCategory.FastFood;
                IMenuComponent item = facade.CreateMealFromCategory(category);

                if (data.ExtraCheese) item = facade.AddExtraCheese(item);
                if (data.ExtraTomya) item = facade.AddExtraTomya(item);
                if (data.LargeSize) item = facade.UpgradeToLarge(item);
                if (data.SpicySauce) item = facade.AddSpicySauce(item);

                IPaymentStrategy payment = data.Payment switch
                {
                    "CreditCard" => new CreditCardPaymentStrategy("Customer", "4111222233334444"),
                    "MobileWallet" => new MobileWalletPaymentStrategy("01000000000"),
                    _ => new CashPaymentStrategy()
                };

                IDiscountStrategy discount = data.Discount switch
                {
                    "Percent10" => new PercentageDiscountStrategy(10),
                    "Fixed20" => new FixedAmountDiscountStrategy(20),
                    _ => new NoDiscountStrategy()
                };

                var order = facade.PlaceCompleteOrder(item, data.Address, payment, discount, data.Notes);
                var result = new
                {
                    summary = facade.FormatOrderSummary(order),
                    totalOrders = facade.GetAllOrders().Count
                };

                byte[] jsonBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(result));
                response.ContentType = "application/json; charset=utf-8";
                response.OutputStream.Write(jsonBytes, 0, jsonBytes.Length);
                response.Close();
            }
            else
            {
                byte[] htmlBytes = Encoding.UTF8.GetBytes(GetHtmlPage());
                response.ContentType = "text/html; charset=utf-8";
                response.OutputStream.Write(htmlBytes, 0, htmlBytes.Length);
                response.Close();
            }
        }
    }

    private record OrderRequestDto(
        string Category,
        bool ExtraCheese,
        bool ExtraTomya,
        bool LargeSize,
        bool SpicySauce,
        string Address,
        string Notes,
        string Payment,
        string Discount
    );

    private static string GetHtmlPage() => """
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<title>Food Delivery System</title>
<style>
  body { font-family: Segoe UI, sans-serif; background: #f4f6f9; display: flex; justify-content: center; padding: 30px; }
  .card { background: #fff; padding: 25px; border-radius: 12px; width: 420px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); }
  h2 { margin-top: 0; color: #222; text-align: center; }
  label { display: block; margin-top: 12px; font-weight: 600; font-size: 14px; }
  select, input { width: 100%; padding: 8px; margin-top: 5px; border: 1px solid #ccc; border-radius: 6px; box-sizing: border-box; }
  .checks { display: grid; grid-template-columns: 1fr 1fr; gap: 6px; margin-top: 8px; }
  .checks label { font-weight: normal; margin: 0; display: flex; align-items: center; gap: 6px; }
  .checks input { width: auto; margin: 0; }
  button { width: 100%; margin-top: 18px; padding: 10px; background: #2563eb; color: #fff; border: none; border-radius: 8px; font-size: 16px; cursor: pointer; }
  button:hover { background: #1d4ed8; }
  .result { margin-top: 16px; padding: 12px; background: #ecfdf5; border: 1px solid #10b981; border-radius: 8px; display: none; font-size: 14px; line-height: 1.6; }
</style>
</head>
<body>
<div class="card">
  <h2>Food Delivery System</h2>
  
  <label>Meal Category (Factory)</label>
  <select id="category">
    <option value="FastFood">Fast Food</option>
    <option value="Healthy">Healthy</option>
  </select>

  <label>Add-ons (Decorator)</label>
  <div class="checks">
    <label><input type="checkbox" id="cheese"> Extra Cheese</label>
    <label><input type="checkbox" id="tomya"> Extra Tomya</label>
    <label><input type="checkbox" id="large"> Large Size</label>
    <label><input type="checkbox" id="spicy"> Spicy Sauce</label>
  </div>

  <label>Delivery Address (Builder)</label>
  <input type="text" id="address" value="Cairo - Nasr City">

  <label>Notes</label>
  <input type="text" id="notes" value="Extra napkins">

  <label>Discount (Strategy)</label>
  <select id="discount">
    <option value="Percent10">10% Percentage Discount</option>
    <option value="Fixed20">20 EGP Fixed Discount</option>
    <option value="None">No Discount</option>
  </select>

  <label>Payment Method (Strategy)</label>
  <select id="payment">
    <option value="Cash">Cash on Delivery</option>
    <option value="CreditCard">Credit Card</option>
    <option value="MobileWallet">Mobile Wallet</option>
  </select>

  <button onclick="submitOrder()">Place Order</button>
  <div class="result" id="result"></div>
</div>

<script>
async function submitOrder() {
  const payload = {
    category: document.getElementById('category').value,
    extraCheese: document.getElementById('cheese').checked,
    extraTomya: document.getElementById('tomya').checked,
    largeSize: document.getElementById('large').checked,
    spicySauce: document.getElementById('spicy').checked,
    address: document.getElementById('address').value,
    notes: document.getElementById('notes').value,
    discount: document.getElementById('discount').value,
    payment: document.getElementById('payment').value
  };

  const res = await fetch('/api/order', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });

  const data = await res.json();
  const box = document.getElementById('result');
  box.style.display = 'block';
  box.innerHTML = `<strong>Order Confirmed!</strong><br>${data.summary}<br><strong>Total Orders Stored (Singleton):</strong> ${data.totalOrders}`;
}
</script>
</body>
</html>
""";
}