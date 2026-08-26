using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCombinationAbstractClassAndInterface
{
    public class Application
    {
        public void Run()
        {
            Car car = new Car("Toyota", "Camry", 2020);

            Console.WriteLine("=== Информация о транспортном средстве ===");
            Console.WriteLine(car.GetInfo());
            Console.WriteLine($"Марка: {car.GetMake()}, Модель: {car.GetModel()}");

            int rentalDays = 5;
            double cost = car.CalculateRentalCost(rentalDays);

            Console.WriteLine($"\n=== Аренда на {rentalDays} дней ===");
            Console.WriteLine($"Стоимость аренды: {cost:C}");

            IRentable rentable = car;
            double costViaInterface = rentable.CalculateRentalCost(3);
            Console.WriteLine($"\n=== Аренда на 3 дня (через интерфейс) ===");
            Console.WriteLine($"Стоимость: {costViaInterface:C}");
        }
    }
}
