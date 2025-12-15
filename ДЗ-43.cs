using System;
using System.Collections.Generic;

public class Train
{
    private string _departureCity;
    private string _arrivalCity;
    private int _passengerCount;
    private List<Wagon> _wagons;

    public Train(string departureCity, string arrivalCity, int passengerCount)
    {
        _departureCity = departureCity;
        _arrivalCity = arrivalCity;
        _passengerCount = passengerCount;
        _wagons = new List<Wagon>();
    }

    public string GetRoute()
    {
        return $"{_departureCity} - {_arrivalCity}";
    }

    public int GetPassengerCount()
    {
        return _passengerCount;
    }

    public int GetWagonCount()
    {
        return _wagons.Count;
    }

    public void AddWagon(Wagon wagon)
    {
        _wagons.Add(wagon);
    }

    public void ShowShortInfo()
    {
        Console.WriteLine($"Поезд: {GetRoute()}, Пассажиров: {_passengerCount}, Вагонов: {_wagons.Count}");
    }

    public void ShowFullInfo()
    {
        Console.WriteLine("\n=== ПОЛНАЯ ИНФОРМАЦИЯ О ПОЕЗДЕ ===");
        Console.WriteLine($"Маршрут: {_departureCity} - {_arrivalCity}");
        Console.WriteLine($"Количество пассажиров: {_passengerCount}");
        Console.WriteLine($"Количество вагонов: {_wagons.Count}");

        if (_wagons.Count > 0)
        {
            Console.WriteLine("\nИнформация о вагонах:");
            int totalCapacity = 0;

            for (int i = 0; i < _wagons.Count; i++)
            {
                Console.WriteLine($"Вагон {i + 1}: вместимость {_wagons[i].Capacity} пассажиров");
                totalCapacity += _wagons[i].Capacity;
            }

            Console.WriteLine($"\nОбщая вместимость: {totalCapacity} пассажиров");

            bool hasEnoughCapacity = totalCapacity >= _passengerCount;

            if (hasEnoughCapacity == true)
            {
                Console.WriteLine("Вместимость достаточна для всех пассажиров");
            }
            else
            {
                Console.WriteLine("Внимание: вместимость недостаточна для всех пассажиров!");
            }
        }

        Console.WriteLine(new string('=', 40));
    }
}

public class Wagon
{
    private int _capacity;

    public Wagon(int capacity)
    {
        _capacity = capacity;
    }

    public int Capacity => _capacity;
}

public class Dispatcher
{
    private List<Train> _trains;
    private Random _random;
    private const int MinPassengers = 50;
    private const int MaxPassengers = 500;
    private const int WagonCapacity = 50;
    private const int MinWagonCapacity = 40;
    private const int MaxWagonCapacity = 60;

    public Dispatcher()
    {
        _trains = new List<Train>();
        _random = new Random();
    }

    public void ShowAllTrains()
    {
        if (_trains.Count == 0)
        {
            Console.WriteLine("Диспетчер не создал ни одного поезда.");
            return;
        }

        Console.WriteLine("\n=== СОЗДАННЫЕ ПОЕЗДА ===");

        for (int i = 0; i < _trains.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            _trains[i].ShowShortInfo();
        }
    }

    public void CreateTrain()
    {
        Console.WriteLine("\n=== СОЗДАНИЕ НОВОГО ПОЕЗДА ===");

        Train newTrain = ProcessTrainCreation();
        _trains.Add(newTrain);

        Console.WriteLine("\nПоезд успешно создан и добавлен к диспетчеру!");
        newTrain.ShowFullInfo();
    }

    private Train ProcessTrainCreation()
    {
        string departureCity = GetDepartureCity();
        string arrivalCity = GetArrivalCity(departureCity);
        int passengerCount = SellTickets();
        Train train = new Train(departureCity, arrivalCity, passengerCount);
        FormTrain(train);

        return train;
    }

    private string GetDepartureCity()
    {
        Console.Write("Введите город отправления: ");
        string city = Console.ReadLine().Trim();

        bool isValidCity = string.IsNullOrEmpty(city) == false;

        while (isValidCity == false)
        {
            Console.WriteLine("Город не может быть пустым!");
            Console.Write("Введите город отправления: ");
            city = Console.ReadLine().Trim();
            isValidCity = string.IsNullOrEmpty(city) == false;
        }

        return city;
    }

