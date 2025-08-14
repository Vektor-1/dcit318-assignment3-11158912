namespace Inventor_Records
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "inventory.json");

            var app = new InventoryApp(filePath);

            Console.WriteLine("Seeding sample data...");
            app.SeedSampleData();
            app.SaveData();

            Console.WriteLine("\n--- New Session ---");
            var newApp = new InventoryApp(filePath);
            newApp.LoadData();
            newApp.PrintAllItems();
        }
    }
}
