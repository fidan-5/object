using System;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

//Task1
//class Human
//{
//    public string Name;
//    public string Surname;
//    public int Age;
//    public string Gender;
//    public string Nationality;
//    public Human(string Name, string Surname, int Age, string Gender, string Nationality)
//    {
//        this.Name = Name;
//        this.Surname = Surname;
//        this.Age = Age;
//        this.Gender = Gender;
//        this.Nationality = Nationality;
//    }

//        public void getFullName()
//    {
//        Console.WriteLine($"Name: {Name}");
//        Console.WriteLine($"Surname: {Surname}");
//        Console.WriteLine($"Age: {Age}");
//        Console.WriteLine($"Gender: {Gender}");
//        Console.WriteLine($"Nationality: {Nationality}");
//    }
//    public void getBirthYear()
//    {
//        Console.WriteLine($"BirtdayYear: {2025 - Age}");
//    }

//}
//class Program
//{
//    static void Main()
//    {
//        Human human = new Human("Kite", "Smith", 20, "Female", "Azerbaijan");
//        human.getFullName();
//        human.getBirthYear();
//    }
//}



//Task2

class Device
{
    public string Brand;
    public string Model;
    public int ScreenSize;
    public int BatteryLevel;
    public int Price;
    public int SalePrice;
    public int SaleCount;

    public Device(string brand, string model, int screenSize, int batteryLevel, int price, int salePrice, int saleCount)
    {
        this.Brand = brand;
        this.Model = model;
        this.ScreenSize = screenSize;
        this.BatteryLevel = batteryLevel;
        this.Price = price;
        this.SalePrice = salePrice;
        this.SaleCount = saleCount;
    }
    public void CalculateProfit()
    {
        int sale = SaleCount * SalePrice;
        int income = sale - (Price * SaleCount);
        if (income > Price * SaleCount)
        {
            Console.WriteLine($"Income: {income}");
        }
        else
        {
            Console.WriteLine($"Damage: {(Price * SaleCount) - income}");
        }
    }
    public void DisplayBatteryLevel()
    {
        Console.WriteLine($"Battery Level: {BatteryLevel}%");
    }


    public void DisplayDetails()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"ScreenSize: {ScreenSize}");
        Console.WriteLine($"BatteryLevel: {BatteryLevel}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"SalePrice: {SalePrice}");
        Console.WriteLine($"SaleCount: {SaleCount}");
    }
}

class Phone : Device
{
    public bool isSmart;
    public Phone(string brand, string model, int screenSize, int batteryLevel, int price, int salePrice, int saleCount, bool isSmart)
        : base(brand, model, screenSize, batteryLevel, price, salePrice, saleCount)
    {
        this.isSmart = isSmart;
    }

}
class Laptop : Device
{
    public bool isRGBkeyboard;
    public Laptop(string brand, string model, int screenSize, int batteryLevel, int price, int salePrice, int saleCount, bool isRGBKeyboard)
        : base(brand, model, screenSize, batteryLevel, price, salePrice, saleCount)
    {
        this.isRGBkeyboard = isRGBKeyboard;
    }
}
class Program
{
    static void Main()
    {
        Phone phone1 = new Phone("Samsung", "Galaxy S21", 6, 85, 1500, 1700, 10, true);
        Laptop laptop1 = new Laptop("Asus", "ROG", 15, 70, 2500, 2700, 5, true);
        Phone phone2 = new Phone("Apple", "iPhone 14", 6, 90, 2800, 3000, 3, true);
        Device[] products = new Device[] { phone1, laptop1, phone2 };
        foreach (Device product in products)
        {
            Console.WriteLine(product);
        }



        void FilterByPrice(Device[] arr, int price)
        {
            foreach (Device product in products)
            {
                if (product.Price > price)
                {
                    Console.WriteLine(product.Brand);
                }
            }

        }

        FilterByPrice(products, 2000);



        void FilterByName(Device[] arr, string name)
        {
            foreach (Device product in products)
            {
                if (product.Brand == name)
                {
                    Console.WriteLine(product.Model);
                }
            }

        }

        FilterByName(products, "Samsung");
    }
}



//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//        }
//    }
//}
