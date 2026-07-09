using System;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement_NoteApp.Application.Services;
using TaskManagement_NoteApp.Domain.Interfaces;
using TaskManagement_NoteApp.Infrastructure.Data;
using TaskManagement_NoteApp.Infrastructure.Repositories;
using WinFormsApplication = System.Windows.Forms.Application;

namespace TaskManagement_NoteApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            WinFormsApplication.EnableVisualStyles();
            WinFormsApplication.SetCompatibleTextRenderingDefault(false);

            // Set up dependency injection
            var serviceProvider = ConfigureServices();
            
            var mainForm = serviceProvider.GetRequiredService<MainForm>();
            WinFormsApplication.Run(mainForm);
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Register DbContext
            services.AddDbContext<AppDbContext>();

            // Register repositories
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<INoteRepository, NoteRepository>();

            // Register services
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<INoteService, NoteService>();

            // Register forms
            services.AddScoped<MainForm>();

            return services.BuildServiceProvider();
        }
    }
}