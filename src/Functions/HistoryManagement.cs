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

        public void DisplayHistoryMenu()
        {
            int choice;

            do
            {
                Console.Clear();

                header.Line(); header.Title("History Management"); header.Line();
                Console.WriteLine();
                Console.WriteLine($"  {"1. Order History",-28} {"4. Return to Main Menu",-10}");
                Console.WriteLine($"  {"2. Reservation History",-28}");
                Console.WriteLine($"  {"3. Payment History",-28}" + "\n");
                header.Line();

                Console.Write("\n" + "Select an option: ", 1, 4);
                choice = Convert.ToInt32(Console.ReadLine() ?? "");

                switch (choice)
                {
                    case 1: DisplayOrderHistory(); break;
                    case 2: DisplayReservationHistory(); break;
                    case 3: DisplayPaymentHistory(); break;
                    case 4: break;
                }

            } while (choice != 4);
        }

        private void DisplayOrderHistory()
        {
            Console.Clear();

            header.Line(); header.Title("Order History"); header.Line();
            Console.WriteLine();

            if (orderManagement.OrderCount == 0)
            {
                message.DisplayInRed("\n" + "No order records available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < orderManagement.OrderCount; i++)
            {
                Order order = orderManagement.GetOrder(i);
                
                header.SubTitle($"  ( {order.ID} )");
                Console.WriteLine();
                Console.WriteLine($"  Customer Name     :   {order.CustomerName,-10}");
                Console.WriteLine($"  Order Type        :   {order.OrderType,-8}");
                Console.WriteLine($"  Total             :   {order.Total,-8:C}");
                Console.WriteLine($"  Paid              :   {order.AmountPaid,-8:C}");
                Console.WriteLine($"  Balance           :   {order.RemainingBalance,-8:C}");
                Console.WriteLine($"  Status            :   {order.PaymentStatus,-10}");
                Console.WriteLine();
            }

            header.Line();
            Console.WriteLine("\n" + "Press any key to return: ");
            Console.ReadKey();
        }

        private void DisplayReservationHistory()
        {
            Console.Clear();

            header.Line(); header.Title("Reservation History"); header.Line();

            if (reservationManagement.ReservationCount == 0)
            {
                Console.WriteLine("\n" + "No reservation records available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < reservationManagement.ReservationCount; i++)
            {
                Reservation reservation = reservationManagement.GetReservation(i);
                
                header.SubTitle($"  ( {reservation.ID} )");
                Console.WriteLine();
                Console.WriteLine($"  Customer Name     :   {reservation.CustomerName,-10}");
                Console.WriteLine($"  # of Guests       :   {reservation.Guests,-8}");
                Console.WriteLine($"  Reservation Date  :   {reservation.ReservationDate,-8}");
                Console.WriteLine($"  Total             :   {reservation.TotalAmount,-8}");
                Console.WriteLine($"  Paid              :   {reservation.AmountPaid,-8:C}");
                Console.WriteLine($"  Balance           :   {reservation.RemainingBalance,-8:C}");
                Console.WriteLine($"  Status            :   {reservation.PaymentStatus,-10}");
                Console.WriteLine();
            }

            header.Line();
            Console.WriteLine("\n" + "Press any key to return: ");
            Console.ReadKey();
        }

        private void DisplayPaymentHistory()
        {
            Console.Clear();

            header.Line(); header.Title("Payment History"); header.Line();

            if (paymentManagement.PaymentCount == 0)
            {
                Console.WriteLine("\n" + "No payment records available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < paymentManagement.PaymentCount; i++)
            {
                Payment payment = paymentManagement.GetPayment(i);
                
                header.SubTitle($"  ( {payment.ID} )");
                Console.WriteLine();
                Console.WriteLine($"  Reference ID      :   {payment.ReferenceID,-10}");
                Console.WriteLine($"  Payment Type      :   {payment.PaymentType,-8}");
                Console.WriteLine($"  Payment Method    :   {payment.PaymentMethod,-8}");
                Console.WriteLine($"  Amount            :   {payment.Amount,-8}");
                Console.WriteLine($"  Date              :   {payment.PaymentDate,-8}");
                Console.WriteLine();
            }

            header.Line();
            Console.WriteLine("\n" + "Press any key to return: ");
            Console.ReadKey();
        }
    }
}