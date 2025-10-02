using System;

namespace Winkelwagen
{
    internal class Program
    {
        // Zet de cart als een veld zodat handler method toegang heeft
        private static ShoppingCart cart;

        static void Main(string[] args)
        {
            cart = new ShoppingCart();

            // Abonneren met een method in plaats van lambda
            cart.ProductAdded += Cart_ProductAdded;

            cart.AddProduct(new Product("Laptop", 999.99m));
            cart.AddProduct(new Product("Muis", 25.50m));
            cart.AddProduct(new Product("Toetsenbord", 45.75m));

            Console.WriteLine("Klaar. Druk op een toets om te sluiten...");
            Console.ReadKey();
        }

        // De event handler-methode
        private static void Cart_ProductAdded(Product product)
        {
            Console.WriteLine($"Product toegevoegd: {product.Name} voor {product.Price:C}");
            Console.WriteLine($"Bijgewerkt totaal: {cart.Total:C}");
            Console.WriteLine();
        }
    }
}
