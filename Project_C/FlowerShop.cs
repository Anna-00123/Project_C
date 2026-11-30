namespace FlowerShopApp
{
    public class FlowerShop
    {
        private string name = "";
        private int nextOrderNumber = 1;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва магазину не може бути порожньою.");
                name = value.Trim();
            }
        }

        public string Address { get; set; }
        public List<Flower> Stock { get; private set; } = new List<Flower>();
        public List<Employee> Employees { get; private set; } = new List<Employee>();
        public List<Customer> Customers { get; private set; } = new List<Customer>();
        public List<Order> Orders { get; private set; } = new List<Order>();

        public event StockChangedHandler? StockChanged;
        public event EventHandler<Order>? OrderCreated;

        public FlowerShop(string name, string address)
        {
            Name = name;
            Address = address ?? "";
        }

        public void AddToStock(Flower flower)
        {
            if (flower == null)
                throw new ArgumentNullException(nameof(flower));
            if (Stock.Exists(f => f.Id == flower.Id))
                throw new InvalidOperationException($"Квітка з ідентифікатором {flower.Id} вже є на складі.");
            Stock.Add(flower);
            StockChanged?.Invoke(flower, "прийнято на склад");
        }

        public Flower? FindFlowerById(int id)
        {
            return Stock.Find(f => f.Id == id);
        }

        public void HireEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            if (Employees.Contains(employee))
                throw new InvalidOperationException("Цей працівник уже працює в магазині.");
            Employees.Add(employee);
        }

        public bool FireEmployee(Employee employee)
        {
            return Employees.Remove(employee);
        }

        public List<Employee> GetFlorists()
        {
            return Employees.FindAll(e => e.Position == EmployeePosition.FLORIST);
        }

        public void RegisterCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
            if (Customers.Exists(c => c.Phone == customer.Phone))
                throw new InvalidOperationException($"Клієнт з телефоном {customer.Phone} вже зареєстрований.");
            Customers.Add(customer);
        }

        public Customer? FindCustomerByPhone(string phone)
        {
            return Customers.Find(c => c.Phone == phone?.Trim());
        }

        public Order CreateOrder(Customer customer, Bouquet bouquet,
                                 string deliveryAddress, DateTime deliveryDate)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
            if (!Customers.Contains(customer))
                throw new InvalidOperationException("Клієнт не зареєстрований у магазині.");
            if (bouquet == null)
                throw new ArgumentNullException(nameof(bouquet));
            if (bouquet.GetFlowerCount() == 0)
                throw new ArgumentException("Букет не містить жодної квітки.");
            if (deliveryDate.Date < DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(deliveryDate), "Дата доставки не може бути в минулому.");

            Order order = new Order(nextOrderNumber, customer, bouquet, deliveryAddress, deliveryDate);
            Orders.Add(order);
            nextOrderNumber++;
            OrderCreated?.Invoke(this, order);
            return order;
        }

        public Order? FindOrder(int number)
        {
            return Orders.Find(o => o.Number == number);
        }

        public List<Flower> FindFlowers(FlowerType type)
        {
            return FindFlowers(f => f.Type == type);
        }

        public List<Flower> FindFlowers(Predicate<Flower> condition)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
            return Stock.FindAll(condition);
        }

        public int ForEachFlower(Predicate<Flower> condition, Action<Flower> action)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
            if (action == null)
                throw new ArgumentNullException(nameof(action));
            List<Flower> selected = Stock.FindAll(condition);
            foreach (Flower flower in selected)
            {
                action(flower);
                StockChanged?.Invoke(flower, "змінено");
            }
            return selected.Count;
        }

        public List<Flower> GetStockSortedByPrice()
        {
            List<Flower> sorted = new List<Flower>(Stock);
            sorted.Sort();
            return sorted;
        }

        public int RemoveStaleFlowers(DateTime today)
        {
            List<Flower> stale = FindFlowers(f => f.ArrivalDate.Date <= today.Date && !f.IsFresh(today));
            foreach (Flower flower in stale)
            {
                Stock.Remove(flower);
                StockChanged?.Invoke(flower, "списано як несвіжу");
            }
            return stale.Count;
        }

        public List<Order> GetOrdersByStatus(OrderStatus status)
        {
            return Orders.FindAll(o => o.Status == status);
        }

        public decimal GetOrdersSum(Func<Order, bool> filter)
        {
            if (filter == null)
                throw new ArgumentNullException(nameof(filter));
            return Orders.Where(filter).Sum(o => o.GetAmountToPay());
        }

        public decimal GetTotalRevenue()
        {
            return GetOrdersSum(o => o.Status == OrderStatus.PAID || o.Status == OrderStatus.COMPLETED);
        }
    }
}