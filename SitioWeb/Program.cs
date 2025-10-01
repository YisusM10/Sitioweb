using SitioWeb.Utils;
using SitioWeb.Models;
using System.Data.SqlClient;

 class Programl
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Arrancando...");
        try
        {
            var connectionString = "Server=JESUS-MOTA\\SQLEXPRESS03;Database=SitioWeb;Trusted_Connection=True;";
            var generator = new SiteGenerator(connectionString);
            await generator.GenerateAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex);
        }
        Console.WriteLine("Terminé.");
    }

}
