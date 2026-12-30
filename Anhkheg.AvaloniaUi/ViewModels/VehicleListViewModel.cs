using System;
using System.Collections.ObjectModel;
using System.Linq;
using Anhkheg.Domain.Models;
using Anhkheg.JSON;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Anhkheg.AvaloniaUi.ViewModels;

// Definition of the messages that this view model sends out.
public record VehicleSelectedMessage(VehicleViewModel Vehicle);

public partial class VehicleListViewModel : ViewModelBase
{
	// Properties

	[ObservableProperty]
	private string _greeting = "This is VehicleListViewModel";

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddVehicleCommand))]
	private string? _newVehicleName;

	public ObservableCollection<VehicleViewModel> Vehicles { get; } = [];

	// Private data members

	private AnhkhegService _ourService;

	private VehicleViewModel? _selectedVehicle = null;

	// Commands

	private bool CanAddVehicle() => !string.IsNullOrWhiteSpace(NewVehicleName);

	[RelayCommand(CanExecute = nameof(CanAddVehicle))]
	private void AddVehicle()
	{
		// Create a new vehicle in the database.
		// TODO: Make this async because that's what database access usually is.
		// TODO: Handle duplicate name case.
		var newVehicle = _ourService.CreateVehicle(NewVehicleName);
		System.Diagnostics.Trace.WriteLine($"New VehicleData.Name: {newVehicle.Name}");

		// Add it to our collection.
		Vehicles.Add(new(newVehicle, _ourService));

		// Clear the input for the next one.
		NewVehicleName = null;

		// TODO: Make this the selected vehicle?
	}

	[RelayCommand]
	private void RemoveVehicle(VehicleViewModel item)
	{
		// Remove from our collection.
		Vehicles.Remove(item);

		// Delete from the database.
		_ourService.DeleteVehicle(item.Name);

		// If the vehicle being removed was the selected vehicle,
		// clear the selected vehicle.
		if (item == _selectedVehicle)
			WeakReferenceMessenger.Default.Send(new VehicleSelectedMessage(null));
	}

	[RelayCommand]
	private void SelectVehicle(VehicleViewModel item)
	{
		_selectedVehicle = item;

		// Inform others that a vehicle has been selected.
		WeakReferenceMessenger.Default.Send(new VehicleSelectedMessage(_selectedVehicle));
	}

	public VehicleListViewModel(IServiceProvider serviceProvider)
	{
		// TODO: Get the factory when we add efcore support.
		// TODO: Will we do the Migrate() here or in MainViewModel?

		_ourService = serviceProvider.GetRequiredService<AnhkhegService>();

		Vehicles = new(_ourService.GetVehicles().Select(v => new VehicleViewModel(v, _ourService)));

		// If the vehicle list is not empty, automatically select the first one.
		if (Vehicles.Count > 0)
			SelectVehicle(Vehicles.First());
	}

	// Default ctor needed for XAML preview.
	public VehicleListViewModel(){}
}
