namespace Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            //Student s = new Student();
            //s.Name = "Ali";
            //s.Age = 20;
            //Console.WriteLine($"Name: {s.Name}, Age: {s.Age}");
            //s.ShowInfo();

            //2
            //BankAccount account = new BankAccount();
            //account.Deposit(100);
            //account.Deposit(-50); r
            //Console.WriteLine($"Balance: {account.GetBalance()}");

            //3
            //MathTools math = new MathTools();
            //Console.WriteLine($"Add: {math.Add(5, 3)}");
            //Console.WriteLine($"Subtract: {math.Subtract(10, 4)}");
            //Console.WriteLine($"Multiply: {math.Multiply(6, 7)}");

            //4
            //Book book = new Book();
            //book.Title = "C# Programming";
            //book.Author = "Microsoft";
            //book.Pages = 500;
            //Console.WriteLine($"Book: {book.Title} by {book.Author}, {book.Pages} pages");

            //5
            //User user = new User();
            //user.Password = "123"; 
            //user.Password = "123456";

            //6
            //Product p = new Product();
            //p.AddStock(50);
            //p.Sell(20);
            //Console.WriteLine($"Stock: {p.Stock}");
            //p.Sell(40);

            //7
            //Car car = new Car();
            //car.Model = "BMW";
            //car.MaxSpeed = 250;
            //car.ShowInfo();

            //8
            //ProductWithPrice product = new ProductWithPrice();
            //product.Price = -100;
            //product.Price = 50;
            //Console.WriteLine($"Price: {product.Price}");

            //9
            //BookInfo bookInfo = new BookInfo();
            //bookInfo.Title = "Clean Code";
            //bookInfo.Author = "Robert Martin";
            //bookInfo.PageCount = 464;
            //bookInfo.PrintInfo();

            //10
            //MobilePhone phone = new MobilePhone();
            //phone.Brand = "Samsung";
            //phone.BatteryPercentage = 100;
            //phone.DecreaseBattery(30);
            //Console.WriteLine($"Battery: {phone.BatteryPercentage}%");

            //11
            //BankAccountFull bankAcc = new BankAccountFull();
            //bankAcc.Deposit(1000);
            //bankAcc.Withdraw(300);
            //bankAcc.Withdraw(800); 
            //Console.WriteLine($"Balance: {bankAcc.GetBalance()}");

            //12
            //Employee emp = new Employee();
            //emp.Name = "Kamran";
            //emp.Position = "Developer";
            //emp.ChangeSalary(2000);
            //emp.ChangeSalary(-500);

            //13
            BankSystem bankSystem = new BankSystem();
            bankSystem.Run();
        }
    }
}
