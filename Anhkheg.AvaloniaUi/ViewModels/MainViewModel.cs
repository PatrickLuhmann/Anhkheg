using System;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Anhkheg.AvaloniaUi.ViewModels;

public partial class MainViewModel : ViewModelBase, IRecipient<VehicleSelectedMessage>
{
	// Properties

	[ObservableProperty]
	private string _greeting;

	[ObservableProperty]
	private VehicleListViewModel _listOfVehicles;

	[ObservableProperty]
	private VehicleViewModel? _vehicleToView;

	// Public methods

	// Handler for IRecipient<VehicleSelectedMessage>
	public void Receive(VehicleSelectedMessage message)
	{
		if (message.Vehicle is null)
		{
			System.Diagnostics.Trace.WriteLine($"MainViewModel.Receive: <null>");
			VehicleToView = null;
		}
		else
		{
			System.Diagnostics.Trace.WriteLine($"MainViewModel.Receive: {message.Vehicle.Name}");
			// TODO: Check for valid name? Or will VVM handle that?
			// TODO: VVM needs the service so that it can manipulate the database.
			// TODO: Is there a need for a factory here? I don't think so.
			VehicleToView = message.Vehicle;
		}
	}

	public MainViewModel(IServiceProvider serviceProvider)
	{
		Greeting = "This is using Greeting";

		// We must be ready to receive messages before instantiating VehicleListViewModel
		// because it will send us a "selected" message if there is at least one vehicle.
		IsActive = true;

		// We always start with the list of vehicles.
		ListOfVehicles = serviceProvider.GetRequiredService<VehicleListViewModel>();
	}

	// Default ctor needed for XAML preview.
	public MainViewModel()
	{
		Greeting = "This is the default ctor";
		ListOfVehicles = new VehicleListViewModel();
		VehicleToView = new();
	}
}