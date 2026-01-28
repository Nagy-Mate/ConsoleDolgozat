using ConsoleDolgozat.Services;

var fileService = new FileService();
var reportService = new ReportService();

var data = fileService.ReadFile();

var running = true;
while (running)
{
    Console.Write("\nLegtöbbet vásárló[1], Legtöbbet eladott termék[2], Fizetési Módok[3], Szállítási Módok[4], Kilép[0]: ");
    var checkChoice = int.TryParse(Console.ReadLine(), out int choice);
    if (checkChoice)
    {
        switch (choice)
        {
            case 0:
                running = false;
                break;
            case 1:
                reportService.TopCustomer(data);
                break;
            case 2:
                reportService.MostSoldProduct(data);
                break;
            case 3:
                reportService.PaymentMethods(data);
                break;
            case 4:
                reportService.ShippingMethods(data);
                break;
            default:
                Console.WriteLine("Hibás bemenet!");
                break;
        }
    }
}
