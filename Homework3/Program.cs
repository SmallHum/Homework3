using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

public class ONE
{
    // --- Разделяем ответственность на разные классы и интерфейсы. ---
    // --- Повышает гибкость кода, проще внедрять новые фишки! 🚀 ---
    public interface IPaymentMethod
    {
        public void executePayment();
    }
    public class CryptoBroMethod: IPaymentMethod
    {
        public void executePayment()
        {
            Console.WriteLine("PAYING WITH CRYPTO CURRENCY\nIT'S THE FUTURE");
        }
    }
    public class EmailSerevice
    {
        public static sendEmail(string email)
        {
            Console.WriteLine("SENT EMAIL TO %s", email);
        }
    }
    public class PriceCalculator
    {
        public static calculateTotalPrice(int quantity, double price)
        {
            return quantity * price;
        }
    }
    public class Order
    {
        public string order_name;
        public int quantity;
        public double price;
    }
}

public class TWO
{
    // --- Создаём интерфейс, и классы с разной реализацией подсчёта зарплаты в зависимости от базовой. ---
    // ---  Повышает гибкость кода. 🚀 ---
    public interface ISalary
    {
        public double calcSalary(double base_salary);
    }

    public class ZarplataDvornika: ISalary
    {
        public double calcSalary(double base_salary)
        {
            return base_salary * -0.5;
        }
    }
    public class ZarplataEpshteyna: ISalary
    {
        public double calcSalary(double base_salary)
        {
            return base_salary * 48375.34;
        }
    }
    public class Employee
    {
        public string name;
        public double base_salary;
        public string employee_type;
    }
}

public class THREE
{
    // --- Создаём отдельные интерфейсы. ---
    // --- Это позволяет уменьшить число ошибок при написании и исполнении программы. 🚀 ---
    public interface IFaxer
    {
        public void fax(string content);
    }

    public interface IScanner
    {
        public void scan(string content);
    }

    public interface IPrinter
    {
        public void print(string content);
    }

    public class CoolRichPrinter: IPrinter, IScanner, IFaxer
    {
        public void fax(string content)
        {
            Console.WriteLine("FAXING '%s'", content);
        }
        public void scan(string content)
        {
            Console.WriteLine("SCANNING '%s'", content);
        }

        public void print(string content)
        {
            Console.WriteLine("PRINTING '%s'", content);
        }
    }

    public class PoorAhhPrinterThatCantScanAndFaxBooWhatAStupidPrinterNooneWillByThat: IPrinter
    {
        public void print(string content)
        {
            Console.WriteLine("PRINTING '%s'", content);
        }
    }
}

public class FOUR
{
    // --- Создаём "третье колено", посредника для отправки Email и SMS сообщений ---
    // --- Создаёт трафарет, по которому будут создаваться другие отправщики.✨ ---
    public interface ISender
    {
        public void send(string message);
    }

    public class EmailSender: ISender
    {
        public void send(string message)
        {
            Console.WriteLine("SENDING MESSAGE VIA EMAIL '%s'", message);
        }
    }

    public class SMSSender : ISender
    {
        public void sendSMS(string message)
        {
            Console.WriteLine("SENDING MESSAGE VIA SMS '%s'", message);
        }
    }

    public class NotificationService
    {
        private ISender sender;

        public NotificationService(
            ISender sender
            )
        {
            this.sms_sender = sender;
        }

        public void sendNotification(string message)
        {
            email_sender.send(message);
        }
    }
}