using Project_02_nov.Models;
using Project_02_nov.Service;

namespace DesktopV1.Forms.Booking_Management;

public partial class BookingManagementForm : Form
{
    private readonly BookingService _service = new();
    public BookingManagementForm()
    {
        InitializeComponent();
        dgvBookings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _searchId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFindBooking.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnRefreshBooking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancelSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFindBooking.Click += (_, _) => SearchBooking();
        btnRefreshBooking.Click += (_, _) => LoadBookings();
        btnCancelSelected.Click += (_, _) => CancelSelected();
    }
    private void BookingManagementForm_Load(object sender, EventArgs e) => LoadBookings();
    private void LoadBookings() { try { BindBookings(_service.GetAllBookings()); } catch (Exception ex) { ShowError(ex); } }
    private void SearchBooking()
    {
        string id = _searchId.Text.Trim(); if (id.Length == 0 || id == "Booking Id") { MessageBox.Show("Enter a booking ID."); return; }
        try { var b = _service.FindBookingById(id); if (b == null) { dgvBookings.Rows.Clear(); MessageBox.Show("No booking found with that ID."); return; } BindBookings(new[] { b }); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void BindBookings(IEnumerable<Booking> bookings)
    {
        dgvBookings.Rows.Clear();
        foreach (var b in bookings) dgvBookings.Rows.Add(b.BookingId, b.FareAtBooking * b.TicketsBooked, b.Status, b.PassengerId, b.BusNumber, b.TicketsBooked, b.FareAtBooking);
    }
    private void CancelSelected()
    {
        if (dgvBookings.CurrentRow == null) { MessageBox.Show("Select a booking first."); return; }
        string id = Convert.ToString(dgvBookings.CurrentRow.Cells[0].Value) ?? "";
        string status = Convert.ToString(dgvBookings.CurrentRow.Cells[2].Value) ?? "";
        if (!status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase)) { MessageBox.Show("This booking is already cancelled."); return; }
        if (MessageBox.Show($"Cancel booking {id}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { if (!_service.CancelBooking(id)) { MessageBox.Show("Booking could not be cancelled."); return; } LoadBookings(); }
        catch (Exception ex) { ShowError(ex); }
    }
    private static void ShowError(Exception ex) => MessageBox.Show("Database operation failed:\n" + ex.Message, "Database error");
}
