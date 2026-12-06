using System;
using System.IO;
using Libraries;
using Format;
using Objects;
using OrderingSystem;
using ReserveSystem;

namespace PaymentSystem
{
    public class PaymentManagement
    {
        // Message Validation Format
        private Format.Message message = new Format.Message();
        private Format.System header = new Format.System();

        // Order and Reservation Management Declaration
        private OrderManagement orderManagement;
        private ReservationManagement reservationManagement;

        // Custom ADT for MyList<Payment>
        private MyList<Payment> payments = new MyList<Payment>();

        // Next Payment Counter
        private int nextPayment = 1;

        // Method For Payment Management which handles the Order and Reservation Management
        public PaymentManagement(OrderManagement orderManagement, ReservationManagement reservationManagement)
        {
            this.orderManagement = orderManagement;
            this.reservationManagement = reservationManagement;
            LoadPayments();
        }

        public int PaymentCount
        {
            get { return payments.Count; }
        }

        public Payment GetPayment(int index)
        {
            return payments.Get(index);
        }

        // An Array List for Payment Methods
        private string[] paymentMethods = {"GCash", "Maya", "Paypal", "Wise", "Credit", "Debit", "BDO", "Cash", "GoTyme", "Revolut"};

        // Load payment records from payments.txt
        public void LoadPayments()
        {
            string filePath = "Data/payments.txt";

            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] data = lines[i].Split('|');

                if (data.Length != 6) continue;

                string id = data[0];
                string referenceID = data[1];
                string paymentType = data[2];
                string paymentMethod = data[3];

                if (!decimal.TryParse(data[4], out decimal amount)) continue;
                if (!DateTime.TryParse(data[5], out DateTime paymentDate)) continue;

                Payment payment = new Payment(id, referenceID, paymentType, paymentMethod, amount);
                payment.PaymentDate = paymentDate;

                payments.Add(payment);

                // Continue payment numbering.
                if (id.StartsWith("PAY") && int.TryParse(id.Substring(3), out int number))
                {
                    if (number >= nextPayment) nextPayment = number + 1;
                }
            }

