using Project_02_nov.Models;
using Project_02_nov.Service;

namespace DesktopV1.Forms.Bus_Management;

public partial class BusManagementForm : Form
{
    private readonly BusService _buses = new();
    private readonly RouteService _routes = new();

    public BusManagementForm()
    {
        InitializeComponent();
        dgvBuses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Anchor = AnchorStyles.Top;
        _seats.Minimum = 1; _seats.Maximum = 500; _seats.Value = Math.Clamp(_seats.Value, 1, 500);
        _routeId.DropDownStyle = ComboBoxStyle.DropDownList;
        dgvBuses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        btnAdd.Click += (_, _) => AddBus(); btnUpdate.Click += (_, _) => UpdateBus(); btnDelete.Click += (_, _) => DeleteBus();
        btncClear.Click += (_, _) => ClearInputs(); btnRefresh.Click += (_, _) => RefreshData();
        dgvBuses.CellClick += (_, e) => SelectBus(e.RowIndex);
        RefreshData();
    }

    private string? SelectedRoute => _routeId.SelectedItem?.ToString() is string s && s != "(Unassigned)" ? s : null;

    private void RefreshData()
    {
        try
        {
            var selected = _routeId.SelectedItem?.ToString();
            _routeId.Items.Clear(); _routeId.Items.Add("(Unassigned)");
            foreach (var route in _routes.GetAllRoutes()) _routeId.Items.Add(route.RouteId);
            _routeId.SelectedItem = selected != null && _routeId.Items.Contains(selected) ? selected : "(Unassigned)";
            dgvBuses.Rows.Clear();
            foreach (var bus in _buses.GetAllBuses()) dgvBuses.Rows.Add(bus.BusNumber, bus.TotalSeats, bus.AvailableSeats, bus.RouteId ?? "Unassigned");
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void AddBus()
    {
        string number = _busNumber.Text.Trim(); int seats = decimal.ToInt32(_seats.Value);
        if (number.Length == 0) { MessageBox.Show("Enter a bus number."); return; }
        try { if (!_buses.AddBus(new Bus(number, seats, seats, SelectedRoute))) { MessageBox.Show("Bus not added. Check the bus number, route, and capacity."); return; } RefreshData(); ClearInputs(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void UpdateBus()
    {
        string number = _busNumber.Text.Trim(); if (number.Length == 0) { MessageBox.Show("Select a bus first."); return; }
        try { if (!_buses.UpdateBus(number, SelectedRoute, decimal.ToInt32(_seats.Value))) { MessageBox.Show("Bus not updated. Check its route and capacity."); return; } RefreshData(); ClearInputs(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void DeleteBus()
    {
        string number = _busNumber.Text.Trim(); if (number.Length == 0) { MessageBox.Show("Select a bus first."); return; }
        if (MessageBox.Show($"Delete bus {number}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { if (!_buses.DeleteBus(number)) { MessageBox.Show("Bus could not be deleted; it may have booking history."); return; } RefreshData(); ClearInputs(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SelectBus(int row)
    {
        if (row < 0 || row >= dgvBuses.Rows.Count) return;
        _busNumber.Text = Convert.ToString(dgvBuses.Rows[row].Cells[0].Value) ?? "";
        _seats.Value = Math.Clamp(Convert.ToDecimal(dgvBuses.Rows[row].Cells[1].Value), _seats.Minimum, _seats.Maximum);
        string route = Convert.ToString(dgvBuses.Rows[row].Cells[3].Value) ?? "Unassigned";
        _routeId.SelectedItem = route == "Unassigned" ? "(Unassigned)" : route; _busNumber.ReadOnly = true;
    }

    private void ClearInputs() { _busNumber.ReadOnly = false; _busNumber.Clear(); _seats.Value = 40; _routeId.SelectedItem = "(Unassigned)"; }
    private static void ShowError(Exception ex) => MessageBox.Show("Database operation failed:\n" + ex.Message, "Database error");
    private void _seats_ValueChanged(object? sender, EventArgs e) { }
}
