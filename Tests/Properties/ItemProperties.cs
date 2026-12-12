using FluentAssertions;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;
using FsCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;


namespace Shopping_Cart_System.Tests.Properties
{

    public class ItemProperties
    {
        // P1 Туди й назад
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Increase_then_decrease_restores_quantity(CartItem item, int delta)
        {
            int start = item.Quantity;

            item.Increase(delta);
            item.Decrease(delta);

            item.Quantity.Should().Be(start);
        }

        // P2 Інваріант
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property Decrease_keeps_quantity_positive_when(CartItem item, int amount)
        {
            bool applicable = amount < item.Quantity;
            bool ok = true;

            if (applicable)
            {
                item.Decrease(amount);
                ok = item.Quantity >= 1;
            }

            return ok.When(applicable);
        }

        // P8 Перевірка винятку
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Constructor_non_positive_quantity_throws(Product product, NonNegativeInt qty)
        {
            Action act = () => new CartItem(product, -qty.Get);

            act.Should().Throw<ArgumentException>();
        }
    }

}
