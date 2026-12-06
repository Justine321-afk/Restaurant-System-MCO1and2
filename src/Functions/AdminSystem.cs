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

        // Admin Management Menu
        public void DisplayAdminMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();

                header.Line(); header.Title("ADMIN MANAGEMENT"); header.Line();

                Console.WriteLine();

                Console.WriteLine($"  {"1. Modify the Menu",-28} {"3. Return to Main Menu",-10}");
                Console.WriteLine($"  {"2. Reset the Program",-28}" + "\n");

                header.Line();

                Console.Write("\nEnter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option! Please enter a valid number!");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1:
                        ModifyMenu();
                        break;

                    case 2:
                        ResetProgram();
                        break;

                    case 3:
                        run = false;
                        break;

                    default:
                        message.DisplayInRed("Invalid option. Please select from 1 to 3.");
                        Console.ReadKey();
                        break;
                }

            } while (run);
        }

        // Menu Modification Menu
        private void ModifyMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();

                header.Line(); header.Title("MODIFY MENU"); header.Line();

                Console.WriteLine();

                Console.WriteLine($"  {"1. Add Menu Item",-28} {"4. View Menu",-10}");
                Console.WriteLine($"  {"2. Edit Menu Item",-28} {"5. Return",-10}");
                Console.WriteLine($"  {"3. Delete Menu Item",-28}");

                header.Line();

                Console.Write("\nEnter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option. Please enter a valid number.");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1:
                        AddMenuItem();
                        break;

                    case 2:
                        EditMenuItem();
                        break;

                    case 3:
                        DeleteMenuItem();
                        break;

                    case 4:
                        ViewMenu();
                        break;

                    case 5:
                        run = false;
                        break;

                    default:
                        message.DisplayInRed("Invalid option. Please select from 1 to 5.");
                        Console.ReadKey();
                        break;
                }

            } while (run);
        }

        // Add a New Menu Item
        private void AddMenuItem()
        {
            Console.Clear();

            header.Line(); header.Title("ADD MENU ITEM"); header.Line();
            string[] categories = {"Main Dish", "Comfort Foods", "Street Foods", "Asian Cuisine", "Snacks & Fast Food", "Pastries", "Desserts", "Refreshments", "Coffee & Specialty Drinks", "Mocktails & Signature Drinks"};
            Console.WriteLine("\nCategories:\n");

            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {categories[i]}");
            }

            int categoryChoice;

            while (true)
            {
                Console.Write("\nSelect Category: ");

                if (int.TryParse(Console.ReadLine(), out categoryChoice) && categoryChoice >= 1 && categoryChoice <= categories.Length)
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

                if (name.Contains(',') || name.Contains('~') || name.Contains(';'))
                {
                    message.DisplayInRed("Name cannot contain commas, tildes, or semicolons.");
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

                if (decimal.TryParse(Console.ReadLine(), out price) && price > 0)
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
            Console.WriteLine($"Price    : {newItem.Price:C}");

            Console.Write("\nPress any key to continue: ");
            Console.ReadKey();
        }

        // Edit an Existing Menu Item
        private void EditMenuItem()
        {
            Console.Clear();

            header.Line(); header.Title("EDIT MENU ITEM"); header.Line();

            if (orderManagement.MenuCount == 0)
            {
                message.DisplayInRed("\nNo menu items available.");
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
                Console.Write("\nSelect item to edit: ");

                if (int.TryParse(Console.ReadLine(), out selection) && selection >= 1 && selection <= orderManagement.MenuCount)
                {
                    break;
                }

                message.DisplayInRed("Invalid selection.");
            }

            Menu selectedItem = orderManagement.GetMenuItem(selection - 1);

            Console.Clear();

            header.SubTitle("EDIT MENU ITEM");

            Console.WriteLine();

            Console.WriteLine($"Current Name     : {selectedItem.Name}");
            Console.WriteLine($"Current Category : {selectedItem.Category}");
            Console.WriteLine($"Current Price    : {selectedItem.Price:C}");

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
                if (newName.Contains(',') || newName.Contains('~') || newName.Contains(';'))
                {
                    message.DisplayInRed("Names cannot contain commas, tildes, or semicolons.");
                    Console.ReadKey();
                    return;
                }

                for (int i = 0; i < orderManagement.MenuCount; i++)
                {
                    if (i == selection - 1)
                    {
                        continue;
                    }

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
            string[] categories = {"Main Dish", "Comfort Foods", "Street Foods", "Asian Cuisine", "Snacks & Fast Food", "Pastries", "Desserts", "Refreshments", "Coffee & Specialty Drinks", "Mocktails & Signature Drinks"};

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
                    message.DisplayInRed("Invalid category selection.");
                    Console.ReadKey();
                    return;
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
                    message.DisplayInRed("Invalid price.");
                    Console.ReadKey();
                    return;
                }
            }

            // Apply changes only after all validations succeed
            selectedItem.Name = updatedName;
            selectedItem.Category = updatedCategory;
            selectedItem.Price = updatedPrice;

            orderManagement.SaveMenu();

            message.DisplayInGreen("\nMenu item updated successfully!\n");

            Console.WriteLine($"Name     : {selectedItem.Name}");
            Console.WriteLine($"Category : {selectedItem.Category}");
            Console.WriteLine($"Price    : {selectedItem.Price:C}");

            Console.Write("\nPress any key to continue: ");
            Console.ReadKey();
        }

        // Delete an Existing Menu Item
        private void DeleteMenuItem()
        {
            Console.Clear();

            header.Line(); header.Title("DELETE MENU ITEM"); header.Line();

            if (orderManagement.MenuCount == 0)
            {
                message.DisplayInRed("\nNo menu items available.");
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

                if (int.TryParse(Console.ReadLine(), out selection) && selection >= 1 && selection <= orderManagement.MenuCount)
                {
                    break;
                }

                message.DisplayInRed("Invalid selection.");
            }

            Menu selectedItem = orderManagement.GetMenuItem(selection - 1);

            Console.Clear();

            header.SubTitle("DELETE MENU ITEM");

            Console.WriteLine();

            Console.WriteLine($"Name     : {selectedItem.Name}");
            Console.WriteLine($"Category : {selectedItem.Category}");
            Console.WriteLine($"Price    : {selectedItem.Price:C}");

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

        // View the Current Menu
        private void ViewMenu()
        {
            Console.Clear();
            orderManagement.DisplayMenu();
            Console.WriteLine("\nPress any key to return: ");
            Console.ReadKey();
        }

        // Reset Program Records
        private void ResetProgram()
        {
            Console.Clear();

            header.Line(); header.Title("RESET PROGRAM"); header.Line();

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

            // Execute reset only after confirmation
            orderManagement.ResetOrders();
            reservationManagement.ResetReservations();
            paymentManagement.ResetPayments();

            message.DisplayInGreen("\nProgram data has been reset successfully!");

            Console.ReadKey();
        }
    }
}
