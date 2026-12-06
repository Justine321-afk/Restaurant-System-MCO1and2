using System;
using Format;
using Libraries;
using Objects;
using OrderingSystem;
using ReserveSystem;
using PaymentSystem;
using HistorySystem;

namespace AdminSystem
{
    public class AdminManagement
    {
        private Format.Message message = new Format.Message();
        private Format.System header = new Format.System();

        private OrderManagement orderManagement;
        private ReservationManagement reservationManagement;
        private PaymentManagement paymentManagement;

        public AdminManagement(OrderManagement orderManagement, ReservationManagement reservationManagement, PaymentManagement paymentManagement)
        {
            this.orderManagement = orderManagement;
            this.reservationManagement = reservationManagement;
            this.paymentManagement = paymentManagement;
        }

        public void DisplayAdminLogin()
        {
            bool running = true;

            do
            {
                string[] validUsername = { "ADMIN0000", "ADMIN0001", "ADMIN0002" };
                string[] validPassword = { "admin@2137", "admin@2138", "admin@2139" };

                Console.Clear();
                header.Line(); header.Title("ADMIN LOGIN"); header.Line();
                Console.WriteLine("To access the Admin Management, enter these details:" + "\n");
                Console.WriteLine("  Username: ADMIN0000");
                Console.WriteLine("  Password: admin@2137" + "\n");

                Console.Write("Enter Username: ");
                string username = Console.ReadLine() ?? "";

                Console.Write("Enter Password: ");
                string password = Console.ReadLine() ?? "";

                if (username == validUsername[0])
                {
                    if (password == validPassword[0])
                    {
                        Console.WriteLine();
                        header.SubTitle("Welcome ADMIN!");
                        running = false;
                    }

                    else
                    {
                        Console.WriteLine("Wrong password! Try again.");
                    }
                }

                else
                {
                    Console.WriteLine("Wrong username! Try again.");
                }

                Console.ReadKey();

            } while (running);
        }

        public void DisplayAdminMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();
                Console.WriteLine("--------------------------------------------------------");
                Console.WriteLine("                     Admin Management                   ");
                Console.WriteLine("--------------------------------------------------------" + "\n");
                Console.WriteLine($"  {"1. Modify the Menu",-28} {"3. View Login Accounts",-10}");
                Console.WriteLine($"  {"2. Reset the Program",-28} {"4. Return to Main Menu",-10}" + "\n");
                Console.WriteLine("--------------------------------------------------------");

