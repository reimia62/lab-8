using System;
using System.Collections.Generic;

namespace CityTransportSystem
{
    public class Route
    {
        // Поля класса
        private int id;
        private string name;
        private Schedule schedule;
        private List<Vehicle> assignedVehicles;

        // Свойства с проверками
        public int Id
        {
            get { return id; }
            set
            {
                if (value > 0)
                    id = value;
                else
                    throw new ArgumentException("ID должен быть положительным числом");
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    throw new ArgumentException("Название маршрута не может быть пустым");
            }
        }

        public Schedule Schedule
        {
            get { return schedule; }
            set
            {
                schedule = value ?? throw new ArgumentNullException(nameof(Schedule));
            }
        }

        // Конструкторы
        public Route()
        {
            assignedVehicles = new List<Vehicle>();
            schedule = new Schedule();
        }

        public Route(int id, string name, Schedule schedule) : this()
        {
            Id = id;
            Name = name;
            Schedule = schedule;
        }

        // Метод назначения транспорта на маршрут
        public bool AssignVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            if (vehicle.IsAvailable)
            {
                assignedVehicles.Add(vehicle);
                vehicle.IsAvailable = false;
                vehicle.CurrentRoute = this;
                Console.WriteLine($"Транспорт {vehicle.Model} назначен на маршрут {Name}");
                return true;
            }

            Console.WriteLine($"Транспорт {vehicle.Model} недоступен для назначения");
            return false;
        }

        // Метод снятия транспорта с маршрута
        public bool RemoveVehicle(Vehicle vehicle)
        {
            if (assignedVehicles.Remove(vehicle))
            {
                vehicle.IsAvailable = true;
                vehicle.CurrentRoute = null;
                Console.WriteLine($"Транспорт {vehicle.Model} снят с маршрута {Name}");
                return true;
            }

            Console.WriteLine($"Транспорт {vehicle.Model} не найден на маршруте {Name}");
            return false;
        }

        // Метод получения информации о маршруте
        public string GetRouteInfo()
        {
            return $"Маршрут #{Id}: {Name}, Интервал: {Schedule.Interval} мин., " +
                   $"Транспорта на маршруте: {assignedVehicles.Count}";
        }

        // Метод получения списка транспорта на маршруте
        public List<Vehicle> GetAssignedVehicles()
        {
            return new List<Vehicle>(assignedVehicles); // Возвращаем копию для инкапсуляции
        }
    }
}