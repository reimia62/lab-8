namespace CityTransportSystem
{
    public class Bus : Vehicle
    {
        // Дополнительное поле
        private string fuelType;

        // Свойство
        public string FuelType
        {
            get { return fuelType; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fuelType = value;
                else
                    throw new ArgumentException("Тип топлива не может быть пустым");
            }
        }

        // Конструкторы
        public Bus() : base()
        {
            FuelType = "Дизель";
        }

        public Bus(string model, int capacity, string fuelType) : base(model, capacity)
        {
            FuelType = fuelType;
        }

        // Реализация абстрактного метода
        public override string GetVehicleType()
        {
            return "Автобус";
        }

        // Переопределение виртуального метода
        public override void Move()
        {
            if (IsAvailable)
            {
                Console.WriteLine($"Автобус {Model} (топливо: {FuelType}) движется по маршруту.");
            }
            else
            {
                base.Move();
            }
        }

        // Переопределение метода получения информации
        public override string GetInfo()
        {
            return base.GetInfo() + $", Топливо: {FuelType}";
        }

        // Специфичный метод для автобуса
        public void Refuel(double liters)
        {
            Console.WriteLine($"Автобус {Model} заправлен на {liters} литров {FuelType}");
        }
    }
}