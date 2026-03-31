using G_NET_35_ADVC_2.FilterTask;
using G_NET_35_ADVC_2.ReportTask;
using G_NET_35_ADVC_2.SearchTask;
using G_NET_35_ADVC_2.TransformTask;

namespace G_NET_35_ADVC_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ProductRepository.GetProducts();
            
            #region SearchTask
            var electronics = Search.SearchProducts(products, p => p.Category == "Electronics");
            var cheapProducts = Search.SearchProducts(products, p => p.Price < 50);
            var inStock = Search.SearchProducts(products, p => p.Stock > 0);
            var clothingUnder100 = Search.SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100);
            ProductRepository.PrintProducts("Electronics:", electronics);
            ProductRepository.PrintProducts("Under $50:", cheapProducts);
            ProductRepository.PrintProducts("In Stock:", inStock);
            ProductRepository.PrintProducts("Clothing Under $100:", clothingUnder100);
            #endregion
            
            #region ReportTask
            Console.WriteLine("\n--- Short Report ---");
            Report.PrintReport(products, p =>
            {
                Console.WriteLine($"{p.Name} - ${p.Price}");
            });

            Console.WriteLine("\n--- Detailed Report ---");

            Report.PrintReport(products, p =>
            {
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            });
            #endregion
            
            #region TransformTask
            Console.WriteLine("\n--- Summary List ---");
            
            var summary = Transform.TransformProducts(products, p => $"{p.Name} (${p.Price})");

            foreach (var item in summary)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n--- Price Labels ---");

            var labels = Transform.TransformProducts(products, p => p.Price > 100 ? "Expensive!" : "Affordable");

            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"{products[i].Name}: {labels[i]}");
            }
            #endregion
            

            #region FilterTask
            Console.WriteLine("\n--- Low-Stock Alert ---");
            
            var lowStockProducts = Filter.FilterProducts(products, p => p.Stock < 20);

            foreach (var p in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
            #endregion
        }
    }
}
