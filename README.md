
# Restaurant Ordering and Reservation Management System

A console-based Restaurant Ordering and Reservation Management System developed using C#. This project aims to simplify restaurant operations through organized order processing, table reservations, payment management, and record keeping.

## About the Project

The Restaurant Ordering and Reservation Management System is designed to manage essential restaurant activities through a menu-driven interface. It uses Object-Oriented Programming (OOP), custom-built data structures, and file handling to organize and maintain restaurant records.

The program is divided into separate management systems for orders, reservations, payments, history, and administration. These systems are connected through the main program in `Program.cs`.

## Features

1. Order Management

- Create customer orders with automatically generated order IDs.
- Edit existing orders, including customer information, ordered items, quantities, priority, and order type.
- Delete orders and undo the most recent deletion during the current program session.
- Support dine-in and takeout orders.
- Manage regular and priority orders using custom queue structures.
- Calculate order totals, amounts paid, remaining balances, and payment status.
- Save and load customer order records through `orders.txt`.

2. Reservation Management

- Load restaurant tables and their capacities from a text file.
- View table availability and reservation information.
- Create reservations and assign them to available tables.
- View, edit, and delete reservation records.
- Calculate reservation fees based on table capacity.
- Track reservation payments, remaining balances, and payment status.
- Save and load reservation records through text files.

3. Payment Management

- Accept payments for customer orders and table reservations.
- Support partial and full payments.
- Validate payment amounts, payment methods, and reference records.
- Generate payment IDs and maintain transaction records.
- Store payment details, including reference IDs, payment types, payment methods, amounts, and payment dates.
- Restore saved payment totals when the program starts.
- View payment and transaction records.

Available payment methods include GCash, Maya, PayPal, Wise, Credit, Debit, BDO, Cash, GoTyme, and Revolut.

4. History Management

- View previous customer orders.
- View reservation records.
- View payment and transaction histories.

5. Admin Management

- View the current restaurant menu.
- Add new menu items.
- Edit existing menu item names, categories, and prices.
- Delete menu items.
- Reset order, reservation, payment, and transaction records after confirmation.
- Preserve menu information and admin accounts when resetting program records.

## Data Structures and Algorithms

This project implements custom-built data structures instead of relying on the built-in collection classes from `System.Collections.Generic`.

| Data Structure | Purpose |
| --- | --- |
| MyList | Stores and manages collections of data such as menu items, orders, reservations, and payments. |
| MyStack | Implements Last-In, First-Out (LIFO) for undoing the most recent order deletion. |
| MyQueue | Implements First-In, First-Out (FIFO) for managing regular orders. |
| MyPriorityQueue | Processes orders according to priority and order number. |
| MySet | Stores unique order IDs and prevents duplicate active IDs. |
| MyMap | Organizes orders using key-value pairs for faster record lookup within the custom structure. |

These custom-built Abstract Data Types (ADTs) demonstrate array-based storage, searching, iteration, comparisons, resizing, and heap-based priority queue operations.

## Data Storage

The system uses text files to store and maintain information. This allows saved records to remain available after the program is closed.

| File | Description |
| --- | --- |
| `Data/menu.txt` | Stores restaurant menu records, including category, item name, and price. |
| `Data/orders.txt` | Stores customer order records. |
| `Data/tables.txt` | Stores restaurant table IDs and capacities. |
| `Data/reservations.txt` | Stores customer reservation records and assigned table IDs. |
| `Data/payments.txt` | Stores payment and transaction records. |

The `Data` folder contains the menu, table, reservation, and payment files, while `orders.txt` is stored in the project's working directory.

## Project Structure

```text
src/
│
├── Program.cs
├── Objects.cs
├── Libraries.cs
├── Format.cs
│
└── Functions/
    ├── OrderManagement.cs
    ├── ReservationManagement.cs
    ├── PaymentManagement.cs
    ├── HistoryManagement.cs
    └── AdminSystem.cs

Data/
├── menu.txt
├── tables.txt
├── reservations.txt
└── payments.txt

orders.txt
```

## Development Status

**Status: Under Development**

NOTE: New features, improvements, and system refinements are continuously being implemented throughout the development process.

## Developers

**Leader**
- Justine Roy M. Sacman

**Members**
- Clarissa Marie G. Banquil
- Jhannah Lou E. Dagpin
- Clarisse M. Cantomayor
- Sophia Ericka P. Aspe
- Sophia Loren J. Cabaya

**Program**
- Bachelor of Science in Information Technology (BSIT)
