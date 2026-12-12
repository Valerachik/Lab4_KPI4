using FluentAssertions;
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


    public class RepositoryProperties
    {
        // P5 Оракул
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void SaveCart_via_service_matches_direct_save(Product[] products)
        {
            var serviceRepo = new InMemoryCartRepository();
            var directRepo = new InMemoryCartRepository();
            var service = new CartService(serviceRepo);
            var cart = new ShoppingCart();

            foreach (var p in products)
                cart.Add(p, 1);

            service.SaveCart(cart);
            directRepo.Save(cart);

            serviceRepo.All().Should().BeEquivalentTo(directRepo.All());
        }
    }

}
