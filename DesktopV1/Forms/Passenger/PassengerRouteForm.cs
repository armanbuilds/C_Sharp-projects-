using Project_02_nov.Models;
using Project_02_nov.Service;

namespace DesktopV1.Forms.Passenger;

public partial class PassengerRouteForm : Form
{
    private readonly RouteService _routes = new();
    private readonly BusService _buses = new();
    private List<Route> _current = new();
    private List<Bus> _allBuses = new();
    private int _page;
    private const int PageSize = 8;

    public PassengerRouteForm()
    {
        InitializeComponent();
        dgvRoutes.ReadOnly = true; dgvRoutes.AllowUserToAddRows = false;
        dgvRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvRoutes.MultiSelect = false;
        dgvRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _minimum.Minimum = 0; _minimum.Maximum = 100000000; _minimum.DecimalPlaces = 2;
        _maximum.Minimum = 0; _maximum.Maximum = 100000000; _maximum.DecimalPlaces = 2;
        if (_maximum.Value == 0) _maximum.Value = 100000;
        dgvRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lbtTitle.Anchor = AnchorStyles.Top;
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left; btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTo.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblFareFrom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _minimum.Anchor = AnchorStyles.Top | AnchorStyles.Right; _maximum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFilterFare.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; bnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSearch.Click += (_, _) => Search(); btnShowAll.Click += (_, _) => LoadAll(); btnFilterFare.Click += (_, _) => FilterFare();
        btnPrevious.Click += (_, _) => ChangePage(-1); bnNext.Click += (_, _) => ChangePage(1);
        LoadAll();
    }

    private void LoadAll()
    {
        try { _allBuses = _buses.GetAllBuses(); ShowRoutes(_routes.GetAllRoutes()); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void Search()
    {
        string q = _keyword.Text.Trim(); if (q.Length == 0 || q == "Route ID, origin, or destination") { MessageBox.Show("Enter a route ID, origin, or destination."); return; }
        try { _allBuses = _buses.GetAllBuses(); ShowRoutes(_routes.SearchRoutes(q)); } catch (Exception ex) { ShowError(ex); }
    }
    private void FilterFare()
    {
        if (_maximum.Value < _minimum.Value) { MessageBox.Show("Maximum fare must be at least minimum fare."); return; }
        try { _allBuses = _buses.GetAllBuses(); ShowRoutes(_routes.FindRoutesByFareRange((double)_minimum.Value, (double)_maximum.Value)); } catch (Exception ex) { ShowError(ex); }
    }
    private void ShowRoutes(List<Route> routes) { _current = routes; _page = 0; BindPage(); }
    private void ChangePage(int delta)
    {
        int pages = Math.Max(1, (int)Math.Ceiling(_current.Count / (double)PageSize)); _page = Math.Clamp(_page + delta, 0, pages - 1); BindPage();
    }
    private void BindPage()
    {
        dgvRoutes.Rows.Clear();
        foreach (var route in _current.Skip(_page * PageSize).Take(PageSize))
        {
            string buses = string.Join(", ", _allBuses.Where(b => string.Equals(b.RouteId, route.RouteId, StringComparison.OrdinalIgnoreCase)).Select(b => $"{b.BusNumber} ({b.AvailableSeats} seats)"));
            dgvRoutes.Rows.Add(route.RouteId, route.StartingRoute, route.Destination, route.Fare, buses.Length == 0 ? "No bus assigned" : buses);
        }
        lbtTitle.Text = $"Browse Routes and Buses — Page {_page + 1} of {Math.Max(1, (int)Math.Ceiling(_current.Count / (double)PageSize))}";
    }
    private static void ShowError(Exception ex) => MessageBox.Show("Could not load routes:\n" + ex.Message, "Database error");
}
