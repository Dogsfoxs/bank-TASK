using System;
using System.Collections.Generic;
using System.Linq;

namespace BankSystem
{
    #region Interfaces (Bacarıqlar / Contract-lar)

    public interface IOrganize
    {
        void Organize();
    }

    public interface ICEO : IOrganize
    {
        void Control();
        void MakeMeeting();
        void DecreasePercentage(Credit credit, double percent);
    }

    public interface IManager : IOrganize
    {
        decimal CalculateSalaries(List<Worker> workers, List<Manager> managers, CEO ceo);
    }

    public interface IWorker
    {
        void AddOperation(Operation operation);
    }

    public interface ICredit
    {
        decimal CalculatePercent();
        decimal Payment();
    }

    public interface IBank
    {
        decimal CalculateProfit();
        void ShowClientCredit(string fullname);
        void PayCredit(Client client, decimal money);
        void ShowAllCredit();
    }

#endregion

    #region Abstract Classes (Miras alma - İyerarxiya)

    public abstract class Person
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }

        protected Person(string name, string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }

        public override string ToString()
        {
            return $"{Name} {Surname} (Yaş: {Age})";
        }
    }

    public abstract class Employee : Person
    {
        public string Position { get; set; }
        public decimal Salary { get; set; }

        protected Employee(string name, string surname, int age, string position, decimal salary)
            : base(name, surname, age)
        {
            Position = position;
            Salary = salary;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Vəzifə: {Position} | Maaş: {Salary} AZN";
        }
    }

    #endregion

    #region Models (Əsas Class-lar)

    public class Operation
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ProcessName { get; set; }
        public DateTime DateTime { get; set; }

        public Operation(string processName)
        {
            ProcessName = processName;
            DateTime = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{DateTime:dd.MM.yyyy HH:mm}] Əməliyyat: {ProcessName}";
        }
    }

    public class Client : Person
    {
        public string LiveAddress { get; set; }
        public string WorkAddress { get; set; }
        public decimal Salary { get; set; }

        public Client(string name, string surname, int age, string liveAddress, string workAddress, decimal salary)
            : base(name, surname, age)
        {
            LiveAddress = liveAddress;
            WorkAddress = workAddress;
            Salary = salary;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Yaşayış: {LiveAddress} | İş: {WorkAddress} | Maaş: {Salary} AZN";
        }
    }

    public class Credit : ICredit
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Client Client { get; set; }
        public decimal Amount { get; set; }
        public double Percent { get; set; }
        public int Months { get; set; }
        public decimal PaidAmount { get; set; } = 0;

        public Credit(Client client, decimal amount, double percent, int months)
        {
            Client = client;
            Amount = amount;
            Percent = percent;
            Months = months;
        }

        // Ümumi faiz məbləğini hesablayır
        public decimal CalculatePercent()
        {
            return Amount * (decimal)(Percent / 100.0);
        }

        // Ümumi ödənilməli olan məbləği (əsas məbləğ + faiz) qaytarır
        public decimal TotalAmountWithPercent()
        {
            return Amount + CalculatePercent();
        }

        // Aylıq ödəniş məbləğini hesablayır
        public decimal Payment()
        {
            return Math.Round(TotalAmountWithPercent() / Months, 2);
        }

        // Qalan borc
        public decimal RemainingDebt()
        {
            return TotalAmountWithPercent() - PaidAmount;
        }

        public override string ToString()
        {
            return $"Müştəri: {Client.Name} {Client.Surname} | Məbləğ: {Amount} AZN | Faiz: {Percent}% | Müddət: {Months} ay | Aylıq: {Payment()} AZN | Qalan borc: {RemainingDebt()} AZN";
        }
    }

    public class CEO : Employee, ICEO
    {
        public CEO(string name, string surname, int age, decimal salary)
            : base(name, surname, age, "CEO", salary) { }

        public void Control()
        {
            Console.WriteLine($"CEO {Name} {Surname} bankın ümumi iş prosesinə nəzarət edir.");
        }

        public void Organize()
        {
            Console.WriteLine($"CEO {Name} {Surname} strateji işləri təşkil edir.");
        }

        public void MakeMeeting()
        {
            Console.WriteLine($"CEO {Name} {Surname} idarə heyəti ilə iclas keçirir.");
        }

        public void DecreasePercentage(Credit credit, double percent)
        {
            if (credit.Percent > percent)
            {
                credit.Percent -= percent;
                Console.WriteLine($"{credit.Client.Name} adlı müştərinin kredit faizi {percent}% endirildi. Yeni faiz: {credit.Percent}%");
            }
            else
            {
                Console.WriteLine("Endirim faizi mövcud faizdən böyük və ya bərabər ola bilməz.");
            }
        }
    }

    public class Worker : Employee, IWorker
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public List<Operation> Operations { get; set; } = new List<Operation>();

        public Worker(string name, string surname, int age, string position, decimal salary, TimeSpan startTime, TimeSpan endTime)
            : base(name, surname, age, position, salary)
        {
            StartTime = startTime;
            EndTime = endTime;
        }

        public void AddOperation(Operation operation)
        {
            Operations.Add(operation);
            Console.WriteLine($"İşçi {Name} {Surname} yeni əməliyyat əlavə etdi: {operation.ProcessName}");
        }
    }

    public class Manager : Employee, IManager
    {
        public Manager(string name, string surname, int age, decimal salary)
            : base(name, surname, age, "Manager", salary) { }

        public void Organize()
        {
            Console.WriteLine($"Menecer {Name} {Surname} şöbənin işini təşkil edir.");
        }

        public decimal CalculateSalaries(List<Worker> workers, List<Manager> managers, CEO ceo)
        {
            decimal total = ceo != null ? ceo.Salary : 0;
            total += workers.Sum(w => w.Salary);
            total += managers.Sum(m => m.Salary);
            return total;
        }
    }

    public class Bank : IBank
    {
        public string Name { get; set; }
        public decimal Budget { get; set; }
        public decimal Profit { get; private set; }
        public CEO CEO { get; set; }
        public List<Worker> Workers { get; set; } = new List<Worker>();
        public List<Manager> Managers { get; set; } = new List<Manager>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<Credit> Credits { get; set; } = new List<Credit>();

        public Bank(string name, decimal budget, CEO ceo)
        {
            Name = name;
            Budget = budget;
            CEO = ceo;
        }

        public void GiveCredit(Credit credit)
        {
            if (Budget >= credit.Amount)
            {
                Budget -= credit.Amount;
                Credits.Add(credit);
                if (!Clients.Contains(credit.Client))
                {
                    Clients.Add(credit.Client);
                }
                Console.WriteLine($"{credit.Client.Name} {credit.Client.Surname} üçün {credit.Amount} AZN kredit ayrıldı.");
            }
            else
            {
                Console.WriteLine("Bankın büdcəsində kifayət qədər vəsait yoxdur.");
            }
        }

        // Bütün kreditlərdən gələcək faiz gəlirini hesablayır
        public decimal CalculateProfit()
        {
            Profit = Credits.Sum(c => c.CalculatePercent());
            return Profit;
        }

        public void ShowClientCredit(string fullname)
        {
            var clientCredits = Credits.Where(c => $"{c.Client.Name} {c.Client.Surname}".Equals(fullname, StringComparison.OrdinalIgnoreCase)).ToList();

            if (clientCredits.Count == 0)
            {
                Console.WriteLine($"{fullname} adına aktiv kredit tapılmadı.");
                return;
            }

            Console.WriteLine($"\n--- {fullname} adlı müştərinin kreditləri ---");
            foreach (var credit in clientCredits)
            {
                Console.WriteLine(credit);
            }
        }

        public void PayCredit(Client client, decimal money)
        {
            var credit = Credits.FirstOrDefault(c => c.Client.Id == client.Id && c.RemainingDebt() > 0);

            if (credit == null)
            {
                Console.WriteLine($"{client.Name} {client.Surname} adına ödəniləcək aktiv kredit yoxdur.");
                return;
            }

            if (money <= 0)
            {
                Console.WriteLine("Ödəniş məbləği 0-dan böyük olmalıdır.");
                return;
            }

            credit.PaidAmount += money;
            Budget += money;

            Console.WriteLine($"{client.Name} {client.Surname} {money} AZN ödəniş etdi. Qalan borc: {Math.Max(0, credit.RemainingDebt())} AZN");
        }

        public void ShowAllCredit()
        {
            Console.WriteLine($"\n=== {Name} Bankının Bütün Kreditləri ===");
            if (Credits.Count == 0)
            {
                Console.WriteLine("Heç bir kredit verilməyib.");
                return;
            }

            foreach (var credit in Credits)
            {
                Console.WriteLine(credit);
            }
        }
    }

    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. CEO və Bank yaradılır
            CEO ceo = new CEO("Kamran", "Əliyev", 42, 5000);
            Bank bank = new Bank("Kapital Pro Bank", 100000, ceo);

            // 2. Manager və Worker əlavə edilir
            Manager manager = new Manager("Leyla", "Həsənova", 35, 2500);
            Worker worker = new Worker("Rəşad", "Məmmədov", 26, "Kredit mütəxəssisi", 1200, new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

            bank.Managers.Add(manager);
            bank.Workers.Add(worker);

            // 3. Müştəri və Kredit yaradılır
            Client client1 = new Client("Elvin", "Quliyev", 29, "Bakı, Nəsimi r.", "IT Şirkəti", 1800);
            Credit credit1 = new Credit(client1, 5000, 12, 12);

            // 4. Kredit verilir və işçi əməliyyatı qeyd edir
            bank.GiveCredit(credit1);
            worker.AddOperation(new Operation($"{client1.Name} {client1.Surname} üçün kredit rəsmiləşdirildi"));

            // 5. CEO metodları
            ceo.Control();
            ceo.MakeMeeting();
            ceo.DecreasePercentage(credit1, 2); // Faiz 12%-dən 10%-ə düşür

            // 6. Bütün kreditlərə baxış və ödəniş
            bank.ShowAllCredit();
            bank.PayCredit(client1, 500);
            bank.ShowClientCredit("Elvin Quliyev");

            // 7. Maaşlar və Mənfəət hesablanması
            decimal totalSalaries = manager.CalculateSalaries(bank.Workers, bank.Managers, bank.CEO);
            Console.WriteLine($"\nBankın aylıq ümumi maaş xərci: {totalSalaries} AZN");
            Console.WriteLine($"Kreditlərdən gözlənilən ümumi faiz gəliri: {bank.CalculateProfit()} AZN");
            Console.WriteLine($"Bankın cari büdcəsi: {bank.Budget} AZN");
        }
    }
}