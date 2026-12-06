
using System;
using Libraries;

namespace Objects // Used to represent a specific class instead of hardcoding everything
{
    public class Menu // This class represents the entire Menu
    {
        public string Category { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Menu(string category, string name, decimal price)
        {
            Category = category;
            Name = name;
            Price = price;
        }
    }

    public class OrderItem // This class represents an individual Order Item
    {
        public Menu Item { get; set; }
        public int Quantity { get; set; }

        public decimal SubTotal
        {
            get { return Item.Price * Quantity; }
        }

        public OrderItem(Menu item, int quantity)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (quantity <= 0)
            {
                throw new ArgumentException("Invalid Quantity. Must be greater than 0.");
            }

            Item = item;
            Quantity = quantity;
        }
    }

    public class Order : IComparable<Order> // This class represents the whole Order and handles priorities
    {
        public string ID { get; set; }
        public string CustomerName { get; set; }
        public bool IsPriority { get; set; }
        public int Number { get; set; }
        public string OrderType { get; set; }
        public decimal AmountPaid { get; set; }

        public MyList<OrderItem> Items { get; private set; }

        public decimal RemainingBalance
        {
            get { return Math.Max(0, Total - AmountPaid); }
        }

        public string PaymentStatus
        {
            get
            {
                if (AmountPaid <= 0)
                {
                    return "Unpaid";
                }

                if (AmountPaid >= Total)
                {
                    return "Paid";
                }

                return "Partially Paid";
            }
        }

        public decimal Total
        {
            get
            {
                decimal total = 0;

                for (int i = 0; i < Items.Count; i++)
                {
                    OrderItem item = Items.Get(i);
                    total += item.SubTotal;
                }

                return total;
            }
        }

        public Order(string id, string customerName, bool isPriority, int number, string orderType)
        {
            ID = id;
            CustomerName = customerName;
            IsPriority = isPriority;
            Number = number;
            OrderType = orderType;

            Items = new MyList<OrderItem>();
        }

        public void AddItem(Menu menu, int quantity)
        {
            OrderItem item = new OrderItem(menu, quantity);
            Items.Add(item);
        }

        public int CompareTo(Order? comparedOrder)
        {
            if (comparedOrder == null)
            {
                return -1;
            }

            if (IsPriority != comparedOrder.IsPriority)
            {
                return IsPriority ? -1 : 1;
            }

            return Number.CompareTo(comparedOrder.Number);
        }
    }

    public class TableReserve // This class represents a restaurant table
    {
        public string ID { get; set; }
        public int Capacity { get; set; }

        public Reservation? Reservation { get; set; }

        public bool IsReserved
        {
            get { return Reservation != null; }
        }

        public decimal ReservationFee
        {
            get { return 50 + Math.Max(0, Capacity - 2) * 10; }
        }

        public TableReserve(string id, int capacity)
        {
            ID = id;
            Capacity = capacity;
            Reservation = null;
        }
    }

    public class Reservation // This class represents the whole Reservation
    {
        public string ID { get; set; }
        public string TableID { get; set; }
        public string CustomerName { get; set; }
        public DateTime ReservationDate { get; set; }
        public int Guests { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }

        public Reservation(string id, string customerName, DateTime reservationDate, int guests, string tableID = "")
        {
            ID = id;
            TableID = tableID;
            CustomerName = customerName;
            ReservationDate = reservationDate;
            Guests = guests;
        }

        public decimal RemainingBalance
        {
            get { return Math.Max(0, TotalAmount - AmountPaid); }
        }

        public string PaymentStatus
        {
            get
            {
                if (AmountPaid <= 0)
                {
                    return "Unpaid";
                }

                if (AmountPaid >= TotalAmount)
                {
                    return "Paid";
                }

                return "Partially Paid";
            }
        }
    }

    public class Payment // This class represents a payment transaction
    {
        public string ID { get; set; }
        public string ReferenceID { get; set; }
        public string PaymentType { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }

        public Payment(string id, string referenceID, string paymentType, string paymentMethod, decimal amount)
        {
            ID = id;
            ReferenceID = referenceID;
            PaymentType = paymentType;
            PaymentMethod = paymentMethod;
            Amount = amount;
            PaymentDate = DateTime.Now;
        }
    }
}
