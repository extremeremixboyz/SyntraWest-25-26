using System;

namespace Winkelwagen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Maak een instantie van ShoppingCart
            var cart = new ShoppingCart();

            // Abonneer op het ProductAdded event.
            // Omdat onze delegate alleen 'Product' doorgeeft, gebruiken we een lambda.
            cart.ProductAdded += (product) =>
            {
                Console.WriteLine($"Product toegevoegd: {product.Name} voor {product.Price:C}");
                // We gebruiken hier direct 'cart.Total' omdat 'cart' in scope is
                Console.WriteLine($"Bijgewerkt totaal: {cart.Total:C}");
                Console.WriteLine();
            };

            // Voeg verschillende producten toe
            cart.AddProduct(new Product("Laptop", 999.99m));
            cart.AddProduct(new Product("Muis", 25.50m));
            cart.AddProduct(new Product("Toetsenbord", 45.75m));

            Console.WriteLine("Klaar. Druk op een toets om te sluiten...");
            Console.ReadKey();
        }
    }
}
