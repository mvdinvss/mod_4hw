using System;
using System.Collections.Generic;

namespace TransportFactorySystem
{

    public interface IVehicle
    {
        void Drive();
        void Refuel();
        void DisplayInfo();
    }
    public class Car : IVehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string FuelType { get; set; }

        public Car(string brand, string model, string fuelType)
        {
            Brand = brand;
            Model = model;
            FuelType = fuelType;
        }

        public void Drive()
        {
            Console.WriteLine($"Автомобиль {Brand} {Model} едет по дороге.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Автомобиль {Brand} {Model} заправляется {FuelType}.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Автомобиль: {Brand} {Model}, Топливо: {FuelType}");
        }
    }

    public class Motorcycle : IVehicle
    {
        public string Type { get; set; } // спортивный, туристический
        public int EngineCapacity { get; set; } // объем двигателя 

        public Motorcycle(string type, int engineCapacity)
        {
            Type = type;
            EngineCapacity = engineCapacity;
        }

        public void Drive()
        {
            Console.WriteLine($"Мотоцикл ({Type}) с двигателем {EngineCapacity}см³ мчится по трассе.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Мотоцикл ({Type}) заправляется бензином.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Мотоцикл: Тип - {Type}, Объем двигателя - {EngineCapacity}см³");
        }
    }

    public class Truck : IVehicle
    {
        public double LoadCapacity { get; set; } // грузоподъемность
        public int Axles { get; set; } // колво осей

        public Truck(double loadCapacity, int axles)
        {
            LoadCapacity = loadCapacity;
            Axles = axles;
        }

        public void Drive()
        {
            Console.WriteLine($"Грузовик грузоподъемностью {LoadCapacity}т с {Axles} осями везет груз.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Грузовик заправляется дизельным топливом.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Грузовик: Грузоподъемность - {LoadCapacity}т, Оси - {Axles}");
        }
    }
    public class Bus : IVehicle
    {
        public int PassengerCapacity { get; set; }
        public string RouteNumber { get; set; }

        public Bus(int passengerCapacity, string routeNumber)
        {
            PassengerCapacity = passengerCapacity;
            RouteNumber = routeNumber;
        }

        public void Drive()
        {
            Console.WriteLine($"Автобус маршрута {RouteNumber} везет {PassengerCapacity} пассажиров.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Автобус заправляется на автобусном парке.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Автобус: Маршрут {RouteNumber}, Вместимость - {PassengerCapacity} чел.");
        }
    }

    
    public class ElectricScooter : IVehicle
    {
        public int MaxSpeed { get; set; }
        public int BatteryRange { get; set; }

        public ElectricScooter(int maxSpeed, int batteryRange)
        {
            MaxSpeed = maxSpeed;
            BatteryRange = batteryRange;
        }

        public void Drive()
        {
            Console.WriteLine($"Электросамокат разгоняется до {MaxSpeed} км/ч.");
        }

        public void Refuel() 
        {
            Console.WriteLine($"Электросамокат заряжается. Запаса хода: {BatteryRange} км.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Электросамокат: Макс. скорость - {MaxSpeed} км/ч, Запас хода - {BatteryRange} км");
        }
    }


    public abstract class VehicleFactory
    {
        public abstract IVehicle CreateVehicle();

        
        public void TestVehicle()
        {
            IVehicle vehicle = CreateVehicle();
            vehicle.DisplayInfo();
            vehicle.Drive();
            vehicle.Refuel();
            Console.WriteLine();
        }
    }

    // 4. Конкретные фабрики для каждого типа транспорта
    public class CarFactory : VehicleFactory
    {
        private string _brand;
        private string _model;
        private string _fuelType;

        public CarFactory(string brand, string model, string fuelType)
        {
            _brand = brand;
            _model = model;
            _fuelType = fuelType;
        }

        public override IVehicle CreateVehicle()
        {
            return new Car(_brand, _model, _fuelType);
        }
    }

    public class MotorcycleFactory : VehicleFactory
    {
        private string _type;
        private int _engineCapacity;

        public MotorcycleFactory(string type, int engineCapacity)
        {
            _type = type;
            _engineCapacity = engineCapacity;
        }

        public override IVehicle CreateVehicle()
        {
            return new Motorcycle(_type, _engineCapacity);
        }
    }

    public class TruckFactory : VehicleFactory
    {
        private double _loadCapacity;
        private int _axles;

        public TruckFactory(double loadCapacity, int axles)
        {
            _loadCapacity = loadCapacity;
            _axles = axles;
        }

        public override IVehicle CreateVehicle()
        {
            return new Truck(_loadCapacity, _axles);
        }
    }

    // Фабрики для дополнительных типов транспорта
    public class BusFactory : VehicleFactory
    {
        private int _passengerCapacity;
        private string _routeNumber;

        public BusFactory(int passengerCapacity, string routeNumber)
        {
            _passengerCapacity = passengerCapacity;
            _routeNumber = routeNumber;
        }

        public override IVehicle CreateVehicle()
        {
            return new Bus(_passengerCapacity, _routeNumber);
        }
    }

    public class ElectricScooterFactory : VehicleFactory
    {
        private int _maxSpeed;
        private int _batteryRange;

        public ElectricScooterFactory(int maxSpeed, int batteryRange)
        {
            _maxSpeed = maxSpeed;
            _batteryRange = batteryRange;
        }

        public override IVehicle CreateVehicle()
        {
            return new ElectricScooter(_maxSpeed, _batteryRange);
        }
    }

    // Класс для управления транспортным парком
    public class TransportFleet
    {
        private List<IVehicle> _vehicles = new List<IVehicle>();

        public void AddVehicle(IVehicle vehicle)
        {
            _vehicles.Add(vehicle);
            Console.WriteLine("Транспортное средство добавлено в парк.");
        }

        public void ShowAllVehicles()
        {
            Console.WriteLine("\n=== ТРАНСПОРТНЫЙ ПАРК ===");
            if (_vehicles.Count == 0)
            {
                Console.WriteLine("Парк пуст.");
                return;
            }

            for (int i = 0; i < _vehicles.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                _vehicles[i].DisplayInfo();
            }
        }

        public void TestAllVehicles()
        {
            Console.WriteLine("\n=== ТЕСТ-ДРАЙВ ВСЕХ ТРАНСПОРТНЫХ СРЕДСТВ ===");
            foreach (var vehicle in _vehicles)
            {
                vehicle.Drive();
                vehicle.Refuel();
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ТРАНСПОРТНЫМ ПАРКОМ ===\n");

            TransportFleet fleet = new TransportFleet();

            while (true)
            {
                Console.WriteLine("\nГЛАВНОЕ МЕНЮ:");
                Console.WriteLine("1 - Создать новое транспортное средство");
                Console.WriteLine("2 - Показать весь транспортный парк");
                Console.WriteLine("3 - Провести тест-драйв всех ТС");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateVehicleInteractive(fleet);
                        break;
                    case "2":
                        fleet.ShowAllVehicles();
                        break;
                    case "3":
                        fleet.TestAllVehicles();
                        break;
                    case "0":
                        Console.WriteLine("Программа завершена.");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Пожалуйста, попробуйте снова.");
                        break;
                }
            }
        }

        static void CreateVehicleInteractive(TransportFleet fleet)
        {
            Console.WriteLine("\n СОЗДАНИЕ НОВОГО ТРАНСПОРТНОГО СРЕДСТВА");
            Console.WriteLine("Выберите тип транспорта:");
            Console.WriteLine("1 - Автомобиль");
            Console.WriteLine("2 - Мотоцикл");
            Console.WriteLine("3 - Грузовик");
            Console.WriteLine("4 - Автобус");
            Console.WriteLine("5 - Электросамокат");
            Console.WriteLine("0 - Отмена");
            Console.Write("Ваш выбор: ");

            string typeChoice = Console.ReadLine();
            VehicleFactory factory = null;

            try
            {
                switch (typeChoice)
                {
                    case "1": // Автомобиль
                        Console.Write("Введите марку автомобиля: ");
                        string brand = Console.ReadLine();
                        Console.Write("Введите модель автомобиля: ");
                        string model = Console.ReadLine();
                        Console.Write("Введите тип топлива (бензин/дизель/электро): ");
                        string fuelType = Console.ReadLine();

                        factory = new CarFactory(brand, model, fuelType);
                        break;

                    case "2": // Мотоцикл
                        Console.Write("Введите тип мотоцикла (спортивный/туристический): ");
                        string bikeType = Console.ReadLine();
                        Console.Write("Введите объем двигателя (см³): ");
                        if (int.TryParse(Console.ReadLine(), out int engineCapacity))
                        {
                            factory = new MotorcycleFactory(bikeType, engineCapacity);
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: Неверный формат объема двигателя.");
                            return;
                        }
                        break;

                    case "3": // Грузовик
                        Console.Write("Введите грузоподъемность (тонн): ");
                        if (double.TryParse(Console.ReadLine(), out double loadCapacity))
                        {
                            Console.Write("Введите количество осей: ");
                            if (int.TryParse(Console.ReadLine(), out int axles))
                            {
                                factory = new TruckFactory(loadCapacity, axles);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка: Неверный формат количества осей.");
                                return;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: Неверный формат грузоподъемности.");
                            return;
                        }
                        break;

                    case "4": // Автобус
                        Console.Write("Введите вместимость пассажиров: ");
                        if (int.TryParse(Console.ReadLine(), out int passengerCapacity))
                        {
                            Console.Write("Введите номер маршрута: ");
                            string routeNumber = Console.ReadLine();
                            factory = new BusFactory(passengerCapacity, routeNumber);
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: Неверный формат вместимости.");
                            return;
                        }
                        break;

                    case "5": // Электросамокат
                        Console.Write("Введите максимальную скорость (км/ч): ");
                        if (int.TryParse(Console.ReadLine(), out int maxSpeed))
                        {
                            Console.Write("Введите запас хода (км): ");
                            if (int.TryParse(Console.ReadLine(), out int batteryRange))
                            {
                                factory = new ElectricScooterFactory(maxSpeed, batteryRange);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка: Неверный формат запаса хода.");
                                return;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: Неверный формат максимальной скорости.");
                            return;
                        }
                        break;

                    case "0":
                        Console.WriteLine("Создание отменено.");
                        return;

                    default:
                        Console.WriteLine("Неверный выбор типа транспорта.");
                        return;
                }

                if (factory != null)
                {
                    IVehicle vehicle = factory.CreateVehicle();
                    fleet.AddVehicle(vehicle);
                    Console.WriteLine("\nИнформация о созданном транспортном средстве:");
                    vehicle.DisplayInfo();
                    Console.WriteLine("\nТестирование:");
                    vehicle.Drive();
                    vehicle.Refuel();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании транспортного средства: {ex.Message}");
            }
        }
    }
}