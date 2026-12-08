namespace DesktopV1.Forms.Booking_Management
{
    partial class BookingManagementForm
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
            lblBookingRecord = new Label();
            _searchId = new TextBox();
            btnFindBooking = new Button();
            btnRefreshBooking = new Button();
            btnCancelSelected = new Button();
            dgvBookings = new DataGridView();
            BookingId = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            PassengerId = new DataGridViewTextBoxColumn();
            BusNumber = new DataGridViewTextBoxColumn();
            Tickets = new DataGridViewTextBoxColumn();
            Fare = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            SuspendLayout();
            // 
            // lblBookingRecord
            // 
            lblBookingRecord.AutoSize = true;
            lblBookingRecord.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookingRecord.Location = new Point(34, 33);
            lblBookingRecord.Name = "lblBookingRecord";
            lblBookingRecord.Size = new Size(207, 32);
            lblBookingRecord.TabIndex = 0;
            lblBookingRecord.Text = "Booking Records";
            // 
            // _searchId
            // 
            _searchId.Location = new Point(300, 36);
            _searchId.Name = "_searchId";
            _searchId.PlaceholderText = "Booking Id";
            _searchId.Size = new Size(170, 31);
            _searchId.TabIndex = 1;
            // 
            // btnFindBooking
            // 
            btnFindBooking.Location = new Point(500, 36);
            btnFindBooking.Name = "btnFindBooking";
            btnFindBooking.Size = new Size(105, 34);
            btnFindBooking.TabIndex = 2;
            btnFindBooking.Text = "Find Booking ";
            btnFindBooking.UseVisualStyleBackColor = true;
            // 
            // btnRefreshBooking
            // 
            btnRefreshBooking.Location = new Point(632, 36);
            btnRefreshBooking.Name = "btnRefreshBooking";
            btnRefreshBooking.Size = new Size(174, 34);
            btnRefreshBooking.TabIndex = 3;
            btnRefreshBooking.Text = "Show all / refresh";
            btnRefreshBooking.UseVisualStyleBackColor = true;
            // 
            // btnCancelSelected
            // 
            btnCancelSelected.Location = new Point(825, 31);
            btnCancelSelected.Name = "btnCancelSelected";
            btnCancelSelected.Size = new Size(150, 34);
            btnCancelSelected.TabIndex = 4;
            btnCancelSelected.Text = "Cancel Selected";
            btnCancelSelected.UseVisualStyleBackColor = true;
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookings.Columns.AddRange(new DataGridViewColumn[] { BookingId, Total, Status, PassengerId, BusNumber, Tickets, Fare });
            dgvBookings.Location = new Point(24, 97);
            dgvBookings.MultiSelect = false;
            dgvBookings.Name = "dgvBookings";
            dgvBookings.ReadOnly = true;
            dgvBookings.RowHeadersWidth = 62;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(950, 468);
            dgvBookings.TabIndex = 5;
            // 
            // BookingId
            // 
            BookingId.HeaderText = "Booking Id";
            BookingId.MinimumWidth = 8;
            BookingId.Name = "BookingId";
            BookingId.ReadOnly = true;
            // 
            // Total
            // 
            Total.HeaderText = "Total Fare";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // PassengerId
            // 
            PassengerId.HeaderText = "Passenger Id";
            PassengerId.MinimumWidth = 8;
            PassengerId.Name = "PassengerId";
            PassengerId.ReadOnly = true;
            // 
            // BusNumber
            // 
            BusNumber.HeaderText = "Bus";
            BusNumber.MinimumWidth = 8;
            BusNumber.Name = "BusNumber";
            BusNumber.ReadOnly = true;
            // 
            // Tickets
            // 
            Tickets.HeaderText = "Tickets";
            Tickets.MinimumWidth = 8;
            Tickets.Name = "Tickets";
            Tickets.ReadOnly = true;
            // 
            // Fare
            // 
            Fare.HeaderText = "Fare/Ticket";
            Fare.MinimumWidth = 8;
            Fare.Name = "Fare";
            Fare.ReadOnly = true;
            // 
            // BookingManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1136, 622);
            Controls.Add(dgvBookings);
            Controls.Add(btnCancelSelected);
            Controls.Add(btnRefreshBooking);
            Controls.Add(btnFindBooking);
            Controls.Add(_searchId);
            Controls.Add(lblBookingRecord);
            Name = "BookingManagementForm";
            Text = "Bookings";
            Load += BookingManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBookingRecord;
        private TextBox _searchId;
        private Button btnFindBooking;
        private Button btnRefreshBooking;
        private Button btnCancelSelected;
        private DataGridView dgvBookings;
        private DataGridViewTextBoxColumn BookingId;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn PassengerId;
        private DataGridViewTextBoxColumn BusNumber;
        private DataGridViewTextBoxColumn Tickets;
        private DataGridViewTextBoxColumn Fare;
    }
}