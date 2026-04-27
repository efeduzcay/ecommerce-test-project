using ECommerceApp.Core;

Console.WriteLine("=== E-Commerce Demo ===\n");

// 1. Create products
var laptop   = new Product(1, "Laptop",    15000m, 10);
var mouse    = new Product(2, "Mouse",       250m, 50);
var keyboard = new Product(3, "Keyboard",    500m, 30);

Console.WriteLine("Available Products:");
Console.WriteLine(laptop);
Console.WriteLine(mouse);
Console.WriteLine(keyboard);

// 2. Build cart
var cart = new Cart();
cart.AddItem(laptop, 1);
cart.AddItem(mouse,  2);
cart.AddItem(laptop, 1);   // BUG B1: will add duplicate instead of qty→2

Console.WriteLine($"\n--- Cart (ItemCount = {cart.ItemCount}) ---");
Console.WriteLine(cart);

// 3. Show totals
Console.WriteLine($"\nTotal (no discount):   {cart.GetTotal():C2}");
Console.WriteLine($"Total (10% discount):  {cart.GetTotal(10):C2}");  // BUG B2: will show same as above

// 4. Place order
var orderService = new OrderService();
Console.WriteLine("\n--- Placing Order ---");
var orderMsg = orderService.PlaceOrder(cart);
Console.WriteLine(orderMsg);

// 5. Process payment
Console.WriteLine("\n--- Processing Payment ---");
var paymentMsg = orderService.ProcessPayment(cart.GetTotal());
Console.WriteLine(paymentMsg);

Console.WriteLine($"\nFinal Status: {orderService}");
