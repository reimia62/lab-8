namespace CityTransportSystem
{
    public class Tram : Vehicle
    {
        // Дополнительное поле
        private string railType;

        // Свойство
        public string RailType
        {
            get { return railType; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    railType = value;
                else
                    throw new ArgumentException("Тип рельсов не может быть пустым");
            }
        }

        // Конструкторы
        public Tram() : base()
        {
            RailType = "Стандартные";
        }

        public Tram(string model, int capacity, string railType) : base(model, capacity)
        {
            RailType = railType;
        }

        // Реализация абстрактного метода
        public override string GetVehicleType()
        {
            return "Трамвай";
        }

        // Переопределение виртуального метода
        public override void Move()
        {
            if (IsAvailable)
            {
                Console.WriteLine($"Трамвай {Model} (рельсы: {RailType}) движется по рельсам.");
            }
            else
            {
                base.Move();
            }
        }

        // Переопределение метода получения информации
        public override string GetInfo()
        {
            return base.GetInfo() + $", Рельсы: {RailType}";
        }

        // Специфичный метод для трамвая
        public void RingBell()
        {
            Console.WriteLine($"Трамвай {Model}: Дзынь-дзынь!");
        }
    }
}