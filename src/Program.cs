using System;
using Libraries;
using Objects;
using Format;
using OrderingSystem;
using ReserveSystem;
using PaymentSystem;
using HistorySystem;
using AdminSystem;

class Program
{
    static void Main(string[] args)
    {
        Format.Message message = new Format.Message();
        Format.System format = new Format.System();

        // Initialize the main management systems.
        OrderManagement order = new OrderManagement();
        ReservationManagement reserve = new ReservationManagement();

        // Load saved data before initializing Payment Management.
        order.LoadMenu();
        order.LoadOrders();

        // Load payment records after orders and reservations are available.
        PaymentManagement pay = new PaymentManagement(order, reserve);

        // Initialize the remaining management systems.
        HistoryManagement history = new HistoryManagement(order, reserve, pay);
        AdminManagement admin = new AdminManagement(order, reserve, pay);

        bool running = true;

        do
        {
            Console.Clear();

            format.Line(); format.Title("RESTAURANT SYSTEM"); format.Line();
            Console.Write("\n");

            Console.WriteLine($"  {"1. Order Management",-28} {"4. History Management",-10}");
            Console.WriteLine($"  {"2. Reservation Management",-28} {"5. Admin Management",-10}");
            Console.WriteLine($"  {"3. Payment Management",-28} {"6. Exit Program",-10}" + "\n");

            format.Line();

            Console.Write("\n" + "Enter an option: ");

            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                message.DisplayInRed("Invalid option. Please enter a valid number. ");
                Console.ReadKey();
                continue;
            }

            switch (option)
            {
                case 1:
                    order.DisplayOrderSystem();
                    break;

                case 2:
                    reserve.DisplayReservationMenu();
                    break;

                case 3:
                    pay.DisplayPaymentMenu();
                    break;

                case 4:
                    history.DisplayHistoryMenu();
                    break;

                case 5:
                    admin.DisplayAdminMenu();
                    break;

                case 6:
                    message.DisplayInGreen("Thank you for using our program.");
                    running = false;
                    break;

                default:
                    message.DisplayInRed("Invalid option. Try again: ");
                    Console.ReadKey();
                    break;
            }

        } while (running);
    }
}
