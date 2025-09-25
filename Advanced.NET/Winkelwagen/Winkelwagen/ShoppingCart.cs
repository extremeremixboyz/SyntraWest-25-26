using System;
using System.Collections.Generic;

namespace Winkelwagen
{
    internal class ShoppingCart
    {
        // 1) Delegate zoals gevraagd: void returntype en één Product-parameter
        public delegate void ProductAddedHandler(Product product);

        // 2) Event gebaseerd op die delegate
        public event ProductAddedHandler? ProductAdded;

        // 3) Decimal veld genaamd Total (je vroeg expliciet een veld, niet een property)
        public decimal Total;

        // Optionele interne opslag (niet strikt gevraagd, maar praktisch)
        private readonly List<Product> _products = new();

        // 4) AddProduct: voegt toe, werkt Total bij en activeert event
        public void AddProduct(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));

            // Bewaar product (optioneel)
            _products.Add(product);

            // Update totaal
            Total += product.Price;

            // Activeer het event. Gebruik null-conditional invoke (sinds C# 6) — kort en thread-safe.
            // Dit roept alle geabonneerde handlers aan als er abonnees zijn.
            ProductAdded?.Invoke(product);
        }
    }
}
