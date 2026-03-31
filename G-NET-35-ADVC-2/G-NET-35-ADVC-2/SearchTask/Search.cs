using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_ADVC_2.SearchTask
{
    internal static class Search
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> func)
        {
            List<Product> result = new List<Product>();
            foreach (Product product in products)
            {
                if (func.Invoke(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
    }
}
