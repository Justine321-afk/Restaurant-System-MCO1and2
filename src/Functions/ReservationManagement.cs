using System;
using System.IO;
using Libraries;
using Format;
using Objects;

namespace ReserveSystem
{
    public class ReservationManagement
    {
        private Format.Message message = new Format.Message();
        private Format.System format = new Format.System();

        private MyList<TableReserve> tables = new MyList<TableReserve>();
        private MyList<Reservation> reservations = new MyList<Reservation>();

        private int nextReservation = 1;

        private const string TableFile = "Data/tables.txt";
        private const string ReservationFile = "Data/reservations.txt";

        public ReservationManagement()
        {
            LoadTables();
            LoadReservations();
        }

        public int ReservationCount
        {
            get { return reservations.Count; }
        }

        public Reservation GetReservation(int index)
        {
            return reservations.Get(index);
        }

        public void DisplayReservationMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();
                format.Line(); format.Title("Reservation Management"); format.Line();
                Console.WriteLine();
                Console.WriteLine($"  {"1. Create Reservation",-28}{"4. View Reservations",-10}");
                Console.WriteLine($"  {"2. Edit Reservation",-28}{"5. Return to Main Menu",-10}");
                Console.WriteLine($"  {"3. Delete Reservation",-28}" + "\n");
                format.Line();

                Console.Write("\n" + "Enter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option. Please enter a valid number: ");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1:
                        CreateReserve();
                        break;

                    case 2:
                        EditReserve();
                        break;

                    case 3:
                        DeleteReserve();
                        break;

                    case 4:
                        DisplayReservations();
                        break;

                    case 5:
                        run = false;
                        break;

