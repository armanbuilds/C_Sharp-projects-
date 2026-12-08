namespace DesktopV1.Forms.Passenger
{
    partial class PassengerBookingsForm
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
            lblTilte = new Label();
            _bookingId = new TextBox();
            btnFindBooking = new Button();
            btnMyBookings = new Button();
            _grid = new DataGridView();
            BookingId = new DataGridViewTextBoxColumn();
            BusNumber = new DataGridViewTextBoxColumn();
            Tickets = new DataGridViewTextBoxColumn();
            Fare = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // lblTilte
            // 
            lblTilte.AutoSize = true;
            lblTilte.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTilte.Location = new Point(20, 18);
            lblTilte.Name = "lblTilte";
            lblTilte.Size = new Size(605, 38);
            lblTilte.TabIndex = 0;
            lblTilte.Text = "\tMy bookings — Passenger ID: [passenger ID]";
            // 
            // _bookingId
            // 
            _bookingId.Location = new Point(20, 62);
            _bookingId.Name = "_bookingId";
            _bookingId.Size = new Size(150, 31);
            _bookingId.TabIndex = 1;
            _bookingId.Text = "Find Booking Id";
            // 
            // btnFindBooking
            // 
            btnFindBooking.Location = new Point(199, 62);
            btnFindBooking.Name = "btnFindBooking";
            btnFindBooking.Size = new Size(143, 34);
            btnFindBooking.TabIndex = 2;
            btnFindBooking.Text = "Find Booking";
            btnFindBooking.UseVisualStyleBackColor = true;
            // 
            // btnMyBookings
            // 
            btnMyBookings.Location = new Point(631, 50);
            btnMyBookings.Name = "btnMyBookings";
            btnMyBookings.Size = new Size(143, 34);
            btnMyBookings.TabIndex = 3;
            btnMyBookings.Text = "My Bookings";
            btnMyBookings.UseVisualStyleBackColor = true;
            // 
            // _grid
            // 
            _grid.AllowUserToAddRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Columns.AddRange(new DataGridViewColumn[] { BookingId, BusNumber, Tickets, Fare, Total, Status });
            _grid.Location = new Point(20, 115);
            _grid.MultiSelect = false;
            _grid.Name = "_grid";
            _grid.ReadOnly = true;
            _grid.RowHeadersWidth = 62;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Size = new Size(754, 305);
            _grid.TabIndex = 4;
            // 
            // BookingId
            // 
            BookingId.HeaderText = "Booking Id";
            BookingId.MinimumWidth = 8;
            BookingId.Name = "BookingId";
            BookingId.ReadOnly = true;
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
            // PassengerBookingsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(_grid);
            Controls.Add(btnMyBookings);
            Controls.Add(btnFindBooking);
            Controls.Add(_bookingId);
            Controls.Add(lblTilte);
            Name = "PassengerBookingsForm";
            Text = "My Bookings";
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTilte;
        private TextBox _bookingId;
        private Button btnFindBooking;
        private Button btnMyBookings;
        private DataGridView _grid;
        private DataGridViewTextBoxColumn BookingId;
        private DataGridViewTextBoxColumn BusNumber;
        private DataGridViewTextBoxColumn Tickets;
        private DataGridViewTextBoxColumn Fare;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Status;
    }
}