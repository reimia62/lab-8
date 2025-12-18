using System;

namespace CityTransportSystem
{
    public class Schedule
    {
        // Константа класса
        public const int MIN_INTERVAL = 5;
        public const int MAX_INTERVAL = 60;

        // Поля
        private int id;
        private int interval;
        private DateTime nextDeparture;

        // Свойства
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int Interval
        {
            get { return interval; }
            set
            {
                if (value >= MIN_INTERVAL && value <= MAX_INTERVAL)
                    interval = value;
                else
                    throw new ArgumentException($"Интервал должен быть от {MIN_INTERVAL} до {MAX_INTERVAL} минут");
            }
        }

        public DateTime NextDeparture
        {
            get { return nextDeparture; }
            set { nextDeparture = value; }
        }

        // Конструкторы
        public Schedule()
        {
            nextDeparture = DateTime.Now.AddMinutes(10);
            interval = 15; // Значение по умолчанию
        }

        public Schedule(int interval) : this()
        {
            Interval = interval;
        }

        // Метод обновления расписания
        public void UpdateSchedule(int newInterval)
        {
            Interval = newInterval;
            Console.WriteLine($"Расписание #{Id} обновлено. Новый интервал: {Interval} мин.");
        }

        // Метод проверки доступности
        public bool IsAvailable()
        {
            return NextDeparture > DateTime.Now;
        }

        // Метод расчета следующего отправления
        public DateTime CalculateNextDeparture()
        {
            nextDeparture = DateTime.Now.AddMinutes(interval);
            return nextDeparture;
        }

        // Метод получения информации о расписании
        public string GetScheduleInfo()
        {
            return $"Расписание #{Id}: интервал {Interval} мин., следующее отправление: {NextDeparture:HH:mm}";
        }
    }
}