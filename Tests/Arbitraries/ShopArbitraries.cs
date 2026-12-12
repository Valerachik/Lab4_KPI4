using FsCheck;
using FsCheck.Fluent;
using Shopping_Cart_System.Domain;
using System;

namespace Shopping_Cart_System.Tests.Arbitraries
{
    public static class ShopArbitraries
    {
        private static Gen<string> NonEmptyAlphaString()
     => Gen.Choose(1, 10).Select(n => $"P{n}");

        public static Arbitrary<Product> Product()
        {
            var gen = from id in NonEmptyAlphaString()
                      from name in Gen.Elements("Apple", "Milk", "Bread", "Coffee", "Tea")
                      from price in Gen.Choose(0, 100_000).Select(c => c / 100m)
                      select new Product(id, name, price);

            return Arb.From(gen);
        }

        public static Arbitrary<int> Quantity()
            => Arb.From(Gen.Choose(1, 50));

        public static Arbitrary<CartItem> CartItem()
        {
            var gen = from product in Product().Generator
                      from quantity in Quantity().Generator
                      select new CartItem(product, quantity);

            return Arb.From(gen);
        }
    }
}
