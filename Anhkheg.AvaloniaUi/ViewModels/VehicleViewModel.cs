using System;
using System.Collections.ObjectModel;
using System.Linq;
using Anhkheg.Domain.Models;
using Anhkheg.JSON;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Anhkheg.AvaloniaUi.ViewModels;

public partial class VehicleViewModel : ViewModelBase
{
	// Header properties
	[ObservableProperty]
	private string? _name;

	[ObservableProperty]
	private decimal _totalMilage;
	[ObservableProperty]
	private decimal _totalGallons;
	[ObservableProperty]
	private decimal _totalCost = -1; // TODO: This is not provided by PurchaseData.

	// Record List properties
	[ObservableProperty]
	private ObservableCollection<PurchaseDataViewModel> _purchases;

	[ObservableProperty]
	private PurchaseDataViewModel? _selectedPurchase;

	// Data Entry properties
	[ObservableProperty]
	private DateTimeOffset _dataEntryDate = DateTime.Now;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddFuelPurchaseCommand))]
	private decimal _dataEntryCost;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddFuelPurchaseCommand))]
	private decimal _dataEntryGallons;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddFuelPurchaseCommand))]
	private decimal _dataEntryTripMilage;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddFuelPurchaseCommand))]
	private int _dataEntryOdometer;

	[ObservableProperty]
	private string? _dataEntryStatusMessage;

	[ObservableProperty]
	private bool _dataEntryIsStatusMessageVisible;

	[ObservableProperty]
	private bool _dataEntryIsAddNewButtonVisible;

	[ObservableProperty]
	private bool _dataEntryIsClearButtonVisible;

	[ObservableProperty]
	private bool _dataEntryIsUpdateButtonVisible;

	[ObservableProperty]
	private bool _dataEntryIsDeleteButtonVisible;

	partial void OnDataEntryStatusMessageChanged(string? value)
	{
		if (value is null)
			DataEntryIsStatusMessageVisible = false;
		else
			DataEntryIsStatusMessageVisible = true;
	}

	partial void OnSelectedPurchaseChanged(PurchaseDataViewModel? oldValue, PurchaseDataViewModel newValue)
	{
		System.Diagnostics.Trace.WriteLine($"OnSelectedPurchaseChanged:");
		if (newValue is null)
		{
			GoToAddState();
			return;
		}
		
		System.Diagnostics.Trace.WriteLine($"  newValue.Odometer: {newValue.Odometer}");
		GoToEditState();
	}

	// Commands
	private bool CanAddPurchase() =>
		DataEntryGallons > 0
			&& DataEntryTripMilage > 0
			&& DataEntryCost > 0
			&& DataEntryOdometer > 0;

	[RelayCommand(CanExecute = nameof(CanAddPurchase))]
	private void AddFuelPurchase()
	{
		System.Diagnostics.Trace.WriteLine($"AddFuelPurchase:");
		System.Diagnostics.Trace.WriteLine($"  Date: {DataEntryDate}");
		System.Diagnostics.Trace.WriteLine($"  Gallons: {DataEntryGallons}");
		System.Diagnostics.Trace.WriteLine($"  Trip Milage: {DataEntryTripMilage}");
		System.Diagnostics.Trace.WriteLine($"  Cost: {DataEntryCost}");
		System.Diagnostics.Trace.WriteLine($"  Odometer: {DataEntryOdometer}");

		// Clear the status message.
		DataEntryStatusMessage = null;

		if (SelectedPurchase is not null)
		{
			System.Diagnostics.Trace.WriteLine("  UPDATE EXISTING RECORD");

			// Updating an existing record is difficult because the domain enforces
			// data consistency, but we can't know if the new data is consistent
			// without removing the old data. We could remove the old data, try the
			// new data, then restore the old data if there is an inconsistency, but
			// there is always the chance of a failure before the old data is restored,
			// resulting in data loss.

			// Remove and save the old record.

			// Try adding the new record.

			// If it fails, restore the old record.

			return;
		}

		try
		{
			// Create a new purchase in our vehicle record.
			_ourService!.CreatePurchase(
				_vehicleRecord!,
				DataEntryDate.DateTime,
				DataEntryGallons,
				DataEntryTripMilage,
				DataEntryCost,
				DataEntryOdometer);

			// Update the observable collection so the View sees it.
			UpdatePurchasesCollection();

			// No success message; adding to the list is the indication of success.
			DataEntryStatusMessage = null;

			// Clear the input for the next one.
			// TODO: Or do we make the new record the selected one so it can be immediately edited if there was an error?
			GoToAddState();
		}
		catch
		{
			System.Diagnostics.Trace.WriteLine("  ERROR: CreatePurchase threw an exception.");
			DataEntryStatusMessage = "ERROR: Please correct the fuel purchase info.";
		}
	}

	[RelayCommand]
	private void ClearFuelPurchase()
	{
		System.Diagnostics.Trace.WriteLine($"ClearFuelPurchase:");

		// Clear the status message.
		DataEntryStatusMessage = null;

		GoToAddState();
	}

	[RelayCommand]
	private void DeleteFuelPurchase()
	{
		System.Diagnostics.Trace.WriteLine($"DeleteFuelPurchase:");

		// Clear the status message.
		DataEntryStatusMessage = null;

		GoToAddState();
	}

	// Private members
	AnhkhegService? _ourService;

	VehicleData? _vehicleRecord;

	private void UpdatePurchasesCollection()
	{
		// Note, VehicleData ensures that its purchase list is always sorted by Odometer.
		Purchases = new(_vehicleRecord.Purchases.Select(p => new PurchaseDataViewModel(p)));
		if (_vehicleRecord.Purchases.Count > 0)
		{
			var lastPurchase = _vehicleRecord.Purchases.Last();
			TotalMilage = lastPurchase.TotalMilage;
			TotalGallons = lastPurchase.CumulativeGallons;
			//TotalCost = lastPurchase.PriceOfFuel;
		}
	}

	private void GoToEditState()
	{
		DataEntryDate = SelectedPurchase.Date;
		DataEntryGallons = SelectedPurchase.Gallons;
		DataEntryTripMilage = SelectedPurchase.TripMilage;
		DataEntryCost = SelectedPurchase.Cost;
		DataEntryOdometer = SelectedPurchase.Odometer;

		// Configure the buttons.
		DataEntryIsAddNewButtonVisible = false;
		DataEntryIsClearButtonVisible = false;
		DataEntryIsUpdateButtonVisible = true;
		DataEntryIsDeleteButtonVisible = true;
	}

	private void GoToAddState()
	{
		// Clear the data entry fields.
		DataEntryDate = DateTime.Now;
		DataEntryGallons = 0;
		DataEntryTripMilage = 0;
		DataEntryCost = 0;
		DataEntryOdometer = 0;

		// Configure the buttons.
		DataEntryIsAddNewButtonVisible = true;
		DataEntryIsClearButtonVisible = true;
		DataEntryIsUpdateButtonVisible = false;
		DataEntryIsDeleteButtonVisible = false;
	}

	public VehicleViewModel(VehicleData vehicle, AnhkhegService service)
	{
		_ourService = service;
		_vehicleRecord = vehicle;

		Name = _vehicleRecord.Name;
		UpdatePurchasesCollection();

		GoToAddState();
	}

	// Default ctor needed for XAML preview.
	public VehicleViewModel()
	{
		Name = "Design Time Vehicle Name";
		Purchases.Add(new PurchaseDataViewModel()
		{
			Date = new DateTime(2009, 1, 1),
			Cost = 12.34m,
			Gallons = 8.76m,
			Odometer = 3456,
			TripMilage = 321,
		});
	}
}
