using System;
using Libraries;
using Format;
using Objects;
using OrderingSystem;
using ReserveSystem;
using PaymentSystem;

namespace HistorySystem
{
    public class HistoryManagement
    {
        private Format.Message message = new Format.Message();
        private Format.System header = new Format.System();

        private OrderManagement orderManagement;
        private ReservationManagement reservationManagement;
        private PaymentManagement paymentManagement;

        public HistoryManagement(OrderManagement orderManagement, ReservationManagement reservationManagement, PaymentManagement paymentManagement)
        {
            this.orderManagement = orderManagement;
            this.reservationManagement = reservationManagement;
            this.paymentManagement = paymentManagement;
        }

        // History Management Menu
        public void DisplayHistoryMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();

                header.Line();
                header.Title("History Management");
                header.Line();

                Console.WriteLine();

                Console.WriteLine($"  {"1. Order History",-28} {"4. Return to Main Menu",-10}");
                Console.WriteLine($"  {"2. Reservation History",-28}");
                Console.WriteLine($"  {"3. Payment History",-28}" + "\n");

                header.Line();

                Console.Write("\nSelect an option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    message.DisplayInRed("Invalid option. Please enter a number.");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        DisplayOrderHistory();
                        break;

                    case 2:
                        DisplayReservationHistory();
                        break;

                    case 3:
                        DisplayPaymentHistory();
                        break;

                    case 4:
                        run = false;
                        break;

                    default:
                        message.DisplayInRed("Invalid option.");
                        Console.ReadKey();
                        break;
                }

            } while (run);
        }

        // Display Order History
        private void DisplayOrderHistory()
        {
            Console.Clear();
            header.Line(); header.Title("Order History"); header.Line();
            Console.WriteLine();

            if (orderManagement.OrderCount == 0)
            {
                message.DisplayInRed("\nNo order records available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < orderManagement.OrderCount; i++)
            {
                Order order = orderManagement.GetOrder(i);

                header.SubTitle($"  ( {order.ID} )");
                Console.WriteLine();
                Console.WriteLine($"  Customer Name     :   {order.CustomerName}");
                Console.WriteLine($"  Order Type        :   {order.OrderType}");
                Console.WriteLine($"  Priority          :   {(order.IsPriority ? "Yes" : "No")}");
                Console.WriteLine($"  Total             :   ${order.Total:F2}");
                Console.WriteLine($"  Paid              :   ${order.AmountPaid:F2}");
                Console.WriteLine($"  Balance           :   ${order.RemainingBalance:F2}");
                Console.WriteLine($"  Status            :   {order.PaymentStatus}");
                Console.WriteLine();
            }

            header.Line();

            Console.WriteLine("\n" + "Press any key to return: ");
            Console.ReadKey();
        }

        // Display Reservation History
        private void DisplayReservationHistory()
        {
            Console.Clear();
            header.Line(); header.Title("Reservation History"); header.Line();
            Console.WriteLine();

            if (reservationManagement.ReservationCount == 0)
            {
                message.DisplayInRed("\nNo reservation records available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < reservationManagement.ReservationCount; i++)
            {
                Reservation reservation = reservationManagement.GetReservation(i);

                header.SubTitle($"  ( {reservation.ID} )");
                Console.WriteLine();
                Console.WriteLine($"  Table ID          :   {reservation.TableID}");
                Console.WriteLine($"  Customer Name     :   {reservation.CustomerName}");
                Console.WriteLine($"  # of Guests       :   {reservation.Guests}");
                Console.WriteLine($"  Reservation Date  :   {reservation.ReservationDate:MMMM dd, yyyy h:mm tt}");
                Console.WriteLine($"  Total             :   ${reservation.TotalAmount:F2}");
                Console.WriteLine($"  Paid              :   ${reservation.AmountPaid:F2}");
                Console.WriteLine($"  Balance           :   ${reservation.RemainingBalance:F2}");
                Console.WriteLine($"  Status            :   {reservation.PaymentStatus}");
                Console.WriteLine();
            }

            header.Line();

            Console.WriteLine("\n" + "Press any key to return: ");
            Console.ReadKey();
        }

        // Display Payment History
        private void DisplayPaymentHistory()
        {
            Console.Clear();
            header.Line(); header.Title("Payment History"); header.Line();
            Console.WriteLine();

            if (paymentManagement.PaymentCount == 0)
            {
                message.DisplayInRed("\nNo payment records available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < paymentManagement.PaymentCount; i++)
            {
                Payment payment = paymentManagement.GetPayment(i);

                header.SubTitle($"  ( {payment.ID} )");
                Console.WriteLine();
                Console.WriteLine($"  Reference ID      :   {payment.ReferenceID}");
                Console.WriteLine($"  Payment Type      :   {payment.PaymentType}");
                Console.WriteLine($"  Payment Method    :   {payment.PaymentMethod}");
                Console.WriteLine($"  Amount            :   ${payment.Amount:F2}");
                Console.WriteLine($"  Date              :   {payment.PaymentDate:MMMM dd, yyyy h:mm tt}");
                Console.WriteLine();
            }

            header.Line();

            Console.WriteLine("\n" + "Press any key to return: ");
            Console.ReadKey();
        }
    }
}
