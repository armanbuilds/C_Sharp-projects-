using Project_02_nov.Models;
using Project_02_nov.Service;

namespace DesktopV1.Forms.Passenger;

public partial class PassengerHomeForm : Form
{
    private readonly BusService _busService = new();
    private readonly RouteService _routeService = new();
    private readonly PassengerService _passengerService = new();
    private readonly BookingService _bookingService = new();
    private string? _selectedBusNumber;

    public PassengerHomeForm()
    {
        InitializeComponent();
        ConfigureGrid();
        dgvAvailableBuses.CellClick += SelectBus;
        btnRefreshBuses.Click += (_, _) => LoadBuses();
        btnBooktickets.Click += (_, _) => BookTickets();
        btnViewMyBookings.Click += (_, _) => ViewBookings();
        btnBrowseRoutes.Click += (_, _) => { using var f = new PassengerRouteForm(); f.ShowDialog(this); };
        btnCancelBooking.Click += (_, _) => CancelBooking();
        numericUpDown1.Minimum = 1; numericUpDown1.Maximum = 10; numericUpDown1.Value = Math.Clamp(numericUpDown1.Value, 1, 10);
        numAge.Minimum = 1; numAge.Maximum = 120; numAge.Value = Math.Clamp(numAge.Value, 1, 120);
        // Keep the designed positions at the initial size; let the data grid grow with the window.
        dgvAvailableBuses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lblPassengerDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPassengerId.Anchor = AnchorStyles.Top | AnchorStyles.Right; textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPassengerName.Anchor = AnchorStyles.Top | AnchorStyles.Right; textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblAge.Anchor = AnchorStyles.Top | AnchorStyles.Right; numAge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTicketCount.Anchor = AnchorStyles.Top | AnchorStyles.Right; numericUpDown1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSelectedBus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBooktickets.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnViewMyBookings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblCancelBooking.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblBookingId.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; txtBookingId.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancelBooking.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnRefreshBuses.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        LoadBuses();
    }

    private void ConfigureGrid()
    {
        dgvAvailableBuses.ReadOnly = true; dgvAvailableBuses.AllowUserToAddRows = false;
        dgvAvailableBuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvAvailableBuses.MultiSelect = false;
        dgvAvailableBuses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        if (dgvAvailableBuses.Columns.Count == 0)
        {
            foreach (var c in new[] { ("BusNumber", "Bus"), ("RouteId", "Route ID"), ("From", "From"), ("To", "To"), ("AvailableSeats", "Available seats"), ("Fare", "Fare") })
                dgvAvailableBuses.Columns.Add(new DataGridViewTextBoxColumn { Name = c.Item1, HeaderText = c.Item2, ReadOnly = true });
        }
    }

    private void LoadBuses()
    {
        try
        {
            var routes = _routeService.GetAllRoutes().ToDictionary(r => r.RouteId, StringComparer.OrdinalIgnoreCase);
            dgvAvailableBuses.Rows.Clear();
            foreach (var bus in _busService.GetAllBuses())
                if (bus.AvailableSeats > 0 && !string.IsNullOrWhiteSpace(bus.RouteId) && routes.TryGetValue(bus.RouteId, out Route? route))
                    dgvAvailableBuses.Rows.Add(bus.BusNumber, route.RouteId, route.StartingRoute, route.Destination, bus.AvailableSeats, route.Fare);
            _selectedBusNumber = null; lblSelectedBus.Text = "No bus selected";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SelectBus(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        _selectedBusNumber = Convert.ToString(dgvAvailableBuses.Rows[e.RowIndex].Cells[0].Value);
        lblSelectedBus.Text = "Selected bus: " + _selectedBusNumber;
    }

    private void BookTickets()
    {
        string id = textBox2.Text.Trim();
        if (id.Length == 0 || string.IsNullOrWhiteSpace(_selectedBusNumber)) { MessageBox.Show("Enter a passenger ID and select a bus."); return; }
        try
        {
            var passenger = _passengerService.FindPassengerById(id);
            if (passenger == null)
            {
                string name = textBox1.Text.Trim(); if (name.Length == 0) { MessageBox.Show("Enter a name for the new passenger."); return; }
                passenger = new Project_02_nov.Models.Passenger(id, name, decimal.ToInt32(numAge.Value));
                if (!_passengerService.AddPassenger(passenger)) { MessageBox.Show("Passenger details were not accepted; check whether the ID already exists."); return; }
            }
            var booking = _bookingService.BookTicket(id, _selectedBusNumber, decimal.ToInt32(numericUpDown1.Value));
            if (booking == null) { MessageBox.Show("Booking failed. Check the available seats and bus assignment."); LoadBuses(); return; }
            MessageBox.Show($"Booking confirmed.\nBooking ID: {booking.BookingId}\nFare per ticket: {booking.FareAtBooking}\nTotal: {booking.FareAtBooking * booking.TicketsBooked}");
            textBox1.Clear(); numericUpDown1.Value = 1; LoadBuses();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void ViewBookings()
    {
        string id = textBox2.Text.Trim(); if (id.Length == 0) { MessageBox.Show("Enter your passenger ID first."); textBox2.Focus(); return; }
        using var f = new PassengerBookingsForm(id); f.ShowDialog(this);
    }

    private void CancelBooking()
    {
        string id = txtBookingId.Text.Trim(); if (id.Length == 0) { MessageBox.Show("Enter a booking ID."); return; }
        if (MessageBox.Show($"Cancel booking {id}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { if (!_bookingService.CancelBooking(id)) { MessageBox.Show("Booking not found or already cancelled."); return; } MessageBox.Show("Booking cancelled and seats returned."); txtBookingId.Clear(); LoadBuses(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private static void ShowError(Exception ex) => MessageBox.Show("Database operation failed:\n" + ex.Message, "Database error");
    private void lblTitle_Click(object? sender, EventArgs e) { }
}
