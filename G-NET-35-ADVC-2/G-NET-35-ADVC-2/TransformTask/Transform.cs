using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_ADVC_2.TransformTask
{
    internal static class Transform
    {
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
        {
            List<TResult> result = new List<TResult>();

            foreach (var product in products)
            {
                result.Add(transformer(product));
            }

            return result;
        }
    }
}
