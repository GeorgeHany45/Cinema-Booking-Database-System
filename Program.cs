using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal static class Program
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var serviceCollection = new ServiceCollection();

            // Register your services and forms here
            serviceCollection.AddSingleton<Form1>();
            serviceCollection.AddTransient<BookingForm>();
            // Register the BookingForm
            serviceCollection.AddSingleton<BookingService>();  // Register the BookingService for dependency injection

            // Build the provider and set it globally
            ServiceProvider = serviceCollection.BuildServiceProvider();

            // Initialize and run the application
            ApplicationConfiguration.Initialize();
            Application.Run(ServiceProvider.GetRequiredService<Form1>());
        }
    }
}
