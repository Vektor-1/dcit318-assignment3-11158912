using System;

namespace WareHouse_Management_System
{
    public class Program
    {
        public static void Main()
        {
            WareHouseManager manager = new WareHouseManager();
            manager.SeedData();

            Console.WriteLine("---- Grocery Items ----");
            manager.PrintAllItems(manager.GetGroceriesRepo());

            Console.WriteLine("---- Electronic Items ----");
            manager.PrintAllItems(manager.GetElectronicsRepo());


            try
            {
                manager.GetGroceriesRepo().AddItem(new GroceryItem(101, "Bananas", 25, DateTime.Now.AddDays(7)));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Duplicate Error: {ex.Message}");
            }

            try
            {
                manager.GetElectronicsRepo().RemoveItem(999);
            }
            catch (ItemNotFoundException ex)
            {
                Console.WriteLine($"Remove Error: {ex.Message}");
            }

            try
            {
                manager.GetElectronicsRepo().UpdateQuantity(1, -5);
            }
            catch (InvalidQualityException ex)
            {
                Console.WriteLine($"Quantity Error: {ex.Message}");
            }
        }
    }
}