    private string GetArrivalCity(string departureCity)
    {
        Console.Write("Введите город прибытия: ");
        string city = Console.ReadLine().Trim();

        bool isValidCity = string.IsNullOrEmpty(city) == false;
        bool isSameCity = city.Equals(departureCity, StringComparison.OrdinalIgnoreCase);

        while (isValidCity == false || isSameCity == true)
        {
            if (isValidCity == false)
            {
                Console.WriteLine("Город не может быть пустым!");
            }
            else
            {
                Console.WriteLine("Город прибытия не может совпадать с городом отправления!");
            }

            Console.Write("Введите город прибытия: ");
            city = Console.ReadLine().Trim();
            isValidCity = string.IsNullOrEmpty(city) == false;
            isSameCity = city.Equals(departureCity, StringComparison.OrdinalIgnoreCase);
        }

        return city;
    }

    private int SellTickets()
    {
        int passengerCount = _random.Next(MinPassengers, MaxPassengers + 1);
        Console.WriteLine($"Продано билетов: {passengerCount} пассажиров");
        return passengerCount;
    }

    private void FormTrain(Train train)
    {
        int remainingPassengers = train.GetPassengerCount();
        int wagonCount = 0;

        Console.WriteLine("\nФормирование состава поезда...");

        while (remainingPassengers > 0)
        {
            wagonCount++;

            int wagonCapacity = GetWagonCapacity();
            Wagon wagon = new Wagon(wagonCapacity);
            train.AddWagon(wagon);

            remainingPassengers -= wagonCapacity;

            Console.WriteLine($"Добавлен вагон {wagonCount}: вместимость {wagonCapacity} пассажиров");

            if (remainingPassengers <= 0)
            {
                Console.WriteLine($"Все пассажиры размещены. Всего вагонов: {wagonCount}");
            }
        }
    }

    private int GetWagonCapacity()
    {
        bool useDifferentCapacity = _random.Next(0, 2) == 0;

        if (useDifferentCapacity == true)
        {
            return _random.Next(MinWagonCapacity, MaxWagonCapacity + 1);
        }

        return WagonCapacity;
    }
}

public class DispatcherInterface
{
    private const string CommandCreateTrain = "1";
    private const string CommandExit = "0";

    private const string InvalidChoiceMessage = "Неверный выбор. Попробуйте снова.";
    private const string FarewellMessage = "Выход из программы. До свидания!";

    private Dispatcher _dispatcher;
    private bool _isRunning;

    public DispatcherInterface()
    {
        _dispatcher = new Dispatcher();
        _isRunning = true;
    }

    public void Run()
    {
        Console.WriteLine("=== ДИСПЕТЧЕР ПОЕЗДОВ ===");
        ProcessMainLoop();
    }

    private void ProcessMainLoop()
    {
        while (_isRunning == true)
        {
            ShowMainMenu();
            ProcessMainCommand();
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
        _dispatcher.ShowAllTrains();
        Console.WriteLine($"\n{CommandCreateTrain}. Создать новый поезд");
        Console.WriteLine($"{CommandExit}. Завершить работу");
        Console.Write("\nВыберите действие: ");
    }

    private void ProcessMainCommand()
    {
        string command = Console.ReadLine();

        switch (command)
        {
            case CommandCreateTrain:
                ProcessCreateTrain();
                break;

            case CommandExit:
                ProcessExit();
                break;

            default:
                ProcessInvalidCommand();
                break;
        }
    }

    private void ProcessCreateTrain()
    {
        _dispatcher.CreateTrain();
    }

    private void ProcessExit()
    {
        Console.WriteLine(FarewellMessage);
        _isRunning = false;
    }

    private void ProcessInvalidCommand()
    {
        Console.WriteLine(InvalidChoiceMessage);
    }
}

class Program
{
    static void Main()
    {
        DispatcherInterface dispatcherInterface = new DispatcherInterface();
        dispatcherInterface.Run();
    }
}