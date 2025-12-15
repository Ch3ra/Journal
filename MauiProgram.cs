using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using JournalApp.Data;
using JournalApp.Services;
using System.IO;

namespace JournalApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Database setup
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
		builder.Services.AddDbContext<AppDbContext>(options =>
			options.UseSqlite($"Data Source={dbPath}"));

		// Register services
		builder.Services.AddSingleton<SecurityService>();
		builder.Services.AddSingleton<DatabaseService>();

		// Register ViewModels
		builder.Services.AddTransient<ViewModels.LoginViewModel>();
		builder.Services.AddTransient<ViewModels.MainViewModel>();
		builder.Services.AddTransient<ViewModels.EntryDetailViewModel>();

		// Register Views
		builder.Services.AddTransient<Views.LoginPage>();
		builder.Services.AddTransient<Views.MainPage>();
		builder.Services.AddTransient<Views.EntryDetailPage>();

		var app = builder.Build();

		// Initialize database
		using (var scope = app.Services.CreateScope())
		{
			try
			{
				var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
				
				// Check if database exists and has old schema (no Name column)
				var databasePath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
				if (File.Exists(databasePath))
				{
					try
					{
						// Try to query Users table to check if Name column exists
						var testUser = dbContext.Users.FirstOrDefault();
						if (testUser != null)
						{
							// Check if Name property is accessible (schema check)
							var nameValue = testUser.Name;
							// If we get here and name is empty or null, it might be old schema
							// But if it throws, the column doesn't exist
						}
					}
					catch
					{
						// Schema mismatch - delete and recreate
						try
						{
							dbContext.Database.EnsureDeleted();
							System.Diagnostics.Debug.WriteLine("Database schema mismatch. Recreating database...");
						}
						catch
						{
							// If EnsureDeleted fails, try deleting file directly
							File.Delete(databasePath);
							System.Diagnostics.Debug.WriteLine("Deleted old database file...");
						}
					}
				}
				
				// Ensure database is created with correct schema
				dbContext.Database.EnsureCreated();
				System.Diagnostics.Debug.WriteLine("Database initialized successfully.");
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
				// Try to delete and recreate on any error
				try
				{
					var databasePath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
					if (File.Exists(databasePath))
					{
						File.Delete(databasePath);
						System.Diagnostics.Debug.WriteLine("Deleted corrupted database. Will recreate on next access.");
					}
				}
				catch { }
			}
		}

		return app;
	}
}
