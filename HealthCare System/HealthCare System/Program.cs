using System;

namespace HealthCare_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            HealthSystemApp app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();

            app.PrintPrescriptionsForPatient(1);
        }
    }
}