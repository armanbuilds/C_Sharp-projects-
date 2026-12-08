using Project_02_nov.Models;
using Project_02_nov.Service;

namespace DesktopV1.Forms.Passenger;

public partial class PassengerBookingsForm : Form
{
    private readonly BookingService _service = new();
    private string _passengerId = "";
    public PassengerBookingsForm() { InitializeComponent(); WireEvents(); }
    public PassengerBookingsForm(string passengerId) : this()
    {
        _passengerId = passengerId.Trim();
        lblTilte.Text = $"My bookings — Passenger ID: {_passengerId}";
        LoadBookings();
    }
    private void WireEvents()
    {
        _grid.ReadOnly = true; _grid.AllowUserToAddRows = false; _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTilte.Anchor = AnchorStyles.Top | AnchorStyles.Left; btnMyBookings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFindBooking.Click += (_, _) => FindBooking(); btnMyBookings.Click += (_, _) => LoadBookings();
    }
    private void LoadBookings()
    {
        if (_passengerId.Length == 0) { _grid.Rows.Clear(); return; }
        try { Bind(_service.GetBookingsByPassengerId(_passengerId)); } catch (Exception ex) { ShowError(ex); }
    }
    private void FindBooking()
    {
        string id = _bookingId.Text.Trim(); if (id.Length == 0) { MessageBox.Show("Enter a booking ID."); return; }
        try
        {
            Booking? b = _service.FindBookingById(id);
            if (b == null || !b.PassengerId.Equals(_passengerId, StringComparison.OrdinalIgnoreCase)) { _grid.Rows.Clear(); MessageBox.Show("No booking was found for this passenger with that ID."); return; }
            Bind(new[] { b });
        }
        catch (Exception ex) { ShowError(ex); }
    }
    private void Bind(IEnumerable<Booking> bookings)
    {
        _grid.Rows.Clear();
        foreach (var b in bookings) _grid.Rows.Add(b.BookingId, b.BusNumber, b.TicketsBooked, b.FareAtBooking, b.FareAtBooking * b.TicketsBooked, b.Status);
        if (_grid.Rows.Count == 0) MessageBox.Show("No bookings were found.");
    }
    private static void ShowError(Exception ex) => MessageBox.Show("Could not load bookings:\n" + ex.Message, "Database error");
}
