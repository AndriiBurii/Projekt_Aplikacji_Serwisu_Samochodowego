CREATE TABLE IF NOT EXISTS Customers (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT NOT NULL,
    LastName  TEXT NOT NULL,
    Phone     TEXT NOT NULL,
    Email     TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Mechanics (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName      TEXT NOT NULL,
    LastName       TEXT NOT NULL,
    Phone          TEXT NOT NULL,
    Specialization TEXT NOT NULL DEFAULT '',
    HourlyRate     REAL NOT NULL CHECK (HourlyRate > 0)
);

CREATE TABLE IF NOT EXISTS Vehicles (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId INTEGER NOT NULL REFERENCES Customers(Id) ON DELETE RESTRICT,
    Type       TEXT NOT NULL CHECK (Type IN ('PassengerCar', 'Van', 'Motorcycle')),
    Brand      TEXT NOT NULL,
    Model      TEXT NOT NULL,
    Year       INTEGER NOT NULL CHECK (Year >= 1900),
    Plate      TEXT NOT NULL UNIQUE,
    Vin        TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Parts (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Name          TEXT NOT NULL,
    CatalogNumber TEXT NOT NULL UNIQUE,
    UnitPrice     REAL NOT NULL CHECK (UnitPrice >= 0),
    Stock         INTEGER NOT NULL CHECK (Stock >= 0)
);

CREATE TABLE IF NOT EXISTS RepairOrders (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    VehicleId   INTEGER NOT NULL REFERENCES Vehicles(Id) ON DELETE RESTRICT,
    MechanicId  INTEGER REFERENCES Mechanics(Id) ON DELETE RESTRICT,
    Description TEXT NOT NULL,
    Status      TEXT NOT NULL DEFAULT 'Nowe'
                CHECK (Status IN ('Nowe', 'WTrakcie', 'Gotowe', 'Wydane', 'Anulowane')),
    CreatedAt   TEXT NOT NULL,
    ClosedAt    TEXT
);

CREATE TABLE IF NOT EXISTS LaborItems (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId     INTEGER NOT NULL REFERENCES RepairOrders(Id) ON DELETE CASCADE,
    MechanicId  INTEGER NOT NULL REFERENCES Mechanics(Id) ON DELETE RESTRICT,
    Description TEXT NOT NULL,
    Hours       REAL NOT NULL CHECK (Hours > 0),
    HourlyRate  REAL NOT NULL CHECK (HourlyRate > 0)
);

CREATE TABLE IF NOT EXISTS PartItems (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId   INTEGER NOT NULL REFERENCES RepairOrders(Id) ON DELETE CASCADE,
    PartId    INTEGER NOT NULL REFERENCES Parts(Id) ON DELETE RESTRICT,
    Quantity  INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice REAL NOT NULL CHECK (UnitPrice >= 0)
);

CREATE INDEX IF NOT EXISTS IX_Vehicles_Customer ON Vehicles(CustomerId);
CREATE INDEX IF NOT EXISTS IX_Orders_Vehicle ON RepairOrders(VehicleId);

CREATE TRIGGER IF NOT EXISTS TR_PartItems_Insert AFTER INSERT ON PartItems
BEGIN
    UPDATE Parts SET Stock = Stock - NEW.Quantity WHERE Id = NEW.PartId;
END;

CREATE TRIGGER IF NOT EXISTS TR_PartItems_Delete AFTER DELETE ON PartItems
BEGIN
    UPDATE Parts SET Stock = Stock + OLD.Quantity WHERE Id = OLD.PartId;
END;

CREATE TRIGGER IF NOT EXISTS TR_Orders_Cancel AFTER UPDATE OF Status ON RepairOrders
WHEN NEW.Status = 'Anulowane'
BEGIN
    DELETE FROM PartItems WHERE OrderId = NEW.Id;
END;

CREATE TRIGGER IF NOT EXISTS TR_Orders_Delete BEFORE DELETE ON RepairOrders
WHEN OLD.Status NOT IN ('Nowe', 'Anulowane')
BEGIN
    SELECT RAISE(ABORT, 'Można usunąć tylko zlecenie nowe lub anulowane.');
END;
