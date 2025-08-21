using AnaliseDeVenda2.Entities;
using System.Globalization;
using System.Linq.Expressions;

Console.WriteLine("Entre o caminho do arquivo: ");
string path = Console.ReadLine();

List<Sale> sales = new List<Sale>();

try
{
    using (StreamReader sr = File.OpenText(path))
    {
        while (!sr.EndOfStream)
        {
            string line = sr.ReadLine();
            string[] vect = line.Split(",");
            int month = int.Parse(vect[0]);
            int year = int.Parse(vect[1]);
            string seller = vect[2];
            int items = int.Parse(vect[3]);
            double total = double.Parse(vect[4], CultureInfo.InvariantCulture);
            sales.Add(new Sale(month, year, seller, items, total));
        }
    }
}
catch
{
    Console.WriteLine("O sistema não pode encontrar o arquivo especificado");
}

HashSet<string> sellers = new HashSet<string>();
foreach(Sale sale in sales)
{
    sellers.Add(sale.Seller);
}

Dictionary<string, double> sellerTotal = new Dictionary<string, double>();


foreach (string seller in sellers) {
    var total = sales.Where(s => s.Seller == seller).Sum(s => s.Total);
    sellerTotal[seller] = total;
        }

foreach(KeyValuePair<string, double> item in sellerTotal)
{
    Console.WriteLine(item.Key + ": " + item.Value);
}