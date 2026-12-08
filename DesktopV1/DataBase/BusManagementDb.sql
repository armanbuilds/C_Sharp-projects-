CREATE DATABASE BusManagementDb;
GO

USE BusManagementDb;
GO

CREATE TABLE dbo.Routes
(
    RouteId        NVARCHAR(30)  NOT NULL CONSTRAINT PK_Routes PRIMARY KEY,
    StartingRoute  NVARCHAR(100) NOT NULL,
    Destination    NVARCHAR(100) NOT NULL,
    Fare           DECIMAL(10, 2) NOT NULL,
    CONSTRAINT CK_Routes_Fare CHECK (Fare > 0),
    CONSTRAINT CK_Routes_DifferentLocations CHECK (StartingRoute <> Destination)
);
GO

CREATE TABLE dbo.Passengers
(
    PassengerId NVARCHAR(30)  NOT NULL CONSTRAINT PK_Passengers PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Age         INT           NOT NULL,
    CONSTRAINT CK_Passengers_Age CHECK (Age > 0)
);
GO

CREATE TABLE dbo.Buses
(
    BusNumber      NVARCHAR(30) NOT NULL CONSTRAINT PK_Buses PRIMARY KEY,
    TotalSeats     INT          NOT NULL,
    AvailableSeats INT          NOT NULL,
    RouteId        NVARCHAR(30) NULL,
    CONSTRAINT CK_Buses_SeatCounts CHECK (TotalSeats > 0 AND AvailableSeats >= 0 AND AvailableSeats <= TotalSeats),
    CONSTRAINT FK_Buses_Routes FOREIGN KEY (RouteId) REFERENCES dbo.Routes(RouteId) ON DELETE SET NULL
);
GO

CREATE TABLE dbo.Bookings
(
    BookingId      NVARCHAR(30)  NOT NULL CONSTRAINT PK_Bookings PRIMARY KEY,
    PassengerId    NVARCHAR(30)  NOT NULL,
    BusNumber      NVARCHAR(30)  NOT NULL,
    FareAtBooking  DECIMAL(10, 2) NOT NULL,
    Status         NVARCHAR(20)  NOT NULL,
    TicketsBooked  INT           NOT NULL,
    CONSTRAINT CK_Bookings_Fare CHECK (FareAtBooking >= 0),
    CONSTRAINT CK_Bookings_Tickets CHECK (TicketsBooked > 0),
    CONSTRAINT CK_Bookings_Status CHECK (Status IN ('Confirmed', 'Cancelled')),
    CONSTRAINT FK_Bookings_Passengers FOREIGN KEY (PassengerId) REFERENCES dbo.Passengers(PassengerId),
    CONSTRAINT FK_Bookings_Buses FOREIGN KEY (BusNumber) REFERENCES dbo.Buses(BusNumber)
);
GO


