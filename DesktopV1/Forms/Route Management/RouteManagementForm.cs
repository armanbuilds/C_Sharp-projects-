using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Project_02_nov.Models;
using Project_02_nov.Service;
using System.Globalization;

namespace DesktopV1.Forms.Route_Management
{
    public partial class RouteManagementForm : Form
    {
        public RouteManagementForm()
        {
            InitializeComponent();
            dgvRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _keyword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFareRange.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _MinimumFare.Anchor = AnchorStyles.Top | AnchorStyles.Right; _MaximumFare.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRoutePage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            var service = new RouteService();
            btnAdd.Click += (_, _) => AddRoute();
            btnUpdate.Click += (_, _) => UpdateRoute();
            btnDelete.Click += (_, _) => DeleteRoute();
            btnClear.Click += (_, _) => ClearFields();
            btnRefresh.Click += (_, _) => LoadRoutes(service.GetAllRoutes());
            btnSearch.Click += (_, _) => SearchRoutes(service);
            btnShowAll.Click += (_, _) => LoadRoutes(service.GetAllRoutes());
            btnFilter.Click += (_, _) => FilterRoutes(service);
            btnPrevious.Click += (_, _) => ChangePage(-1);
            btnNext.Click -= button2_Click;
            btnNext.Click += (_, _) => ChangePage(1);
            dgvRoutes.CellClick += (_, e) => SelectRoute(e.RowIndex);
            _MinimumFare.Minimum = 0; _MinimumFare.Maximum = 100000000; _MinimumFare.DecimalPlaces = 2;
            _MaximumFare.Minimum = 0; _MaximumFare.Maximum = 100000000; _MaximumFare.DecimalPlaces = 2; _MaximumFare.Value = 100000;
            LoadRoutes(service.GetAllRoutes());
        }

        private readonly RouteService _service = new();
        private List<Route> _routes = new();
        private int _page;
        private const int PageSize = 10;

        private void LoadRoutes(List<Route> routes) { _routes = routes; _page = 0; BindPage(); }
        private void BindPage()
        {
            dgvRoutes.Rows.Clear();
            foreach (var r in _routes.Skip(_page * PageSize).Take(PageSize)) dgvRoutes.Rows.Add(r.RouteId, r.StartingRoute, r.Destination, r.Fare);
            lblRoutePage.Text = $"Page {_page + 1} of {Math.Max(1, (int)Math.Ceiling(_routes.Count / (double)PageSize))} ({_routes.Count} routes)";
        }
        private void ChangePage(int amount)
        {
            int pages = Math.Max(1, (int)Math.Ceiling(_routes.Count / (double)PageSize));
            _page = Math.Clamp(_page + amount, 0, pages - 1); BindPage();
        }
        private void AddRoute()
        {
            if (!double.TryParse(_fare.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out double fare)) { MessageBox.Show("Enter a valid fare."); return; }
            var route = new Route(_routeId.Text.Trim(), _startingPoint.Text.Trim(), _destination.Text.Trim(), fare);
            try { if (!_service.AddRoute(route)) { MessageBox.Show("Route not added. Check the values and ensure the ID is unique."); return; } LoadRoutes(_service.GetAllRoutes()); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }
        private void UpdateRoute()
        {
            if (!double.TryParse(_fare.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out double fare)) { MessageBox.Show("Enter a valid fare."); return; }
            try { if (!_service.UpdateRoute(_routeId.Text.Trim(), _startingPoint.Text.Trim(), _destination.Text.Trim(), fare)) { MessageBox.Show("Route not updated. Select a route and check its details."); return; } LoadRoutes(_service.GetAllRoutes()); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }
        private void DeleteRoute()
        {
            var id = _routeId.Text.Trim(); if (id.Length == 0) { MessageBox.Show("Select a route first."); return; }
            if (MessageBox.Show($"Delete route {id}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { if (!_service.DeleteRoute(id)) { MessageBox.Show("Route not found or it is assigned to a bus."); return; } LoadRoutes(_service.GetAllRoutes()); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }
        private void SearchRoutes(RouteService service)
        {
            var q = _keyword.Text.Trim(); if (q.Length == 0 || q == "ID, origin, or destination") { MessageBox.Show("Enter a route ID, origin, or destination."); return; }
            try { LoadRoutes(service.SearchRoutes(q)); } catch (Exception ex) { ShowError(ex); }
        }
        private void FilterRoutes(RouteService service)
        {
            if (_MaximumFare.Value < _MinimumFare.Value) { MessageBox.Show("Maximum fare must be at least minimum fare."); return; }
            try { LoadRoutes(service.FindRoutesByFareRange((double)_MinimumFare.Value, (double)_MaximumFare.Value)); } catch (Exception ex) { ShowError(ex); }
        }
        private void SelectRoute(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvRoutes.Rows.Count) return;
            var row = dgvRoutes.Rows[rowIndex]; _routeId.Text = Convert.ToString(row.Cells[0].Value) ?? "";
            _startingPoint.Text = Convert.ToString(row.Cells[1].Value) ?? ""; _destination.Text = Convert.ToString(row.Cells[2].Value) ?? "";
            _fare.Text = Convert.ToString(row.Cells[3].Value) ?? ""; _routeId.ReadOnly = true;
        }
        private void ClearFields() { _routeId.ReadOnly = false; _routeId.Clear(); _startingPoint.Clear(); _destination.Clear(); _fare.Clear(); }
        private static void ShowError(Exception ex) => MessageBox.Show("Database operation failed:\n" + ex.Message, "Database error");

        private void button2_Click(object? sender, EventArgs e)
        {

        }
    }
}
