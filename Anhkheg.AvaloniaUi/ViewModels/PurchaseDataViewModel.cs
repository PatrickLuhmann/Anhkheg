using System;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using Anhkheg.Domain.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Anhkheg.AvaloniaUi.ViewModels;

public partial class PurchaseDataViewModel : ViewModelBase
{
	// Properties

	[ObservableProperty]
	private DateTime _date;

	[ObservableProperty]
	private decimal _gallons;

	[ObservableProperty]
	private decimal _tripMilage;

	[ObservableProperty]
	private decimal _cost;

	[ObservableProperty]
	private int _odometer;

	// Private data members

	// TODO: If it turns out we don't need Id to update this object, then delete it.
	private int _id;

	public PurchaseDataViewModel(PurchaseData purchase)
	{
		// Note that we are only interested in the user-provided values here.
		_id = purchase.Id;
		Date = purchase.Date;
		Gallons = purchase.Gallons;
		TripMilage = purchase.TripMilage;
		Cost = purchase.Cost;
		Odometer = purchase.Odometer;
	}

	// Default ctor needed for XAML preview.
	public PurchaseDataViewModel() { }
}
