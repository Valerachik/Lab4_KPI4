using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;


namespace Shopping_Cart_System.Tests.Properties
{
    public class CartProperties
    {
        // P2 Інваріант
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Cart_keeps_valid_state_after_adds(Product[] products, int qty)
        {
            var cart = new ShoppingCart();

            foreach (var p in products)
                cart.Add(p, qty);

            cart.Items.All(i => i.Quantity >= 1).Should().BeTrue();
            cart.Items.Select(i => i.Product.Id).Should().OnlyHaveUniqueItems();
            cart.TotalPrice().Should().BeGreaterThanOrEqualTo(0m);
        }

        // P4 Різні шляхи
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Add_same_product_twice_equals_adding_sum(Product product, int q1, int q2)
        {
            var twoAdds = new ShoppingCart();
            var oneAdd = new ShoppingCart();

            twoAdds.Add(product, q1);
            twoAdds.Add(product, q2);

            oneAdd.Add(product, q1 + q2);

            twoAdds.Items.Single().Quantity.Should().Be(oneAdd.Items.Single().Quantity);
            twoAdds.TotalPrice().Should().Be(oneAdd.TotalPrice());
        }

        // P6 Метаморфічна
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Double_quantity_doubles_total_price(Product product, int qty)
        {
            var single = new ShoppingCart();
            var doubled = new ShoppingCart();

            single.Add(product, qty);
            doubled.Add(product, qty * 2);

            doubled.TotalPrice().Should().Be(single.TotalPrice() * 2);
        }

        // P1 Туди й назад
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Add_then_remove_new_product_restores_cart_when(
            Product[] products,
            Product newProduct,
            int qty)
        {
            var cart = new ShoppingCart();
            foreach (var p in products.Take(5))
                cart.Add(p, 1);

            bool applicable = cart.Items.All(i => i.Product.Id != newProduct.Id);
            bool ok = true;

            if (applicable)
            {
                var totalBefore = cart.TotalPrice();
                var countBefore = cart.Items.Count;

                cart.Add(newProduct, qty);
                cart.Remove(newProduct.Id);

                ok = cart.TotalPrice() == totalBefore && cart.Items.Count == countBefore;
            }

            return ok.When(applicable);
        }

        // P8 Перевірка винятку
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Remove_missing_product_throws_when(Product[] products, Product missing)
        {
            var cart = new ShoppingCart();
            foreach (var p in products.Take(5))
                cart.Add(p, 1);

            bool applicable = cart.Items.All(i => i.Product.Id != missing.Id);
            bool ok = true;

            if (applicable)
            {
                Action act = () => cart.Remove(missing.Id);
                act.Should().Throw<InvalidOperationException>();
            }

            return ok.When(applicable);
        }
    }
}
