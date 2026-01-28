using ConsoleDolgozat.Models;

namespace ConsoleDolgozat.Services;

public class ReportService
{
    public void TopCustomer(Data data)
    {
        var topCustomer = data.orders.GroupBy(o => o.customer_id)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalSpent = g.Sum(o => o.total)
            })
            .MaxBy(c => c.TotalSpent);

        var customerName = data.customers
            .FirstOrDefault(c => c.customer_id == topCustomer.CustomerId)?.name;

        Console.Clear();    
        Console.WriteLine($"A legtöbbet vásárló ügyfelünk: {customerName}, {topCustomer.TotalSpent} forintot költött. ");
    }

    public void MostSoldProduct(Data data)
    {
        var itemSales = new Dictionary<int, int>();
        foreach (var order in data.orders)
        {
            foreach (var item in order.items)
            {
                if (itemSales.ContainsKey(item.part_id))
                {
                    itemSales[item.part_id] += item.quantity;

                }
                else
                {
                    itemSales[item.part_id] = item.quantity;
                }
            }
        }
        var mostSoldP = itemSales.MaxBy(i => i.Value);
        var mostSPName = data.parts
            .FirstOrDefault(p => p.part_id == mostSoldP.Key)?.name;

        Console.Clear();
        Console.WriteLine($"A legtöbbet eladott termék:{mostSPName}, {mostSoldP.Value} eladott darab. ");

    }

    public void PaymentMethods(Data data)
    {
        var paymentMethods = data.orders
            .GroupBy(o => o.payment_method)
            .Select(g => new
            {
                PaymentMethod = g.Key,
                Count = g.Count(),
                Sum = g.Sum(o => o.total)
            }).OrderByDescending(p => p.Count);

        Console.Clear();
        Console.WriteLine("Fizetési mód: \t tranzakciók száma: \t össz érték:");

        foreach (var pM in paymentMethods)
        {
            Console.WriteLine($"{pM.PaymentMethod, -25} {pM.Count, -15} {pM.Sum, -0}");
        }
    }
    public void ShippingMethods(Data data)
    {
        var shippingMethods = data.orders
            .GroupBy(o => o.shipping_method)
            .Select(g => new
            {
                ShippingMethod = g.Key,
                Count = g.Count(),
                Sum = g.Sum(o => o.total)
            }).OrderByDescending(p => p.Count);

        Console.Clear();
        Console.WriteLine($"{"Szállítási mód:", -18} {"tranzakciók száma:", -20} össz érték:");

        foreach (var sM in shippingMethods)
        {
            Console.WriteLine($"{sM.ShippingMethod,-25} {sM.Count,-15} {sM.Sum,-0}");
        }
    }

}
