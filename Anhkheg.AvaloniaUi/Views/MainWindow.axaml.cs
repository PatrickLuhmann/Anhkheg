using System;
using Anhkheg.AvaloniaUi.ViewModels;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Anhkheg.AvaloniaUi.Views;

public partial class MainWindow : Window
{
	public MainWindow()
	{
		InitializeComponent();
	}

	public MainWindow(IServiceProvider serviceProvider)
	{
		InitializeComponent();

		// Dependency Injection
		DataContext = serviceProvider.GetRequiredService<MainViewModel>();
	}
}