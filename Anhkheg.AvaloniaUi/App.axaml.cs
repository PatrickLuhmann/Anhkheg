using System;
using System.IO;
using Anhkheg.AvaloniaUi.ViewModels;
using Anhkheg.AvaloniaUi.Views;
using Anhkheg.JSON;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;

namespace Anhkheg.AvaloniaUi;

public partial class App : Application
{
	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		// Get the build environment from the environment variable.
		var buildEnv = Environment.GetEnvironmentVariable("BUILD_ENVIRONMENT");

		// Create the path to the directory that will hold the Anhkheg database file.
		string dbPath = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"NerdyNeutrino",
			"Anhkheg");
		if (buildEnv == "Development")
			dbPath = Path.Combine(dbPath, ".development");

		// If this directory does not exist, create it.
		if (!Directory.Exists(dbPath))
		{
			System.Diagnostics.Trace.WriteLine($"Directory {dbPath} does not exist. Creating it.");
			Directory.CreateDirectory(dbPath);
		}
		else
		{
			System.Diagnostics.Trace.WriteLine($"Directory {dbPath} already exists.");
		}

		// Dependency Injection
		var services = new ServiceCollection();

		// TODO: Entity Framework Core stuff
		//dbPath = Path.Combine(dbPath, "anhkheg.db");
		//System.Diagnostics.Trace.WriteLine($"  Database: {dbPath}");

		// Services
		// TODO: Replace JSON with efcore.
		dbPath = Path.Combine(dbPath, "anhkheg.json");
		System.Diagnostics.Trace.WriteLine($"  Database: {dbPath}");

		// TODO: Is this the correct way? I found this online.
		// TODO: What about a factory? Is this the same thing?
		services.AddSingleton(p => ActivatorUtilities.CreateInstance<AnhkhegService>(p, dbPath));

		// ViewModels
		services.AddSingleton<MainViewModel>();
		services.AddSingleton<VehicleListViewModel>();
		// TODO: Is this only needed by the previewer?
		//       If not, then should it be Transient so that it will be different each time?
		services.AddSingleton<VehicleViewModel>();

		// Views
		services.AddTransient<MainWindow>();

		// Build the service provider.
		var provider = services.BuildServiceProvider();

		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			desktop.MainWindow = provider.GetRequiredService<MainWindow>();
		}

		base.OnFrameworkInitializationCompleted();
	}
}