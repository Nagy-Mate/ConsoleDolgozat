namespace ConsoleDolgozat.Models;

public class Data
{
    public DateTime export_date { get; set; }
    public string shop_name { get; set; }
    public Customer[] customers { get; set; }
    public Part[] parts { get; set; }
    public Order[] orders { get; set; }
    public Summary summary { get; set; } 

}
