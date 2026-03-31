using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_ADVC_2.FilterTask
{
    internal static class Filter
    {
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> result = new List<Product>();

            foreach (var product in products)
            {
                if (predicate(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }
    }
}
