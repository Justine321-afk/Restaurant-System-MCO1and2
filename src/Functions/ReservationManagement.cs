using System;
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

        public ReservationManagement()
        {
            LoadTables();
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
                    case 1: CreateReserve(); break;
                    case 2: EditReserve(); break;
                    case 3: DeleteReserve(); break;
                    case 4: DisplayReservations(); break;
                    case 5: run = false; break;
                    default: break;
                }

            } while (run);
        }
        
        // Load table menu from tables text flie
        public void LoadTables()
        {
            Console.Clear();
            string filePath = "tables.txt";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Table file not found.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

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

                tables.Add(new TableReserve(tableID, capacity));
            }
        }
        
        // Table layout. Like Restaurant Menu, but instead its tables
        public void DisplayTableLayout()
        {
            Console.WriteLine("\n");
            format.Line(); format.Title("TABLE LAYOUT"); format.Line();

            Console.WriteLine($"{"Table ID",-10}{"Name",-12}{"Capacity",-10}{"Guests",-8}{"Fee",-10}{"Status",-8}" );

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
            bool creating = true;

            while (creating)
            {
                Console.Clear();

                format.Line(); format.Title("Customer Information"); format.Line();
                
                // Fpr customers' name
                string customerName;
                
                do
                {
                    Console.Write("\n" + "Customer Name: ");
                    customerName = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(customerName))
                    {
                        message.DisplayInRed("Name cannot be empty.");
                    }

                } while (string.IsNullOrWhiteSpace(customerName));
                
                // Stored and declared separately
                DateTime reservationDate;
                DateTime reservationTime;

                while (true)
                {
                    // Date to Reserve
                    Console.Write("Date of Reservation [MM/dd/yyyy]: ");
                    string dateInput = Console.ReadLine() ?? "";
                    
                    // Time to Reserve
                    Console.Write("Time of Reservation [h:mm tt]: ");
                    string timeInput = Console.ReadLine() ?? "";
                    
                    // Combines the Date and Time to store as a single Date & Time rather than separately
                    if (DateTime.TryParse(dateInput, out reservationDate) && DateTime.TryParse(timeInput, out reservationTime))
                    {
                        DateTime combinedDateTime = reservationDate.Date.Add(reservationTime.TimeOfDay);

                        if (combinedDateTime > DateTime.Now)
                        {
                            reservationDate = combinedDateTime;
                            break;
                        }

                        Console.WriteLine("Reservation must be in the future.");
                    }
                    
                    else
                    {
                        Console.WriteLine("Invalid date or time.");
                    }
                }

                int guests;

                while (true)
                {
                    Console.Write("Number of Party/Guests: ");

                    if (int.TryParse(Console.ReadLine(), out guests)
                        && guests > 0)
                    {
                        break;
                    }

                    Console.WriteLine("Invalid number of guests.");
                }

                // Display available tables.
                DisplayTableLayout();

                // Select a table.
                TableReserve? selectedTable = null;

                while (selectedTable == null)
                {
                    Console.Write("\nEnter Table ID: ");

                    string tableID = Console.ReadLine() ?? "";

                    for (int i = 0; i < tables.Count; i++)
                    {
                        TableReserve table = tables.Get(i);

                        if (table.ID.Equals(
                            tableID,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            selectedTable = table;
                            break;
                        }
                    }
                    
                    // Checks whether Table exists or nah
                    if (selectedTable == null)
                    {
                        message.DisplayInRed("Table not found.");
                        continue;
                    }
                    
                    // Checks if Table is reserved or nah
                    if (selectedTable.IsReserved)
                    {
                        message.DisplayInRed("Table is already reserved.");
                        selectedTable = null;
                        continue;
                    }
                    
                    // Checks if Guests matches the Tables' capacity
                    if (guests > selectedTable.Capacity)
                    {
                        Console.WriteLine($"Table capacity is only {selectedTable.Capacity}.");
                        selectedTable = null;
                        continue;
                    }
                }

                // Create reservation.
                string reservationID = $"RES{nextReservation:D5}";
                Reservation reservation = new Reservation(reservationID, customerName, reservationDate, guests);

                // Reservation pricing
                reservation.TotalAmount = selectedTable.ReservationFee;

                // Assign reservation to table.
                selectedTable.Reservation = reservation;

                // Store reservation.
                reservations.Add(reservation);
                nextReservation++;

                // Display updated layout.
                Console.Clear();

                DisplayTableLayout();

                Console.WriteLine("\n" + "Reservation made! Layout Updated." + "\n");

                Console.WriteLine($"  Reservation ID: {reservation.ID}" + "\n");
                
                Console.WriteLine($"  ( {selectedTable.ID} ):");
                Console.WriteLine($"  Reserved by: {reservation.CustomerName}");
                Console.WriteLine($"  Number of Party/Guests: {reservation.Guests}");
                Console.WriteLine($"  Reserved on: {reservation.ReservationDate.ToString("MMMM dd, yyyy, h:mm tt")}");
                Console.WriteLine($"  Reservation Fee: ${reservation.TotalAmount:F2}");

                // Ask if user wants another reservation.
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

                    Console.WriteLine("Invalid input. Enter Y or N.");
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

            Reservation? reservation = null;
            int reservationIndex = -1;

            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation current = reservations.Get(i);

                if (current.ID.Equals(id, StringComparison.OrdinalIgnoreCase))
                {
                    reservation = current;
                    reservationIndex = i;
                    break;
                }
            }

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

                            do
                            {
                                Console.Write("\n" + "New Customer Name: ");
                                name = Console.ReadLine() ?? "";

                            } while (string.IsNullOrWhiteSpace(name));

                            reservation.CustomerName = name;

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

                                Console.WriteLine("Invalid guest count.");
                            }

                            TableReserve? assignedTable = null;

                            for (int i = 0; i < tables.Count; i++)
                            {
                                TableReserve table = tables.Get(i);

                                if (table.Reservation != null && table.Reservation.ID == reservation.ID)
                                {
                                    assignedTable = table;
                                    break;
                                }
                            }

                            if (assignedTable != null && newGuests > assignedTable.Capacity)
                            {
                                Console.WriteLine("\n" + $"This table can only accommodate {assignedTable.Capacity} guests.");
                                Console.ReadKey();
                                break;
                            }

                            reservation.Guests = newGuests;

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

            format.Line(); format.Title("Delete Reservation"); format.Line();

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

            // Find the table assigned to this reservation
            TableReserve? assignedTable = null;

            for (int i = 0; i < tables.Count; i++)
            {
                TableReserve table = tables.Get(i);

                if (table.Reservation != null && table.Reservation.ID == selectedReservation.ID)
                {
                    assignedTable = table;
                    break;
                }
            }


            format.SubTitle("Reservation" + "\n");
            Console.WriteLine($"Reservation ID : {selectedReservation.ID}");
            Console.WriteLine($"Customer Name  : {selectedReservation.CustomerName}");
            Console.WriteLine($"Guests         : {selectedReservation.Guests}");
            Console.WriteLine($"Date & Time    : {selectedReservation.ReservationDate.ToString("MMMM dd, yyyy, h:mm tt")}");

            if (assignedTable != null)
            {
                Console.WriteLine($"Table ID       : {assignedTable.ID}");
            }

            // Confirm deletion.
            while (true)
            {
                Console.Write("\nDelete this reservation? (Y/N): ");

                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    // Remove the reservation.
                    reservations.RemoveAt(reservationIndex);

                    // Release the assigned table.
                    if (assignedTable != null)
                    {
                        assignedTable.Reservation = null;
                    }

                    message.DisplayInGreen("\n" + "Reservation deleted successfully! ");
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
            for (int i = 0; i < tables.Count; i++)
            {
                TableReserve table = tables.Get(i);

                if (table.ID.Equals(tableID, StringComparison.OrdinalIgnoreCase))
                {
                    return table.Reservation;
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
        }
    }
}