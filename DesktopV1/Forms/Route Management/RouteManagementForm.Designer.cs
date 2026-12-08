namespace DesktopV1.Forms.Route_Management
{
    partial class RouteManagementForm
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
            _startingPoint = new TextBox();
            _routeId = new TextBox();
            lblTitle = new Label();
            lblRouteId = new Label();
            lblStartingPoint = new Label();
            lblDestination = new Label();
            _destination = new TextBox();
            lblFare = new Label();
            _fare = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnRefresh = new Button();
            btnSearch = new Button();
            btnShowAll = new Button();
            _keyword = new TextBox();
            lblFareRange = new Label();
            _MinimumFare = new NumericUpDown();
            _MaximumFare = new NumericUpDown();
            btnFilter = new Button();
            dgvRoutes = new DataGridView();
            btnPrevious = new Button();
            btnNext = new Button();
            lblRoutePage = new Label();
            RouteId = new DataGridViewTextBoxColumn();
            StartingPoint = new DataGridViewTextBoxColumn();
            Destination = new DataGridViewTextBoxColumn();
            Fare = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)_MinimumFare).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_MaximumFare).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            SuspendLayout();
            // 
            // _startingPoint
            // 
            _startingPoint.Location = new Point(12, 171);
            _startingPoint.Name = "_startingPoint";
            _startingPoint.Size = new Size(244, 31);
            _startingPoint.TabIndex = 0;
            // 
            // _routeId
            // 
            _routeId.Location = new Point(12, 88);
            _routeId.Name = "_routeId";
            _routeId.Size = new Size(244, 31);
            _routeId.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(220, 38);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Manage Routes";
            // 
            // lblRouteId
            // 
            lblRouteId.AutoSize = true;
            lblRouteId.Location = new Point(12, 60);
            lblRouteId.Name = "lblRouteId";
            lblRouteId.Size = new Size(79, 25);
            lblRouteId.TabIndex = 3;
            lblRouteId.Text = "Route Id";
            // 
            // lblStartingPoint
            // 
            lblStartingPoint.AutoSize = true;
            lblStartingPoint.Location = new Point(12, 133);
            lblStartingPoint.Name = "lblStartingPoint";
            lblStartingPoint.Size = new Size(118, 25);
            lblStartingPoint.TabIndex = 4;
            lblStartingPoint.Text = "Starting Point";
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(12, 215);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(102, 25);
            lblDestination.TabIndex = 5;
            lblDestination.Text = "Destination";
            // 
            // _destination
            // 
            _destination.Location = new Point(12, 243);
            _destination.Name = "_destination";
            _destination.Size = new Size(244, 31);
            _destination.TabIndex = 6;
            // 
            // lblFare
            // 
            lblFare.AutoSize = true;
            lblFare.Location = new Point(12, 288);
            lblFare.Name = "lblFare";
            lblFare.Size = new Size(44, 25);
            lblFare.TabIndex = 7;
            lblFare.Text = "Fare";
            // 
            // _fare
            // 
            _fare.Location = new Point(12, 316);
            _fare.Name = "_fare";
            _fare.Size = new Size(244, 31);
            _fare.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 381);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(128, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(157, 381);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(119, 34);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(12, 438);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(128, 34);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(157, 438);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(119, 34);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(12, 494);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(128, 34);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(526, 57);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(99, 34);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(652, 55);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(112, 34);
            btnShowAll.TabIndex = 15;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            // 
            // _keyword
            // 
            _keyword.Location = new Point(303, 57);
            _keyword.Name = "_keyword";
            _keyword.Size = new Size(203, 31);
            _keyword.TabIndex = 16;
            _keyword.Text = "ID, origin, or destination";
            // 
            // lblFareRange
            // 
            lblFareRange.AutoSize = true;
            lblFareRange.Location = new Point(783, 63);
            lblFareRange.Name = "lblFareRange";
            lblFareRange.Size = new Size(99, 25);
            lblFareRange.TabIndex = 17;
            lblFareRange.Text = "Fare Range";
            // 
            // _MinimumFare
            // 
            _MinimumFare.Location = new Point(888, 61);
            _MinimumFare.Name = "_MinimumFare";
            _MinimumFare.Size = new Size(112, 31);
            _MinimumFare.TabIndex = 18;
            // 
            // _MaximumFare
            // 
            _MaximumFare.Location = new Point(1031, 63);
            _MaximumFare.Name = "_MaximumFare";
            _MaximumFare.Size = new Size(141, 31);
            _MaximumFare.TabIndex = 19;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(1198, 63);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(87, 34);
            btnFilter.TabIndex = 20;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // dgvRoutes
            // 
            dgvRoutes.AllowUserToAddRows = false;
            dgvRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoutes.Columns.AddRange(new DataGridViewColumn[] { RouteId, StartingPoint, Destination, Fare });
            dgvRoutes.Location = new Point(303, 133);
            dgvRoutes.MultiSelect = false;
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.ReadOnly = true;
            dgvRoutes.RowHeadersWidth = 62;
            dgvRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoutes.Size = new Size(972, 415);
            dgvRoutes.TabIndex = 21;
            dgvRoutes.Tag = "Routes Record";
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(313, 570);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(112, 34);
            btnPrevious.TabIndex = 22;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(457, 570);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(112, 34);
            btnNext.TabIndex = 23;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += button2_Click;
            // 
            // lblRoutePage
            // 
            lblRoutePage.AutoSize = true;
            lblRoutePage.Location = new Point(602, 575);
            lblRoutePage.Name = "lblRoutePage";
            lblRoutePage.Size = new Size(65, 25);
            lblRoutePage.TabIndex = 24;
            lblRoutePage.Text = "Page 1";
            // 
            // RouteId
            // 
            RouteId.HeaderText = "Route Id";
            RouteId.MinimumWidth = 8;
            RouteId.Name = "RouteId";
            RouteId.ReadOnly = true;
            // 
            // StartingPoint
            // 
            StartingPoint.HeaderText = "Starting Point";
            StartingPoint.MinimumWidth = 8;
            StartingPoint.Name = "StartingPoint";
            StartingPoint.ReadOnly = true;
            // 
            // Destination
            // 
            Destination.HeaderText = "Destination";
            Destination.MinimumWidth = 8;
            Destination.Name = "Destination";
            Destination.ReadOnly = true;
            // 
            // Fare
            // 
            Fare.HeaderText = "Fare";
            Fare.MinimumWidth = 8;
            Fare.Name = "Fare";
            Fare.ReadOnly = true;
            // 
            // RouteManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1311, 636);
            Controls.Add(lblRoutePage);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(dgvRoutes);
            Controls.Add(btnFilter);
            Controls.Add(_MaximumFare);
            Controls.Add(_MinimumFare);
            Controls.Add(lblFareRange);
            Controls.Add(_keyword);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(_fare);
            Controls.Add(lblFare);
            Controls.Add(_destination);
            Controls.Add(lblDestination);
            Controls.Add(lblStartingPoint);
            Controls.Add(lblRouteId);
            Controls.Add(lblTitle);
            Controls.Add(_routeId);
            Controls.Add(_startingPoint);
            Name = "RouteManagementForm";
            Text = "Manage Routes";
            ((System.ComponentModel.ISupportInitialize)_MinimumFare).EndInit();
            ((System.ComponentModel.ISupportInitialize)_MaximumFare).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox _startingPoint;
        private TextBox _routeId;
        private Label lblTitle;
        private Label lblRouteId;
        private Label lblStartingPoint;
        private Label lblDestination;
        private TextBox _destination;
        private Label lblFare;
        private TextBox _fare;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;
        private Button btnSearch;
        private Button btnShowAll;
        private TextBox _keyword;
        private Label lblFareRange;
        private NumericUpDown _MinimumFare;
        private NumericUpDown _MaximumFare;
        private Button btnFilter;
        private DataGridView dgvRoutes;
        private Button btnPrevious;
        private Button btnNext;
        private Label lblRoutePage;
        private DataGridViewTextBoxColumn RouteId;
        private DataGridViewTextBoxColumn StartingPoint;
        private DataGridViewTextBoxColumn Destination;
        private DataGridViewTextBoxColumn Fare;
    }
}