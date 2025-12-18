using System;

namespace CityTransportSystem
{
    public abstract class Vehicle
    {
        // Статическое поле для подсчета созданных объектов
        private static int vehicleCount = 0;

        // Поля
        protected int id;
        protected string model;
        protected int capacity;
        protected bool isAvailable;
        protected Route currentRoute;

        // Свойства
        public int Id
        {
            get { return id; }
            protected set { id = value; }
        }

        public string Model
        {
            get { return model; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    model = value;
                else
                    throw new ArgumentException("Модель не может быть пустой");
            }
        }

        public int Capacity
        {
            get { return capacity; }
            set
            {
                if (value > 0)
                    capacity = value;
                else
                    throw new ArgumentException("Вместимость должна быть положительной");
            }
        }

        public bool IsAvailable
        {
            get { return isAvailable; }
            set { isAvailable = value; }
        }

        public Route CurrentRoute
        {
            get { return currentRoute; }
            set { currentRoute = value; }
        }

        // Конструктор
        protected Vehicle()
        {
            vehicleCount++;
            id = vehicleCount;
            isAvailable = true;
        }

        protected Vehicle(string model, int capacity) : this()
        {
            Model = model;
            Capacity = capacity;
        }

        // Абстрактный метод (должен быть реализован в наследниках)
        public abstract string GetVehicleType();

        // Виртуальный метод (может быть переопределен в наследниках)
        public virtual void Move()
        {
            if (!isAvailable)
                Console.WriteLine($"Транспорт {Model} не может двигаться - он на маршруте");
            else
                Console.WriteLine($"Транспорт {Model} движется.");
        }

        // Метод остановки
        public void Stop()
        {
            Console.WriteLine($"Транспорт {Model} остановился.");
        }

        // Статический метод
        public static int GetVehicleCount()
        {
            return vehicleCount;
        }

        // Метод получения информации о транспорте
        public virtual string GetInfo()
        {
            string routeInfo = currentRoute != null ? currentRoute.Name : "не назначен";
            return $"Транспорт #{Id}: {Model}, Вместимость: {Capacity}, " +
                   $"Тип: {GetVehicleType()}, На маршруте: {routeInfo}";
        }
    }
}