namespace DesktopV1.Forms.Bus_Management
{
    partial class BusManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblBusNumber = new Label();
            _busNumber = new TextBox();
            _seats = new NumericUpDown();
            lblTotaseats = new Label();
            _routeId = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btncClear = new Button();
            btnRefresh = new Button();
            btnUpdate = new Button();
            lblRoute = new Label();
            dgvBuses = new DataGridView();
            BusNumber = new DataGridViewTextBoxColumn();
            TotalSeats = new DataGridViewTextBoxColumn();
            AvailableSeats = new DataGridViewTextBoxColumn();
            RouteId = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)_seats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBuses).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(392, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(178, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Buses";
            // 
            // lblBusNumber
            // 
            lblBusNumber.AutoSize = true;
            lblBusNumber.Location = new Point(14, 72);
            lblBusNumber.Name = "lblBusNumber";
            lblBusNumber.Size = new Size(110, 25);
            lblBusNumber.TabIndex = 1;
            lblBusNumber.Text = "Bus Number";
            // 
            // _busNumber
            // 
            _busNumber.Location = new Point(14, 100);
            _busNumber.Name = "_busNumber";
            _busNumber.Size = new Size(220, 31);
            _busNumber.TabIndex = 2;
            // 
            // _seats
            // 
            _seats.Location = new Point(14, 182);
            _seats.Name = "_seats";
            _seats.Size = new Size(220, 31);
            _seats.TabIndex = 4;
            _seats.Value = new decimal(new int[] { 40, 0, 0, 0 });
            _seats.ValueChanged += _seats_ValueChanged;
            // 
            // lblTotaseats
            // 
            lblTotaseats.AutoSize = true;
            lblTotaseats.Location = new Point(8, 154);
            lblTotaseats.Name = "lblTotaseats";
            lblTotaseats.Size = new Size(96, 25);
            lblTotaseats.TabIndex = 5;
            lblTotaseats.Text = "Total Seats";
            // 
            // _routeId
            // 
            _routeId.DropDownStyle = ComboBoxStyle.DropDownList;
            _routeId.FormattingEnabled = true;
            _routeId.Items.AddRange(new object[] { "(Unassigned)" });
            _routeId.Location = new Point(14, 266);
            _routeId.Name = "_routeId";
            _routeId.Size = new Size(220, 33);
            _routeId.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 327);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(12, 380);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btncClear
            // 
            btncClear.Location = new Point(144, 380);
            btncClear.Name = "btncClear";
            btncClear.Size = new Size(112, 34);
            btncClear.TabIndex = 9;
            btncClear.Text = "Clear";
            btncClear.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(14, 445);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 34);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(144, 327);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // lblRoute
            // 
            lblRoute.AutoSize = true;
            lblRoute.Location = new Point(14, 238);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new Size(58, 25);
            lblRoute.TabIndex = 12;
            lblRoute.Text = "Route";
            // 
            // dgvBuses
            // 
            dgvBuses.AllowUserToAddRows = false;
            dgvBuses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuses.Columns.AddRange(new DataGridViewColumn[] { BusNumber, TotalSeats, AvailableSeats, RouteId });
            dgvBuses.Location = new Point(311, 129);
            dgvBuses.MultiSelect = false;
            dgvBuses.Name = "dgvBuses";
            dgvBuses.ReadOnly = true;
            dgvBuses.RowHeadersWidth = 62;
            dgvBuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBuses.Size = new Size(672, 371);
            dgvBuses.TabIndex = 13;
            // 
            // BusNumber
            // 
            BusNumber.HeaderText = "Bus Number";
            BusNumber.MinimumWidth = 8;
            BusNumber.Name = "BusNumber";
            BusNumber.ReadOnly = true;
            BusNumber.Width = 150;
            // 
            // TotalSeats
            // 
            TotalSeats.HeaderText = "Total Seats";
            TotalSeats.MinimumWidth = 8;
            TotalSeats.Name = "TotalSeats";
            TotalSeats.ReadOnly = true;
            TotalSeats.Width = 150;
            // 
            // AvailableSeats
            // 
            AvailableSeats.HeaderText = "Available";
            AvailableSeats.MinimumWidth = 8;
            AvailableSeats.Name = "AvailableSeats";
            AvailableSeats.ReadOnly = true;
            AvailableSeats.Width = 150;
            // 
            // RouteId
            // 
            RouteId.HeaderText = "Route";
            RouteId.MinimumWidth = 8;
            RouteId.Name = "RouteId";
            RouteId.ReadOnly = true;
            RouteId.Width = 150;
            // 
            // BusManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1010, 591);
            Controls.Add(dgvBuses);
            Controls.Add(lblRoute);
            Controls.Add(btnUpdate);
            Controls.Add(btnRefresh);
            Controls.Add(btncClear);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(_routeId);
            Controls.Add(lblTotaseats);
            Controls.Add(_seats);
            Controls.Add(_busNumber);
            Controls.Add(lblBusNumber);
            Controls.Add(lblTitle);
            Name = "BusManagementForm";
            Text = "Manage Buses";
            ((System.ComponentModel.ISupportInitialize)_seats).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBuses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblBusNumber;
        private TextBox _busNumber;
        private Label label3;
        private NumericUpDown _seats;
        private Label lblTotaseats;
        private ComboBox _routeId;
        private Button btnAdd;
        private Button btnDelete;
        private Button btncClear;
        private Button btnRefresh;
        private Button btnUpdate;
        private Label lblRoute;
        private DataGridView dgvBuses;
        private DataGridViewTextBoxColumn BusNumber;
        private DataGridViewTextBoxColumn TotalSeats;
        private DataGridViewTextBoxColumn AvailableSeats;
        private DataGridViewTextBoxColumn RouteId;
    }
}