using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Windows.Forms;

namespace ERP.UI.WinForms
{
    internal static class Program
    {
        //public static IServiceProvider Services { get; private set; } = default!;

        [STAThread]
        static void Main()
        {
            //ApplicationConfiguration.Initialize();

            //// Load configuration (appsettings.json)
            //var config = new ConfigurationBuilder()
            //    .SetBasePath(AppContext.BaseDirectory)
            //    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            //    .Build();

            //// Serilog setup
            //var logPath = config["Logging:LogFilePath"] ?? "logs\\erp-app-.log";
            //Log.Logger = new LoggerConfiguration()
            //    .WriteTo.File(logPath, rollingInterval: RollingInterval.Day)
            //    .CreateLogger();

            //// DI container
            //var services = new ServiceCollection();

            //services.AddSingleton<IConfiguration>(config);

            //services.AddLogging(lb =>
            //{
            //    lb.ClearProviders();
            //    lb.AddSerilog(dispose: true);
            //});

            // TODO: Step 2 we will register Infrastructure + Application services here
            // TODO: Step 3 we will register forms/presenters here

            //Services = services.BuildServiceProvider();

            // For now keep your current startup:
            Application.Run(new Forms.frmMain());
            // Later we will do:
            // var main = Services.GetRequiredService<Forms.frmMain>();
            // Application.Run(main);
        }
    }
}
