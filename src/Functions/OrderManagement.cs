using System;
using System.IO;
using Libraries;
using Objects;
using Format;

namespace OrderingSystem
{
    public class OrderManagement
    {
        // Custom-built Classes For Handling System Messages and Headings
        private Format.Message message = new Format.Message();
        private Format.System format = new Format.System();

        // Custom MyList ADT
        private MyList<Menu> menuItems = new MyList<Menu>();
        private MyList<Order> allOrders = new MyList<Order>();

        // Custom MyQueue and MyPriorityQueue ADT
        private MyQueue<Order> regularOrder = new MyQueue<Order>(100);
        private MyPriorityQueue<Order> priorityOrder = new MyPriorityQueue<Order>();

        // Custom MyMap, MyStack, and MySet ADTs
        private MyMap<string, Order> orderLookup = new MyMap<string, Order>();
        private MyStack<Order> deletedOrders = new MyStack<Order>();
        private MySet<string> orderIDs = new MySet<string>();

        private int nextOrder = 1;

        // Gets the total number of orders stored in allOrders
        public int OrderCount
        {
            get { return allOrders.Count; }
        }

        // Retrieves an order from allOrders using its index
        public Order GetOrder(int index)
        {
            return allOrders.Get(index);
        }

        // Gets the total number of menu items
        public int MenuCount
        {
            get { return menuItems.Count; }
        }

        // Gets a menu item by its index for viewing or modification
        public Menu GetMenuItem(int index)
        {
            return menuItems.Get(index);
        }

        // Adds a new menu item to the collection and appends it to menu.txt
        public void AddMenuItem(Menu item)
        {
            menuItems.Add(item);
            File.AppendAllText("Data/menu.txt", $"{item.Category},{item.Name},{item.Price:F2}{Environment.NewLine}");
        }

        // Saves the current menu collection by rewriting menu.txt
        public void SaveMenu()
        {
            using (StreamWriter writer = new StreamWriter("Data/menu.txt"))
            {
                for (int i = 0; i < menuItems.Count; i++)
                {
                    Menu item = menuItems.Get(i);
                    writer.WriteLine($"{item.Category},{item.Name},{item.Price:F2}");
                }
            }
        }

        // Removes a menu item by index and updates menu.txt
        public void DeleteMenuItem(int index)
        {
            menuItems.RemoveAt(index);
            SaveMenu();
        }

        // Loads the menu using a text file
        public void LoadMenu()
        {
            menuItems.Clear();

            if (!File.Exists("Data/menu.txt"))
            {
                return;
            }

            string[] menuFile = File.ReadAllLines("Data/menu.txt");

            foreach (string item in menuFile)
            {
                if (string.IsNullOrWhiteSpace(item))
                {
                    continue;
                }

                string[] parts = item.Split(',');

                if (parts.Length != 3)
                {
                    continue;
                }

                string category = parts[0].Trim();
                string food = parts[1].Trim();

                if (!decimal.TryParse(parts[2].Trim(), out decimal price) || price < 0)
                {
                    continue;
                }

                Menu menu = new Menu(category, food, price);
                menuItems.Add(menu);
            }
        }

        // Displays the Order System Menu
        public void DisplayOrderSystem()
        {
            bool run = true;

            do
            {
                Console.Clear();

                format.Line(); format.Title("Order Management"); format.Line();
                Console.Write("\n");

                Console.WriteLine($"  {"1. Create Order",-28} {"4. Undo Last Deletion",-10}");
                Console.WriteLine($"  {"2. Edit Order",-28} {"5. Return to Main Menu",-10}");
                Console.WriteLine($"  {"3. Delete Order",-28}" + "\n");

                format.Line();

                Console.Write("\nEnter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option. Please enter a valid number. ");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1: CreateOrder(); break;
                    case 2: EditOrder(); break;
                    case 3: DeleteOrder(); break;
                    case 4: UndoDeleteOrder(); break;
                    case 5: run = false; break;
                    default: message.DisplayInRed("Invalid option."); Console.ReadKey(); break;
                }

            } while (run);
        }

        // Displays the menu items loaded into the menuItems collection
        public void DisplayMenu()
        {
            Console.WriteLine("\n" + "-------------------- Restaurant Menu --------------------" + "\n");
            Console.WriteLine($"  {"Food Item",-30} {"Price",18}");

            string[] categories = {"Main Dish", "Comfort Foods", "Street Foods", "Asian Cuisine", "Snacks & Fast Food", "Pastries", "Desserts", "Refreshments", "Coffee & Specialty Drinks", "Mocktails & Signature Drinks"};

            foreach (string category in categories)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"\n  > {category} <\n");
                Console.ResetColor();

