using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_ADVC_2.ReportTask
{
    internal static class Report
    {
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var product in products)
            {
                action(product);
            }
        }
    }
}