            // Restore payment totals.
            RestorePaymentTotals();
        }

        // Save payment records to payments.txt
        public void SavePayments()
        {
            string filePath = "Data/payments.txt";

            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                for (int i = 0; i < payments.Count; i++)
                {
                    Payment payment = payments.Get(i);
                    writer.WriteLine($"{payment.ID} | {payment.ReferenceID} | {payment.PaymentType} | {payment.PaymentMethod} | {payment.Amount} | {payment.PaymentDate:O}");
                }
            }
        }

        // Restore payment totals from saved payment records.
        private void RestorePaymentTotals()
        {
            // Reset order payment totals.
            for (int i = 0; i < orderManagement.OrderCount; i++)
            {
                Order order = orderManagement.GetOrder(i);
                order.AmountPaid = 0;
            }

            // Reset reservation payment totals.
            for (int i = 0; i < reservationManagement.ReservationCount; i++)
            {
                Reservation reservation = reservationManagement.GetReservation(i);
                reservation.AmountPaid = 0;
            }

            // Reapply saved payments.
            for (int i = 0; i < payments.Count; i++)
            {
                Payment payment = payments.Get(i);

                if (payment.PaymentType == "Order")
                {
                    Order? order = orderManagement.FindOrder(payment.ReferenceID);

                    if (order != null) order.AmountPaid += payment.Amount;
                }
                
                else if (payment.PaymentType == "Reservation")
                {
                    for (int j = 0; j < reservationManagement.ReservationCount; j++)
                    {
                        Reservation reservation = reservationManagement.GetReservation(j);

                        if (reservation.ID == payment.ReferenceID)
                        {
                            reservation.AmountPaid += payment.Amount;
                            break;
                        }
                    }
                }
            }
        }

        // The Payment Menu
        public void DisplayPaymentMenu()
        {
            bool run = true;

            do
            {
                Console.Clear();
                header.Line(); header.Title("PAYMENT SYSTEM"); header.Line();

                Console.WriteLine();
                Console.WriteLine($"  {"1. Pay for an Order",-28} {"4. Return to Main Menu",-10}");
                Console.WriteLine($"  {"2. Pay for a Reservation",-28}");
                Console.WriteLine($"  {"3. View Payment Records",-28}");
                Console.WriteLine();

                header.Line();

                Console.Write("\n" + "Enter an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    message.DisplayInRed("Invalid option. Please enter a valid number.");
                    Console.ReadKey();
                    continue;
                }

                switch (option)
                {
                    case 1: PayOrder(); break;
                    case 2: PayReservation(); break;
                    case 3: DisplayPaymentRecords(); break;
                    case 4: run = false; break;
                    default: message.DisplayInRed("Invalid option."); Console.ReadKey(); break;
                }
                
            } while (run);
        }

        // Payment Method Validation
        private string SelectPaymentMethod()
        {
            while (true)
            {
                Console.WriteLine();
                for (int i = 0; i < paymentMethods.Length; i++)
                {
                    Console.WriteLine($"  {i + 1}. {paymentMethods[i]}");
                }

                Console.Write("\nSelect Method of Payment: ");

                if (int.TryParse(Console.ReadLine(), out int option) && option >= 1 && option <= paymentMethods.Length)
                {
                    return paymentMethods[option - 1];
                }

                message.DisplayInRed("Invalid payment method.");
                Console.ReadKey();
            }
        }

        // Pay Order Validation
        private void PayOrder()
        {
            Console.Clear();
            header.Line(); header.Title("Order Payment"); header.Line();
            
            Console.Write("\n" + "Enter Order ID: ");
            string id = Console.ReadLine()?.Trim() ?? "";
            
            Order? order = orderManagement.FindOrder(id);

            if (order == null)
            {
                message.DisplayInRed("\nOrder not found.");
                Console.ReadKey();
                return;
            }

            if (order.PaymentStatus == "Paid")
            {
                message.DisplayInGreen("\nThis order has already been paid in full.");
                Console.ReadKey();
                return;
            }

            bool paying = true;

            while (paying)
            {
                Console.Clear();
                header.Line(); header.Title("Order Payment"); header.Line();

                Console.WriteLine($"{"Order ID ",-20}{':',-10}{order.ID,-10}");
                Console.WriteLine($"{"Customer Name",-20}{':',-10}{order.CustomerName,-10}");
                Console.WriteLine($"{"Total Amount",-20}{':',-10}{'$',-2}{order.Total:F2,-8}");
                Console.WriteLine($"{"Amount Paid",-20}{':',-10}{'$',-2}{order.AmountPaid:F2,-8}");
                Console.WriteLine($"{"Balance",-20}{':',-10}{'$',-2}{order.RemainingBalance:F2,-8}");
                Console.WriteLine($"{"Payment Status",-20}{':',-10}{order.PaymentStatus,-10}");

                string paymentMethod = SelectPaymentMethod();
                decimal amount;

                while (true)
                {
                    Console.WriteLine($"\nRemaining Balance: ${order.RemainingBalance:F2}");
                    Console.Write("Amount to Pay: $");
                    
                    if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0 && amount <= order.RemainingBalance)
                    {
                        break;
                    }
                    
                    message.DisplayInRed("Invalid amount. Payment must be greater than 0 and not exceed the remaining balance.");
                }

                // Update Order's Payment
                order.AmountPaid += amount;

                // Create Payment Record = ID
                string paymentID = $"PAY{nextPayment:D5}";
                Payment payment = new Payment(paymentID, order.ID, "Order", paymentMethod, amount);

                payments.Add(payment);
                nextPayment++;

                // Save payment permanently.
                SavePayments();

                Console.Clear();
                header.Line(); header.Title("Payment Result"); header.Line();

                Console.WriteLine($"\nPayment ID     : {payment.ID}");
                Console.WriteLine($"Order ID       : {order.ID}");
                Console.WriteLine($"Method         : {payment.PaymentMethod}");
                Console.WriteLine($"Amount Paid    : ${payment.Amount:F2}");
                Console.WriteLine($"Total Paid     : ${order.AmountPaid:F2}");
                Console.WriteLine($"Balance        : ${order.RemainingBalance:F2}");
                Console.WriteLine($"Status         : {order.PaymentStatus}");

                if (order.PaymentStatus == "Paid")
                {
                    message.DisplayInGreen($"\n( {order.ID} ) Order Paid in Full. Proceed to Tracking System.");
                    paying = false;
                }
                
                else
                {
                    Console.WriteLine($"\n( {order.ID} ) Order Partially Paid.");

                    while (true)
                    {
                        Console.Write("\nWant to pay more? (Y/N): ");
                        string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                        if (answer == "Y")
                        {
                            paying = true;
                            break;
                        }
                        
                        else if (answer == "N")
                        {
                            paying = false;
                            break;
                        }

                        message.DisplayInRed("Invalid input. Enter Y or N.");
                    }
                }
            }

            Console.WriteLine("\nPress any key to continue: ");
            Console.ReadKey();
        }

        // Pay Reservation Validation
        private void PayReservation()
        {
            Console.Clear();
            header.Line(); header.Title("Reservation Payment"); header.Line();

            Console.Write("\nEnter Table ID: ");
            string tableID = Console.ReadLine()?.Trim() ?? "";

            Reservation? reservation = reservationManagement.FindReservationByTableID(tableID);

            if (reservation == null)
            {
                message.DisplayInRed("\nReservation not found for this table.");
                Console.ReadKey();
                return;
            }

            if (reservation.PaymentStatus == "Paid")
            {
                message.DisplayInGreen("\nThis reservation has already been paid in full.");
                Console.ReadKey();
                return;
            }

            bool paying = true;

            while (paying)
            {
                Console.Clear();
                header.Line(); header.Title("RESERVATION PAYMENT"); header.Line();

                Console.WriteLine($"\nTable ID        : {tableID}");
                Console.WriteLine($"Reservation ID  : {reservation.ID}");
                Console.WriteLine($"Customer Name   : {reservation.CustomerName}");
                Console.WriteLine($"Guests          : {reservation.Guests}");
                Console.WriteLine($"Reservation Date: {reservation.ReservationDate:MM/dd/yyyy h:mm tt}");
                Console.WriteLine($"Total Amount    : ${reservation.TotalAmount:F2}");
                Console.WriteLine($"Amount Paid     : ${reservation.AmountPaid:F2}");
                Console.WriteLine($"Balance         : ${reservation.RemainingBalance:F2}");
                Console.WriteLine($"Payment Status  : {reservation.PaymentStatus}");

                string paymentMethod = SelectPaymentMethod();
                decimal amount;

                while (true)
                {
                    Console.WriteLine($"\nRemaining Balance: ${reservation.RemainingBalance:F2}");
                    Console.Write("Amount to Pay: $");

                    if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0 && amount <= reservation.RemainingBalance) 
                    {
                        break;
                    }
                    
                    message.DisplayInRed("Invalid amount. Payment must be greater than 0 and not exceed the remaining balance.");
                }

                // Update reservation payment
                reservation.AmountPaid += amount;

                // Create payment record
                string paymentID = $"PAY{nextPayment:D5}";
                Payment payment = new Payment(paymentID, reservation.ID, "Reservation", paymentMethod, amount);

                payments.Add(payment);
                nextPayment++;

                // Save payment permanently.
                SavePayments();

                Console.Clear();
                header.Line(); header.Title("Payment Result"); header.Line();

                Console.WriteLine($"\nPayment ID      : {payment.ID}");
                Console.WriteLine($"Table ID        : {tableID}");
                Console.WriteLine($"Reservation ID  : {reservation.ID}");
                Console.WriteLine($"Method          : {payment.PaymentMethod}");
                Console.WriteLine($"Amount Paid     : ${payment.Amount:F2}");
                Console.WriteLine($"Total Paid      : ${reservation.AmountPaid:F2}");
                Console.WriteLine($"Balance         : ${reservation.RemainingBalance:F2}");
                Console.WriteLine($"Status          : {reservation.PaymentStatus}");

                if (reservation.PaymentStatus == "Paid")
                {
                    message.DisplayInGreen($"\n( {reservation.ID} ) Reservation Paid in Full.");
                    paying = false;
                }
                else
                {
                    Console.WriteLine($"\n( {reservation.ID} ) Reservation Partially Paid.");

                    while (true)
                    {
                        Console.Write("\nWant to pay more? (Y/N): ");
                        string answer = Console.ReadLine()?.Trim().ToUpper() ?? "";

                        if (answer == "Y")
                        {
                            paying = true;
                            break;
                        }
                        else if (answer == "N")
                        {
                            paying = false;
                            break;
                        }

                        message.DisplayInRed("Invalid input. Enter Y or N.");
                    }
                }
            }

            Console.WriteLine("\nPress any key to continue: ");
            Console.ReadKey();
        }

        // Display Payment Records
        private void DisplayPaymentRecords()
        {
            Console.Clear();
            header.Line(); header.Title("Payment Records"); header.Line();

            if (payments.Count == 0)
            {
                message.DisplayInRed("\nNo payment records available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"{"Payment ID",-12}{"Reference ID",-15}{"Type",-12}{"Method",-20}{"Amount",-12}{"Date",-20}");
            header.Line();

            for (int i = 0; i < payments.Count; i++)
            {
                Payment payment = payments.Get(i);
                Console.WriteLine($"{payment.ID,-12}{payment.ReferenceID,-15}{payment.PaymentType,-12}{payment.PaymentMethod,-20}${payment.Amount,-11:F2}{payment.PaymentDate.ToString("MM/dd/yyyy h:mm tt"),-20}");
            }

            header.Line();
            Console.WriteLine("\nPress any key to continue: ");
            Console.ReadKey();
        }

        public void ResetPayments()
        {
            payments.Clear();
            nextPayment = 1;

            // Clear saved payment records.
            SavePayments();
        }
    }
}