                for (int i = 0; i < menuItems.Count; i++)
                {
                    Menu item = menuItems.Get(i);

                    if (item.Category == category)
                    {
                        Console.Write($"  {item.Name,-30}");
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine($"{"$ " + item.Price,20:F2}");
                        Console.ResetColor();
                    }
                }
            }

            format.Line();
        }

        // The actual creation process of an order
        public void CreateOrder()
        {
            Console.Clear();

            if (menuItems.Count == 0)
            {
                Console.WriteLine("No menu items available.");
                Console.ReadKey();
                return;
            }

            // Generates an ID that is not already in the active order set
            string orderID = $"ORDER{nextOrder:D5}";

            while (orderIDs.Contains(orderID))
            {
                nextOrder++;
                orderID = $"ORDER{nextOrder:D5}";
            }

            format.Line(); format.Title("Create Order"); format.Line();
            Console.Write("\n");

            format.SubTitle("Customer Information");
            Console.WriteLine("\n");

            Console.Write("Customer Name: ");
            string customerName = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(customerName))
            {
                message.DisplayInRed("Customer name cannot be empty.");
                Console.Write("Enter again: ");
                customerName = Console.ReadLine() ?? "";
            }

            bool isPriority = false;

            while (true)
            {
                Console.Write("Is this a Priority Order? (Y/N): ");
                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    isPriority = true;
                    break;
                }
                
                else if (answer == "N")
                {
                    isPriority = false;
                    break;
                }
                
                else
                {
                    message.DisplayInRed("Invalid input. Please enter Y or N.");
                }
            }

            string orderType = "";

            while (true)
            {
                Console.WriteLine("\nOrder Type:");
                Console.WriteLine("\n" + $"  {"[ 1 ] Dine In",-20} {"[ 2 ] Takeout",-10}");
                Console.Write("\nChoose a Type: ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    orderType = "Dine In";
                    break;
                }
                
                else if (choice == "2")
                {
                    orderType = "Takeout";
                    break;
                }
                
                else
                {
                    message.DisplayInRed("Invalid choice.");
                }
            }

            Order order = new Order(orderID, customerName, isPriority, nextOrder, orderType);

            bool addingItems = true;

            Console.WriteLine(); format.SubTitle("Order Information"); Console.WriteLine();
            DisplayMenu();

            while (addingItems)
            {
                Console.Write("\nEnter Food To Order: ");
                string foodName = Console.ReadLine() ?? "";

                Menu? selectedItem = null;

                for (int i = 0; i < menuItems.Count; i++)
                {
                    Menu item = menuItems.Get(i);

                    if (item.Name.Equals(foodName, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedItem = item;
                        break;
                    }
                }

                if (selectedItem == null)
                {
                    message.DisplayInRed("Food item not found.");
                    Console.ReadKey();
                    continue;
                }

                int quantity;

                while (true)
                {
                    Console.Write("Enter Quantity: ");

                    if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0)
                    {
                        break;
                    }

                    message.DisplayInRed("Invalid quantity. Enter a number greater than 0.");
                }

                order.AddItem(selectedItem, quantity);

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("\n" + $"{selectedItem.Name}, with a quantity of {quantity}, added successfully!");
                Console.ResetColor();

                while (true)
                {
                    Console.Write("\nDo you wanna add another item? (Y/N): ");
                    string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                    if (answer == "Y")
                    {
                        addingItems = true;
                        break;
                    }
                    else if (answer == "N")
                    {
                        addingItems = false;
                        break;
                    }
                    else
                    {
                        message.DisplayInRed("Invalid input. Enter Y or N.");
                    }
                }
            }

            if (order.Items.Count == 0)
            {
                message.DisplayInRed("Order cancelled. No items were added.");
                Console.ReadKey();
                return;
            }

            // Stores the order ID in MySet
            orderIDs.Add(order.ID.Trim().ToUpper());

            // Stores the order in the main list
            allOrders.Add(order);

            // Stores the order in MyMap for easy lookup
            orderLookup.Add(order.ID.Trim().ToUpper(), order);

            RebuildOrderQueues();

            SaveOrders();
            nextOrder++;

            message.DisplayInGreen("Order created successfully!");

            Console.WriteLine("\n");
            format.SubTitle("Order Receipt");
            Console.WriteLine("\n");

            DisplayOrder(order);

            Console.WriteLine("\nOrders saved at: " + Path.GetFullPath("orders.txt"));
            Console.ReadKey();
        }
        // The Order Receipt
        public void DisplayOrder(Order order)
        {
            format.Line(); format.Title("Order Receipt"); format.Line();
            Console.WriteLine();

            Console.WriteLine($"  {"Order ID",-20}{':',-5}{order.ID,-10}");
            Console.WriteLine($"  {"Customer Name",-20}{':',-5}{order.CustomerName,-10}");
            Console.WriteLine($"  {"Priority",-20}{':',-5}{(order.IsPriority ? "Yes" : "No"),-10}");
            Console.WriteLine($"  {"Order Type",-20}{':',-5}{order.OrderType,-10}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            format.Line();
            Console.ResetColor();

            Console.WriteLine($"  {"Food Item",-25} {"Qty",-9} {"Subtotal",-11}");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            format.Line();
            Console.ResetColor();

            Console.WriteLine();

            for (int i = 0; i < order.Items.Count; i++)
            {
                OrderItem item = order.Items.Get(i);
                Console.WriteLine($"  {item.Item.Name,-25} {item.Quantity,-9} {item.SubTotal,-11:C}");
            }

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            format.Line();
            Console.ResetColor();

            Console.Write("\n" + $"  {"Total:",-35}");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($" {order.Total,-6:C}" + "\n");
            Console.ResetColor();

            format.Line();

            Console.WriteLine("\n" + $"{' ',-7} THANK YOU FOR ORDERING! HAVE A NICE DAY! {' ',10}" + "\n");

            format.Line();

            Console.Write("\nPress any key to return: ");
            Console.ReadKey();
        }

        // Edit an Order
        public void EditOrder()
        {
            Console.Clear();
            format.Line(); format.Title("Edit Order"); format.Line();
            Console.Write("\nEnter Order ID: ");
            string id = Console.ReadLine()?.Trim() ?? "";

            Order? order = FindOrder(id);

            if (order == null)
            {
                Console.WriteLine("\nOrder not found.");
                Console.ReadKey();
                return;
            }

            bool editing = true;

            while (editing)
            {
                Console.WriteLine();
                format.SubTitle("Order Summary");
                Console.WriteLine();

                Console.WriteLine($"  {"Order ID",-20}{':',-5}{order.ID,-10}");
                Console.WriteLine($"  {"Customer Name",-20}{':',-5}{order.CustomerName,-10}");
                Console.WriteLine($"  {"Priority",-20}{':',-5}{(order.IsPriority ? "Yes" : "No"),-10}");
                Console.WriteLine($"  {"Order Type",-20}{':',-5}{order.OrderType,-10}");
                Console.WriteLine($"  {"Total",-20}{';',-5}{order.Total,-10:C}" + "\n");

                Console.WriteLine("EDIT OPTIONS:\n");
                Console.WriteLine($"{"  1. Edit Customer Name",-30} {"5. Edit Order Type",-20}");
                Console.WriteLine($"{"  2. Replace Food Item",-30} {"6. View Full Receipt",-20}");
                Console.WriteLine($"{"  3. Edit Quantity",-30} {"7. Return",-20}");
                Console.WriteLine($"{"  4. Edit Priority",-30}");

                Console.Write("\nChoose an option: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": EditCustomerName(order); break;
                    case "2": EditOrderItem(order); break;
                    case "3": EditOrderQuantity(order); break;
                    case "4": EditOrderPriority(order); break;
                    case "5": EditOrderType(order); break;
                    case "6": DisplayOrder(order); break;
                    case "7": editing = false; break;
                    default: Console.WriteLine("\nInvalid choice."); Console.ReadKey(); break;
                }

                if (choice == "1" || choice == "2" || choice == "3" || choice == "4" || choice == "5")
                {
                    RebuildOrderQueues();
                    SaveOrders();
                }

                Console.WriteLine();
            }
        }

        // Case 1: Edit a customer's name
        private void EditCustomerName(Order order)
        {
            Console.WriteLine("\n");
            format.SubTitle("Edit a Customer Name");

            Console.Write("\nEnter the new customer name: ");
            string name = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(name))
            {
                message.DisplayInRed("Name cannot be empty. ");
                Console.Write("Enter again: ");
                name = Console.ReadLine() ?? "";
            }

            order.CustomerName = name;

            message.DisplayInGreen("Customer name updated successfully!");
            Console.ReadKey();
        }

        // Case 2: Edit an order item
        private void EditOrderItem(Order order)
        {
            format.SubTitle("Edit, or Replace, an Order Item");
            Console.WriteLine("\n");

            for (int i = 0; i < order.Items.Count; i++)
            {
                OrderItem item = order.Items.Get(i);
                Console.WriteLine($"  {i + 1}. {item.Item.Name,-20}  {'x',-5}{item.Quantity,-5} {'-',-5}{item.SubTotal:C,-5}");
            }

            Console.Write("\nSelect item number to replace: ");

            if (!int.TryParse(Console.ReadLine(), out int itemIndex) || itemIndex < 1 || itemIndex > order.Items.Count)
            {
                message.DisplayInRed("\nInvalid item selection.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            DisplayMenu();

            Console.Write("\nEnter replacement food name: ");
            string foodName = Console.ReadLine() ?? "";

            Menu? selectedMenu = null;

            for (int i = 0; i < menuItems.Count; i++)
            {
                Menu item = menuItems.Get(i);

                if (item.Name.Equals(foodName, StringComparison.OrdinalIgnoreCase))
                {
                    selectedMenu = item;
                    break;
                }
            }

            if (selectedMenu == null)
            {
                message.DisplayInRed("\nFood item not found.");
                Console.ReadKey();
                return;
            }

            OrderItem oldItem = order.Items.Get(itemIndex - 1);
            int quantity = oldItem.Quantity;

            order.Items.RemoveAt(itemIndex - 1);
            order.AddItem(selectedMenu, quantity);

            message.DisplayInGreen("\n" + $"Item replaced with {selectedMenu.Name} successfully!");
            Console.ReadKey();
        }

        // Case 3: Edit the quantity of an order item
        private void EditOrderQuantity(Order order)
        {
            Console.Clear();

            format.SubTitle("Edit Quantity" + "\n");

            for (int i = 0; i < order.Items.Count; i++)
            {
                OrderItem item = order.Items.Get(i);
                Console.WriteLine($"{i + 1}. {item.Item.Name} x{item.Quantity}");
            }

            Console.Write("\nSelect item number: ");

            if (!int.TryParse(Console.ReadLine(), out int itemIndex) ||
                itemIndex < 1 ||
                itemIndex > order.Items.Count)
            {
                Console.WriteLine("\nInvalid item selection.");
                Console.ReadKey();
                return;
            }

            OrderItem selectedItem = order.Items.Get(itemIndex - 1);
            int newQuantity;

            while (true)
            {
                Console.Write("Enter new quantity: ");

                if (int.TryParse(Console.ReadLine(), out newQuantity) && newQuantity > 0)
                {
                    break;
                }

                Console.WriteLine("Quantity must be greater than 0.");
            }

            selectedItem.Quantity = newQuantity;
            Console.WriteLine("\nQuantity updated successfully!");
            Console.ReadKey();
        }

        // Case 4: Edit the priority status of an order
        private void EditOrderPriority(Order order)
        {
            Console.WriteLine("\n" + $"{"Current Priority",-20}{':',-5}{(order.IsPriority ? "Yes" : "No"),-10}");

            while (true)
            {
                Console.Write("\nChange priority? (Y/N): ");
                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    order.IsPriority = !order.IsPriority;
                    message.DisplayInGreen("\n" + $"Priority is changed to {(order.IsPriority ? "Yes" : "No")}.");
                    Console.ReadKey();
                    return;
                }
                else if (answer == "N")
                {
                    message.DisplayInRed("\nPriority remains the same.");
                    Console.ReadKey();
                    return;
                }

                message.DisplayInRed("Invalid input. Enter Y or N.");
            }
        }

        // Case 5: Edit the order type, whether Dine In or Takeout
        private void EditOrderType(Order order)
        {
            Console.WriteLine("\nCurrent Order Type: " + order.OrderType);

            while (true)
            {
                Console.WriteLine($"\n  {"[ 1 ] Dine In",-20} {"[ 2 ] Takeout",-10}");

                Console.Write("\nChoose a new order type: ");
                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    order.OrderType = "Dine In";
                    break;
                }
                else if (choice == "2")
                {
                    order.OrderType = "Takeout";
                    break;
                }

                message.DisplayInRed("Invalid choice.");
            }

            message.DisplayInGreen("\nOrder type updated successfully!");
            Console.ReadKey();
        }

        // Delete an Order
        public void DeleteOrder()
        {
            Console.Clear();

            format.Line(); format.Title("Delete Order"); format.Line();

            Console.Write("\nEnter Order ID to Delete: ");
            string id = Console.ReadLine()?.Trim() ?? "";

            Order? selectedOrder = FindOrder(id);

            if (selectedOrder == null)
            {
                message.DisplayInRed("\nOrder not found!");
                Console.ReadKey();
                return;
            }

            int orderIndex = -1;

            for (int i = 0; i < allOrders.Count; i++)
            {
                if (allOrders.Get(i).ID == selectedOrder.ID)
                {
                    orderIndex = i;
                    break;
                }
            }

            if (orderIndex == -1)
            {
                message.DisplayInRed("\nOrder not found!");
                Console.ReadKey();
                return;
            }

            DisplayOrder(selectedOrder);

            format.SubTitle("\nConfirm Deletion\n");

            Console.WriteLine($"  {"Order ID",-20}{':',-5}{selectedOrder.ID,-10}");
            Console.WriteLine($"  {"Customer",-20}{':',-5}{selectedOrder.CustomerName,-10}");
            Console.WriteLine($"  {"Total",-20}{':',-5}{selectedOrder.Total,-10:C}");

            while (true)
            {
                Console.Write("\nAre you sure you want to delete this order? (Y/N): ");
                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    deletedOrders.Push(selectedOrder);

                    allOrders.RemoveAt(orderIndex);
                    orderLookup.Remove(selectedOrder.ID.Trim().ToUpper());
                    orderIDs.Remove(selectedOrder.ID.Trim().ToUpper());

                    RebuildOrderQueues();
                    SaveOrders();

                    message.DisplayInGreen("\nOrder deleted successfully!");
                    Console.ReadKey();
                    return;
                }
                else if (answer == "N")
                {
                    message.DisplayInRed("\nDeletion cancelled!");
                    Console.ReadKey();
                    return;
                }

                message.DisplayInRed("Invalid input! Enter Y or N.");
            }
        }
        
        // Finds an order using its ID
        public Order? FindOrder(string id)
        {
            id = id.Trim().ToUpper();

            if (orderIDs.Contains(id) && orderLookup.ContainsKey(id))
            {
                return orderLookup.Get(id);
            }

            return null;
        }

        // Rebuilds the regular and priority queues
        private void RebuildOrderQueues()
        {
            int regularCount = 0;

            // Counts all regular orders
            for (int i = 0; i < allOrders.Count; i++)
            {
                if (!allOrders.Get(i).IsPriority)
                {
                    regularCount++;
                }
            }

            // Recreates both queues
            int capacity = regularCount > 100 ? regularCount : 100;

            regularOrder = new MyQueue<Order>(capacity);
            priorityOrder = new MyPriorityQueue<Order>();

            // Places orders into their respective queues
            for (int i = 0; i < allOrders.Count; i++)
            {
                Order order = allOrders.Get(i);

                if (order.IsPriority)
                {
                    priorityOrder.Enqueue(order);
                }
                
                else
                {
                    regularOrder.Enqueue(order);
                }
            }
        }

        // Saves all active orders to orders.txt
        public void SaveOrders()
        {
            using (StreamWriter writer = new StreamWriter("orders.txt"))
            {
                for (int i = 0; i < allOrders.Count; i++)
                {
                    Order order = allOrders.Get(i);
                    writer.Write(order.ID + "," + order.CustomerName + "," + order.IsPriority + "," + order.Number + "," + order.OrderType + "," + order.AmountPaid + ",");

                    for (int j = 0; j < order.Items.Count; j++)
                    {
                        OrderItem item = order.Items.Get(j);
                        writer.Write(item.Item.Category + "~" + item.Item.Name + "~" + item.Item.Price + "~" + item.Quantity);

                        if (j < order.Items.Count - 1)
                        {
                            writer.Write(";");
                        }
                    }

                    writer.WriteLine();
                }
            }
        }

        // Loads saved orders from orders.txt
        public void LoadOrders()
        {
            allOrders.Clear();

            orderLookup = new MyMap<string, Order>();
            orderIDs = new MySet<string>();

            regularOrder = new MyQueue<Order>(100);
            priorityOrder = new MyPriorityQueue<Order>();

            nextOrder = 1;

            if (!File.Exists("orders.txt"))
            {
                return;
            }

            string[] savedOrders = File.ReadAllLines("orders.txt");

            foreach (string line in savedOrders)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length != 7)
                {
                    continue;
                }

                // Normalize IDs to prevent differently cased duplicates
                string id = parts[0].Trim().ToUpper();
                string customerName = parts[1].Trim();

                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(customerName))
                {
                    continue;
                }

                if (!bool.TryParse(parts[2], out bool isPriority))
                {
                    continue;
                }

                string orderType = parts[4].Trim();

                if (!int.TryParse(parts[3], out int number) || number <= 0)
                {
                    continue;
                }

                if (!decimal.TryParse(parts[5], out decimal amountPaid) || amountPaid < 0)
                {
                    continue;
                }

                // Skip IDs already loaded into MySet
                if (orderIDs.Contains(id))
                {
                    continue;
                }

                Order order = new Order(id, customerName, isPriority, number, orderType);
                string[] savedItems = parts[6].Split(';');

                foreach (string savedItem in savedItems)
                {
                    string[] itemParts = savedItem.Split('~');

                    if (itemParts.Length != 4)
                    {
                        continue;
                    }

                    string category = itemParts[0].Trim();
                    string name = itemParts[1].Trim();

                    if (!decimal.TryParse(itemParts[2], out decimal price))
                    {
                        continue;
                    }

                    if (!int.TryParse(itemParts[3], out int quantity))
                    {
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(name) || price < 0 || quantity <= 0)
                    {
                        continue;
                    }

                    Menu menu = new Menu(category, name, price);
                    order.AddItem(menu, quantity);
                }

                if (order.Items.Count == 0)
                {
                    continue;
                }

                // Register the ID only after validating the order
                orderIDs.Add(order.ID.Trim().ToUpper());

                allOrders.Add(order);
                orderLookup.Add(order.ID.Trim().ToUpper(), order);

                order.AmountPaid = amountPaid;

                if (order.Number >= nextOrder)
                {
                    nextOrder = order.Number + 1;
                }
            }

            // Restores both queues after loading all orders
            RebuildOrderQueues();
        }

        // Clears all active orders
        public void ResetOrders()
        {
            allOrders.Clear();

            orderLookup = new MyMap<string, Order>();
            orderIDs = new MySet<string>();

            regularOrder = new MyQueue<Order>(100);
            priorityOrder = new MyPriorityQueue<Order>();
            deletedOrders = new MyStack<Order>();

            nextOrder = 1;

            SaveOrders();
        }

        // Undo the most recently deleted order
        public void UndoDeleteOrder()
        {
            Console.Clear();

            format.Line(); format.Title("Undo Last Deletion"); format.Line();

            if (deletedOrders.IsEmpty)
            {
                message.DisplayInRed("\nNo deleted orders available to restore.");
                Console.ReadKey();
                return;
            }

            Order order = deletedOrders.Peek();
            string orderID = order.ID.Trim().ToUpper();

            // Prevent restoring an ID that is already active
            if (orderIDs.Contains(orderID))
            {
                message.DisplayInRed("\nThis order ID already exists in active records.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n{"Order ID",-20}{':',-5}{order.ID,-10}");
            Console.WriteLine($"{"Customer Name",-20}{':',-5}{order.CustomerName,-10}");
            Console.WriteLine($"{"Total",-20}{':',-5}{order.Total,-10:C}");

            while (true)
            {
                Console.Write("\nRestore this deleted order? (Y/N): ");
                string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (answer == "Y")
                {
                    // Retrieve the deleted order
                    Order restoredOrder = deletedOrders.Pop();

                    // Restore its ID to MySet
                    orderIDs.Add(restoredOrder.ID.Trim().ToUpper());

                    // Restore the order to the main collection
                    allOrders.Add(restoredOrder);
                    orderLookup.Add(restoredOrder.ID.Trim().ToUpper(), restoredOrder);

                    // Update the next order counter if necessary
                    if (restoredOrder.Number >= nextOrder)
                    {
                        nextOrder = restoredOrder.Number + 1;
                    }

                    // Rebuild queues and save the restored order
                    RebuildOrderQueues();
                    SaveOrders();

                    message.DisplayInGreen("\nOrder restored successfully!");
                    Console.ReadKey();
                    return;
                }
                else if (answer == "N")
                {
                    message.DisplayInRed("\nRestoration cancelled.");
                    Console.ReadKey();
                    return;
                }

                message.DisplayInRed("Invalid input. Enter Y or N.");
            }
        }
    }
}