                    default:
                        message.DisplayInRed("Invalid option.");
                        Console.ReadKey();
                        break;
                }

            } while (run);
        }

        public void LoadTables()
        {
            tables.Clear();

            if (!File.Exists(TableFile))
            {
                return;
            }

            string[] lines = File.ReadAllLines(TableFile);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] data = lines[i].Split(',');

                if (data.Length != 2)
                {
                    continue;
                }

                string tableID = data[0].Trim();

                if (!int.TryParse(data[1].Trim(), out int capacity))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(tableID) || capacity <= 0)
                {
                    continue;
                }

                if (FindTable(tableID) != null)
                {
                    continue;
                }

                tables.Add(new TableReserve(tableID, capacity));
            }

            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation reservation = reservations.Get(i);
                TableReserve? table = FindTable(reservation.TableID);

                if (table != null && !table.IsReserved)
                {
                    table.Reservation = reservation;
                }
            }
        }

        public void LoadReservations()
        {
            reservations.Clear();

            for (int i = 0; i < tables.Count; i++)
            {
                tables.Get(i).Reservation = null;
            }

            nextReservation = 1;

            if (!File.Exists(ReservationFile))
            {
                return;
            }

            string[] lines = File.ReadAllLines(ReservationFile);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] data = lines[i].Split('|');

                if (data.Length != 7)
                {
                    continue;
                }

                string id = data[0].Trim();
                string tableID = data[1].Trim();
                string customerName = data[2];

                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(tableID) || string.IsNullOrWhiteSpace(customerName))
                {
                    continue;
                }

                if (!DateTime.TryParse(data[3], out DateTime reservationDate))
                {
                    continue;
                }

                if (!int.TryParse(data[4], out int guests) || guests <= 0)
                {
                    continue;
                }

                if (!decimal.TryParse(data[5], out decimal totalAmount) || totalAmount < 0)
                {
                    continue;
                }

                if (!decimal.TryParse(data[6], out decimal amountPaid) || amountPaid < 0)
                {
                    continue;
                }

                Reservation reservation = new Reservation(id, customerName, reservationDate, guests, tableID);

                reservation.TotalAmount = totalAmount;
                reservation.AmountPaid = amountPaid;
                reservations.Add(reservation);
                TableReserve? table = FindTable(tableID);

                if (table != null && !table.IsReserved && guests <= table.Capacity)
                {
                    table.Reservation = reservation;
                }

                if (id.StartsWith("RES", StringComparison.OrdinalIgnoreCase))
                {
                    string numberPart = id.Substring(3);

                    if (int.TryParse(numberPart, out int number) && number >= nextReservation)
                    {
                        nextReservation = number + 1;
                    }
                }
            }
        }

        public void SaveReservations()
        {
            string? directory = Path.GetDirectoryName(ReservationFile);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (StreamWriter writer = new StreamWriter(ReservationFile, false))
            {
                for (int i = 0; i < reservations.Count; i++)
                {
                    Reservation reservation = reservations.Get(i);
                    writer.WriteLine($"{reservation.ID}|" + $"{reservation.TableID}|" + $"{reservation.CustomerName}|" + $"{reservation.ReservationDate}|" + $"{reservation.Guests}|" + $"{reservation.TotalAmount}|" + $"{reservation.AmountPaid}");
                }
            }
        }

        private TableReserve? FindTable(string tableID)
        {
            for (int i = 0; i < tables.Count; i++)
            {
                TableReserve table = tables.Get(i);

                if (table.ID.Equals(tableID, StringComparison.OrdinalIgnoreCase))
                {
                    return table;
                }
            }

            return null;
        }

        private Reservation? FindReservation(string reservationID)
        {
            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation reservation = reservations.Get(i);

                if (reservation.ID.Equals(reservationID, StringComparison.OrdinalIgnoreCase))
                {
                    return reservation;
                }
            }

            return null;
        }

        public void DisplayTableLayout()
        {
            Console.WriteLine("\n");

            format.Line(); format.Title("TABLE LAYOUT"); format.Line();
            Console.WriteLine($"{"Table ID",-10}{"Name",-12}{"Capacity",-10}{"Guests",-8}{"Fee",-10}{"Status",-8}");
            format.Line();

            for (int i = 0; i < tables.Count; i++)
            {
                TableReserve table = tables.Get(i);

                if (table.IsReserved)
                {
                    Reservation reserve = table.Reservation!;
                    Console.WriteLine($"{table.ID,-10} {reserve.CustomerName,-12} {table.Capacity,-10} {reserve.Guests,-8} $ {table.ReservationFee,-10:F2} {"Reserved",-8}");
                }
                
                else
                {
                    Console.WriteLine($"{table.ID,-10} {"NA",-12} {table.Capacity,-10} {"NA",-8} $ {table.ReservationFee,-10:F2} {"Empty",-8}");
                }
            }

            format.Line();
        }

        public void CreateReserve()
        {
            if (tables.Count == 0)
            {
                message.DisplayInRed("\n" + "No tables are available.");
                Console.ReadKey();
                return;
            }

            bool creating = true;

            while (creating)
            {
                Console.Clear();
                format.Line(); format.Title("Customer Information"); format.Line();
                string customerName;

                do
                {
                    Console.Write("\n" + "Customer Name: ");
                    customerName = Console.ReadLine()?.Trim() ?? "";

                    if (string.IsNullOrWhiteSpace(customerName))
                    {
                        message.DisplayInRed("Name cannot be empty.");
                    }
                    
                    else if (customerName.Contains('|'))
                    {
                        message.DisplayInRed("Name cannot contain the | character.");
                        customerName = "";
                    }

                } while (string.IsNullOrWhiteSpace(customerName));

                DateTime reservationDate;

                while (true)
                {
                    Console.Write("Date of Reservation [MM/dd/yyyy]: ");
                    string dateInput = Console.ReadLine() ?? "";

                    Console.Write("Time of Reservation [h:mm tt]: ");
                    string timeInput = Console.ReadLine() ?? "";

                    if (DateTime.TryParse(dateInput, out DateTime date) && DateTime.TryParse(timeInput, out DateTime time))
                    {
                        DateTime combinedDateTime = date.Date.Add(time.TimeOfDay);

                        if (combinedDateTime > DateTime.Now)
                        {
                            reservationDate = combinedDateTime;
                            break;
                        }

                        message.DisplayInRed("Reservation must be in the future.");
                    }
                    
                    else
                    {
                        message.DisplayInRed("Invalid date or time.");
                    }
                }

                int guests;

                while (true)
                {
                    Console.Write("Number of Party/Guests: ");

                    if (int.TryParse(Console.ReadLine(), out guests) && guests > 0)
                    {
                        break;
                    }

                    message.DisplayInRed("Invalid number of guests.");
                }

                DisplayTableLayout();
                TableReserve? selectedTable = null;

                while (selectedTable == null)
                {
                    Console.Write("\nEnter Table ID: ");
                    string tableID = Console.ReadLine()?.Trim() ?? "";

                    selectedTable = FindTable(tableID);

                    if (selectedTable == null)
                    {
                        message.DisplayInRed("Table not found.");
                        continue;
                    }

                    if (selectedTable.IsReserved)
                    {
                        message.DisplayInRed("Table is already reserved.");
                        selectedTable = null;
                        continue;
                    }

                    if (guests > selectedTable.Capacity)
                    {
                        message.DisplayInRed($"Table capacity is only {selectedTable.Capacity}.");

                        selectedTable = null;
                        continue;
                    }
                }

                string reservationID = $"RES{nextReservation:D5}";

                Reservation reservation = new Reservation(reservationID, customerName, reservationDate, guests, selectedTable.ID);
                reservation.TotalAmount = selectedTable.ReservationFee;
                selectedTable.Reservation = reservation;
                reservations.Add(reservation);
                
                nextReservation++;
                
                SaveReservations();
                
                Console.Clear();
                
                DisplayTableLayout();

                Console.WriteLine("\n" + "Reservation made! Layout Updated." + "\n");
                Console.WriteLine($"  Reservation ID: {reservation.ID}" + "\n");
                Console.WriteLine($"  ( {selectedTable.ID} )");
                Console.WriteLine($"  Reserved by                  : {reservation.CustomerName}");
                Console.WriteLine($"  Number of Party/Guests       : {reservation.Guests}");
                Console.WriteLine($"  Reserved on                  : {reservation.ReservationDate.ToString("MMMM dd, yyyy, h:mm tt")}");
                Console.WriteLine($"  Reservation Fee              : {reservation.TotalAmount:C}");

                while (true)
                {
                    Console.Write("\n" + "Want to Reserve another Table? (Y/N): ");
                    string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                    if (answer == "Y")
                    {
                        creating = true;
                        break;
                    }
                    
                    else if (answer == "N")
                    {
                        creating = false;
                        break;
                    }

                    message.DisplayInRed("Invalid input. Enter Y or N.");
                }
            }
        }

        public void DisplayReservations()
        {
            Console.Clear();
            format.Line(); format.Title("Reservation Records"); format.Line();

            if (reservations.Count == 0)
            {
                Console.WriteLine("\n" + "No reservations available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"{"Reservation ID",-15} {"Customer Name",-20} {"Guests",-10} {"Date & Time",-22} {"Amount"}");
            format.Line();

            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation reservation = reservations.Get(i);
                Console.WriteLine($"{reservation.ID,-15} " + $"{reservation.CustomerName,-20} " + $"{reservation.Guests,-10} " + $"{reservation.ReservationDate.ToString("MM/dd/yyyy h:mm tt"),-22} " + $"${reservation.TotalAmount:F2}");
            }

            format.Line();

            Console.WriteLine("\n" + "Press any key to continue: ");
            Console.ReadKey();
        }

        public void EditReserve()
        {
            Console.Clear();

            format.Line(); format.Title("Edit Reservation"); format.Line();
            Console.Write("\n" + "Enter Reservation ID: ");
            
            string id = Console.ReadLine()?.Trim() ?? "";

            Reservation? reservation = FindReservation(id);

            if (reservation == null)
            {
                message.DisplayInRed("\n" + "Reservation not found.");
                Console.ReadKey();
                return;
            }

            bool editing = true;

            while (editing)
            {
                Console.Clear();

                format.Line(); format.Title("Edit Reservation"); format.Line();

                Console.WriteLine("\n" + $"Reservation ID : {reservation.ID}");
                Console.WriteLine($"Table ID       : {reservation.TableID}");
                Console.WriteLine($"Customer Name  : {reservation.CustomerName}");
                Console.WriteLine($"Date & Time    : {reservation.ReservationDate}");
                Console.WriteLine($"Guests         : {reservation.Guests}");

                Console.WriteLine("\n" + $"{"1. Edit Customer Name",-25} {"3. Edit Number of Guests",-20}");
                Console.WriteLine($"{"2. Edit Date & Time",-25} {"4. Return to Menu",-20}");

                Console.Write("\n" + "Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                    {
                        string name;

                        while (true)
                        {
                            Console.Write("\n" + "New Customer Name: ");
                            name = Console.ReadLine()?.Trim() ?? "";

                            if (string.IsNullOrWhiteSpace(name) || name.Contains('|'))
                            {
                                message.DisplayInRed("Invalid customer name.");
                                continue;
                            }

                            break;
                        }

                        reservation.CustomerName = name;
                        SaveReservations();

                        message.DisplayInGreen("\n" + "Name updated successfully!");
                        Console.ReadKey();
                        break;
                    }

                    case "2":
                    {
                        DateTime newDate;

                        while (true)
                        {
                            Console.Write("\n" + "New Date & Time [MM/dd/yyyy h:mm tt]: ");

                            string input = Console.ReadLine() ?? "";

                            if (DateTime.TryParse(input, out newDate) && newDate > DateTime.Now)
                            {
                                break;
                            }

                            message.DisplayInRed("Invalid date/time.");
                        }

                        reservation.ReservationDate = newDate;

                        SaveReservations();

                        message.DisplayInGreen("\n" + "Date and time updated successfully!");
                        Console.ReadKey();
                        break;
                    }

                    case "3":
                    {
                        int newGuests;

                        while (true)
                        {
                            Console.Write("\n" + "New Number of Guests: ");

                            if (int.TryParse(Console.ReadLine(), out newGuests) && newGuests > 0)
                            {
                                break;
                            }

                            message.DisplayInRed("Invalid guest count.");
                        }

                        TableReserve? assignedTable = FindTable(reservation.TableID);

                        if (assignedTable != null &&newGuests > assignedTable.Capacity)
                        {
                            message.DisplayInRed($"This table can only accommodate {assignedTable.Capacity} guests.");

                            Console.ReadKey();
                            break;
                        }

                        reservation.Guests = newGuests;

                        SaveReservations();

                        message.DisplayInGreen("\n" + "Guest count updated successfully!");
                        Console.ReadKey();
                        break;
                    }

                    case "4":
                        editing = false;
                        break;

                    default:
                        message.DisplayInRed("\n" + "Invalid option.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public void DeleteReserve()
        {
            Console.Clear();

            format.Line();
            format.Title("Delete Reservation");
            format.Line();

            if (reservations.Count == 0)
            {
                message.DisplayInRed("\n" + "No reservations available.");
                Console.ReadKey();
                return;
            }

            Console.Write("\n" + "Enter Reservation ID: ");
            string id = Console.ReadLine()?.Trim() ?? "";

            int reservationIndex = -1;

            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation reservation = reservations.Get(i);

                if (reservation.ID.Equals(id, StringComparison.OrdinalIgnoreCase))
                {
                    reservationIndex = i;
                    break;
                }
            }

            if (reservationIndex == -1)
            {
                message.DisplayInRed("\n" + "Reservation not found.");
                Console.ReadKey();
                return;
            }

            Reservation selectedReservation = reservations.Get(reservationIndex);
            TableReserve? assignedTable = FindTable(selectedReservation.TableID);

            format.SubTitle("Reservation" + "\n");

            Console.WriteLine($"Reservation ID : {selectedReservation.ID}");
            Console.WriteLine($"Customer Name  : {selectedReservation.CustomerName}");
            Console.WriteLine($"Guests         : {selectedReservation.Guests}");
            Console.WriteLine($"Date & Time    : {selectedReservation.ReservationDate.ToString("MMMM dd, yyyy, h:mm tt")}");
            Console.WriteLine($"Table ID       : {selectedReservation.TableID}");

            while (true)
            {
                Console.Write("\nDelete this reservation? (Y/N): ");
                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    reservations.RemoveAt(reservationIndex);

                    if (assignedTable != null && assignedTable.Reservation != null && assignedTable.Reservation.ID == selectedReservation.ID)
                    {
                        assignedTable.Reservation = null;
                    }

                    SaveReservations();

                    message.DisplayInGreen("\n" + "Reservation deleted successfully!");
                    Console.WriteLine("Table is now available.");

                    Console.ReadKey();
                    return;
                }
                else if (answer == "N")
                {
                    message.DisplayInGreen("\n" + "Deletion cancelled.");
                    Console.ReadKey();
                    return;
                }

                message.DisplayInRed("Invalid input. Enter Y or N.");
            }
        }

        public Reservation? FindReservationByTableID(string tableID)
        {
            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation reservation = reservations.Get(i);

                if (reservation.TableID.Equals(tableID, StringComparison.OrdinalIgnoreCase))
                {
                    return reservation;
                }
            }

            return null;
        }

        public void ResetReservations()
        {
            reservations.Clear();

            for (int i = 0; i < tables.Count; i++)
            {
                tables.Get(i).Reservation = null;
            }

            nextReservation = 1;
            SaveReservations();
        }
    }
}                 
