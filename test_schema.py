"""Testy ograniczeń bazy danych (tab. 6 w dokumentacji).

Uruchomienie z katalogu repozytorium: python test_schema.py
"""
import sqlite3
from pathlib import Path

SQL = Path(__file__).resolve().parent / "SerwisSamochodowy" / "Sql" / "schema.sql"


def new_db():
    db = sqlite3.connect(":memory:")
    db.execute("PRAGMA foreign_keys = ON")
    db.executescript(SQL.read_text(encoding="utf-8-sig"))
    db.executescript("""
        INSERT INTO Customers VALUES (1, 'Jan', 'Test', '600000000', '');
        INSERT INTO Mechanics VALUES (1, 'Adam', 'Test', '700000000', '', 100);
        INSERT INTO Vehicles  VALUES (1, 1, 'PassengerCar', 'Ford', 'Focus', 2015, 'RZ 00000', '');
        INSERT INTO Parts     VALUES (1, 'Filtr', 'F-1', 10, 5);
    """)
    return db


def order(db, status="Nowe", parts=0):
    db.execute("INSERT INTO RepairOrders VALUES (1, 1, 1, 'test', ?, '2026-01-01', NULL)", (status,))
    if parts:
        db.execute("INSERT INTO PartItems VALUES (1, 1, 1, ?, 10)", (parts,))


def stock(db):
    return db.execute("SELECT Stock FROM Parts WHERE Id = 1").fetchone()[0]


def rejected(db, sql):
    try:
        db.execute(sql)
    except sqlite3.IntegrityError:
        return True
    return False


def too_many_parts():
    db = new_db()
    order(db)
    return rejected(db, "INSERT INTO PartItems VALUES (1, 1, 1, 6, 10)") and stock(db) == 5


def delete_active_order():
    db = new_db()
    order(db, "WTrakcie")
    return rejected(db, "DELETE FROM RepairOrders WHERE Id = 1")


def delete_customer_with_vehicle():
    db = new_db()
    return rejected(db, "DELETE FROM Customers WHERE Id = 1")


def delete_used_part():
    db = new_db()
    order(db, parts=2)
    return rejected(db, "DELETE FROM Parts WHERE Id = 1")


def cancel_order_returns_parts():
    db = new_db()
    order(db, parts=2)
    db.execute("UPDATE RepairOrders SET Status = 'Anulowane' WHERE Id = 1")
    return stock(db) == 5


def delete_new_order_returns_parts():
    db = new_db()
    order(db, parts=2)
    db.execute("DELETE FROM RepairOrders WHERE Id = 1")
    return stock(db) == 5


TESTS = [
    ("Dodanie większej liczby części niż stan magazynu", too_many_parts),
    ("Usunięcie zlecenia w statusie innym niż nowe lub anulowane", delete_active_order),
    ("Usunięcie klienta, który ma pojazd", delete_customer_with_vehicle),
    ("Usunięcie części użytej w zleceniu", delete_used_part),
    ("Anulowanie zlecenia z częściami", cancel_order_returns_parts),
    ("Usunięcie nowego zlecenia z częściami", delete_new_order_returns_parts),
]

if __name__ == "__main__":
    results = [(name, test()) for name, test in TESTS]
    for name, ok in results:
        print("OK  " if ok else "BŁĄD", name)
    raise SystemExit(0 if all(ok for _, ok in results) else 1)