                Console.Write("\nEnter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option. Please enter a valid number. ");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1: ModifyMenu(); break;
                    case 2: ResetProgram(); break;
                    case 3: LoginAccess(); break;
                    case 4: run = false; break;
                    default: break;
                }

            } while (run);
        }

        private void ModifyMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();

                Console.WriteLine("--------------------------------------------------------");
                Console.WriteLine("                       Modify Menu                      ");
                Console.WriteLine("--------------------------------------------------------" + "\n");

                Console.WriteLine($"  {"1. Add Menu Item",-28} {"4. View Menu",-10}");
                Console.WriteLine($"  {"2. Edit Menu Item",-28} {"5. Return",-10}");
                Console.WriteLine("  3. Delete Menu Item");

                Console.WriteLine("\n--------------------------------------------------------");

                Console.Write("\nEnter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option. Please enter a valid number.");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1: AddMenuItem(); break;
                    case 2: EditMenuItem(); break;
                    case 3: DeleteMenuItem(); break;
                    case 4: ViewMenu(); break;
                    case 5: run = false; break;
                    default: message.DisplayInRed("Invalid option. Please select from 1 to 5."); Console.ReadKey(); break;
                }

            } while (run);
        }

        private void AddMenuItem()
        {
            Console.Clear();

            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("                      Add Menu Item                     ");
            Console.WriteLine("--------------------------------------------------------");

            string[] categories = { "Main Dish", "Comfort Foods", "Street Foods", "Asian Cuisine", "Snacks & Fast Food", "Pastries", "Desserts", "Refreshments", "Coffee & Specialty Drinks", "Mocktails & Signature Drinks" };

            Console.WriteLine("\nCategories:\n");

            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {categories[i]}");
            }

            int categoryChoice;

            while (true)
            {
                Console.Write("\nSelect Category: ");

                if (int.TryParse(Console.ReadLine(), out categoryChoice)
                    && categoryChoice >= 1
                    && categoryChoice <= categories.Length)
                {
                    break;
                }

                message.DisplayInRed("Invalid category selection.");
            }

            string category = categories[categoryChoice - 1];

            string name;

            while (true)
            {
                Console.Write("Enter Menu Item Name: ");
                name = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(name))
                {
                    message.DisplayInRed("Name cannot be empty.");
                    continue;
                }

                if (name.Contains(','))
                {
                    message.DisplayInRed("Name cannot contain commas.");
                    continue;
                }

                bool exists = false;

                for (int i = 0; i < orderManagement.MenuCount; i++)
                {
                    Menu item = orderManagement.GetMenuItem(i);

                    if (item.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    message.DisplayInRed("Menu item already exists.");
                    continue;
                }

                break;
            }

            decimal price;

            while (true)
            {
                Console.Write("Enter Price: $");

                if (decimal.TryParse(Console.ReadLine(), out price)
                    && price > 0)
                {
                    break;
                }

                message.DisplayInRed("Invalid price. Enter a valid amount greater than 0.");
            }

            Menu newItem = new Menu(category, name, price);

            orderManagement.AddMenuItem(newItem);

            message.DisplayInGreen("\nMenu item added successfully!\n");

            Console.WriteLine($"Category : {newItem.Category}");
            Console.WriteLine($"Name     : {newItem.Name}");
            Console.WriteLine($"Price    : ${newItem.Price:F2}");

            Console.Write("\nPress any key to continue: ");
            Console.ReadKey();
        }

        private void EditMenuItem()
        {
            Console.Clear();

            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("                      Edit Menu Item                    ");
            Console.WriteLine("--------------------------------------------------------");

            if (orderManagement.MenuCount == 0)
            {
                Console.WriteLine("\nNo menu items available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < orderManagement.MenuCount; i++)
            {
                Menu item = orderManagement.GetMenuItem(i);

                Console.WriteLine(
                    $"  {i + 1}. {item.Name,-30} ${item.Price:F2}"
                );
            }

            int selection;

            while (true)
            {
                Console.Write("\nSelect item to edit: ");

                if (int.TryParse(Console.ReadLine(), out selection)
                    && selection >= 1
                    && selection <= orderManagement.MenuCount)
                {
                    break;
                }

                message.DisplayInRed("Invalid selection.");
            }

            Menu selectedItem = orderManagement.GetMenuItem(selection - 1);

            Console.Clear();

            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("                      Edit Menu Item                    ");
            Console.WriteLine("--------------------------------------------------------");

            Console.WriteLine($"\nCurrent Name     : {selectedItem.Name}");
            Console.WriteLine($"Current Category : {selectedItem.Category}");
            Console.WriteLine($"Current Price    : ${selectedItem.Price:F2}");

            Console.WriteLine("\nLeave an input blank to keep its current value.");
            // Store proposed changes first
            string updatedName = selectedItem.Name;
            string updatedCategory = selectedItem.Category;
            decimal updatedPrice = selectedItem.Price;

            // Edit Name
            Console.Write("\nNew Name: ");
            string newName = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (newName.Contains(','))
                {
                    message.DisplayInRed("Names cannot contain commas.");
                    Console.ReadKey();
                    return;
                }

                for (int i = 0; i < orderManagement.MenuCount; i++)
                {
                    if (i == selection - 1)
                        continue;

                    Menu item = orderManagement.GetMenuItem(i);

                    if (item.Name.Equals(newName, StringComparison.OrdinalIgnoreCase))
                    {
                        message.DisplayInRed("Menu item already exists.");
                        Console.ReadKey();
                        return;
                    }
                }

                updatedName = newName;
            }

            // Edit Category
            string[] categories = { "Main Dish", "Comfort Foods", "Street Foods", "Asian Cuisine", "Snacks & Fast Food", "Pastries", "Desserts", "Refreshments", "Coffee & Specialty Drinks", "Mocktails & Signature Drinks" };

            Console.WriteLine("\nCategories:");

            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {categories[i]}");
            }

            Console.Write("\nNew Category (number, or Enter to skip): ");
            string categoryInput = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(categoryInput))
            {
                if (int.TryParse(categoryInput, out int categoryChoice) && categoryChoice >= 1 && categoryChoice <= categories.Length)
                {
                    updatedCategory = categories[categoryChoice - 1];
                }

                else
                {
                    message.DisplayInRed("Invalid category selection."); Console.ReadKey(); return;
                }
            }

            // Edit Price
            Console.Write("\nNew Price: $");
            string priceInput = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (decimal.TryParse(priceInput, out decimal newPrice) && newPrice > 0)
                {
                    updatedPrice = newPrice;
                }

                else
                {
                    message.DisplayInRed("Invalid price."); Console.ReadKey(); return;
                }
            }

            // Apply All Changes Only After Validation Succeeds
            selectedItem.Name = updatedName;
            selectedItem.Category = updatedCategory;
            selectedItem.Price = updatedPrice;

            orderManagement.SaveMenu();

            message.DisplayInGreen("\nMenu item updated successfully!\n");

            Console.WriteLine($"Name     : {selectedItem.Name}");
            Console.WriteLine($"Category : {selectedItem.Category}");
            Console.WriteLine($"Price    : ${selectedItem.Price:F2}");

            Console.Write("\nPress any key to continue: ");
            Console.ReadKey();
        }

        private void DeleteMenuItem()
        {
            Console.Clear();

            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("                     Delete Menu Item                   ");
            Console.WriteLine("--------------------------------------------------------");

            if (orderManagement.MenuCount == 0)
            {
                Console.WriteLine("\nNo menu items available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < orderManagement.MenuCount; i++)
            {
                Menu item = orderManagement.GetMenuItem(i);
                Console.WriteLine($"  {i + 1}. {item.Name,-30} ${item.Price:F2}");
            }

            int selection;

            while (true)
            {
                Console.Write("\nSelect item to delete: ");

                if (int.TryParse(Console.ReadLine(), out selection)
                    && selection >= 1
                    && selection <= orderManagement.MenuCount)
                {
                    break;
                }

                message.DisplayInRed("Invalid selection.");
            }

            Menu selectedItem = orderManagement.GetMenuItem(selection - 1);

            Console.Clear();

            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("                     Delete Menu Item                   ");
            Console.WriteLine("--------------------------------------------------------");

            Console.WriteLine($"\nName     : {selectedItem.Name}");
            Console.WriteLine($"Category : {selectedItem.Category}");
            Console.WriteLine($"Price    : ${selectedItem.Price:F2}");

            while (true)
            {
                Console.Write("\nAre you sure you want to delete this item? (Y/N): ");

                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    orderManagement.DeleteMenuItem(selection - 1);

                    message.DisplayInGreen("\nMenu item deleted successfully!");

                    Console.ReadKey();
                    return;
                }
                else if (answer == "N")
                {
                    Console.WriteLine("\nDeletion cancelled.");

                    Console.ReadKey();
                    return;
                }

                message.DisplayInRed("Invalid input. Enter Y or N.");
            }
        }

        private void ViewMenu()
        {
            Console.Clear();

            orderManagement.DisplayMenu();

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private void ResetProgram()
        {
            orderManagement.ResetOrders();
            reservationManagement.ResetReservations();
            paymentManagement.ResetPayments();

            Console.Clear();

            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("                     Reset Program                      ");
            Console.WriteLine("--------------------------------------------------------");

            Console.WriteLine("\nWARNING: This will permanently clear:");
            Console.WriteLine("  - All existing orders");
            Console.WriteLine("  - All existing reservations");
            Console.WriteLine("  - All payment records");
            Console.WriteLine("  - All transaction histories");

            Console.WriteLine("\nYour menu and admin accounts will remain unchanged.");

            Console.Write("\nAre you sure you want to continue? (Y/N): ");
            string confirmation = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (confirmation != "Y")
            {
                message.DisplayInRed("\nProgram reset cancelled.");
                Console.ReadKey();
                return;
            }

            // Reset operations will go here.
            message.DisplayInGreen("\nProgram data has been reset successfully!");
            Console.ReadKey();
        }
        
        public void LoginAccess()
        {
            Console.Clear();
            
            header.Line(); header.Title("Login Credentials"); header.Line();
            Console.WriteLine();
            string[] username = { "ADMIN0000", "ADMIN0001", "ADMIN0002" };
            string[] password = { "admin@2137", "admin@2138", "admin@2139" };
            string[] idleu = { "USER0000", "USER0001", "USER0002" };
            string[] idlep = { "user@2317", "user@2318", "user@2319"};
            string[] offlineu = { "PERSON0000", "PERSON0001", "PERSON0002" };
            string[] offlinep = { "person@2713", "person@2813", "person@2913"};
            
            header.SubTitle("AVAILABLE LOGIN ACCESS");
            Console.WriteLine();
            Console.WriteLine("\n" + $"  {"Username:",-12}{username[0],-12}  {"Username:",-12}{username[2],-12}");
            Console.WriteLine($"  {"Password:",-12}{password[0],-12}  {"Password:",-12}{password[2],-12}");
            Console.WriteLine("\n" + $"  {"Username:",-12}{username[1],-12}");
            Console.WriteLine($"  {"Password:",-12}{password[1],-12}");
            Console.WriteLine();
            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            header.Line();
            Console.ResetColor();
            Console.WriteLine();
            
            header.SubTitle("IDLED LOGIN ACCESS");
            Console.WriteLine();
            Console.WriteLine("\n" + $"  {"Username:",-12}{idleu[0],-12}  {"Username:",-12}{idleu[2],-12}");
            Console.WriteLine($"  {"Password:",-12}{idlep[0],-12}  {"Password:",-12}{idlep[2],-12}");
            Console.WriteLine("\n" + $"  {"Username:",-12}{idleu[1],-12}");
            Console.WriteLine($"  {"Password:",-12}{idlep[1],-12}");
            Console.WriteLine();
            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            header.Line();
            Console.ResetColor();
            Console.WriteLine();
            
            header.SubTitle("OFFLINE LOGIN ACCESS");
            Console.WriteLine();
            Console.WriteLine("\n" + $"  {"Username:",-12}{offlineu[0],-12}  {"Username:",-12}{offlineu[2],-12}");
            Console.WriteLine($"  {"Password:",-12}{offlinep[0],-12}  {"Password:",-12}{offlinep[2],-12}");
            Console.WriteLine("\n" + $"  {"Username:",-12}{offlineu[1],-12}");
            Console.WriteLine($"  {"Password:",-12}{offlinep[1],-12}");
            Console.WriteLine();
            
            header.Line();
            
            Console.Write("\n" + "Press any key to return: ");
            Console.ReadKey();
        }
    }
}