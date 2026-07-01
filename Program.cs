using Cer_House.Properties;

namespace Cer_House
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
           // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Application.Run(new LogIn());
            Application.Run(new Admin());
            // Application.Run(new user());
            // Application.Run(new Rent_car());
            // Application.Run(new Sell_car());
            // Application.Run(new Buy_car());
            // Application.Run(new Payment());
            Application.Run(new Vehicle());
        }
    }
}