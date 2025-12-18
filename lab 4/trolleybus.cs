namespace CityTransportSystem
{
    public class Trolleybus : Vehicle
    {
        // Дополнительное поле
        private int electricLineNumber;

        // Свойство
        public int ElectricLineNumber
        {
            get { return electricLineNumber; }
            set
            {
                if (value > 0)
                    electricLineNumber = value;
                else
                    throw new ArgumentException("Номер линии должен быть положительным");
            }
        }

        // Конструкторы
        public Trolleybus() : base()
        {
            ElectricLineNumber = 1;
        }

        public Trolleybus(string model, int capacity, int lineNumber) : base(model, capacity)
        {
            ElectricLineNumber = lineNumber;
        }

        // Реализация абстрактного метода
        public override string GetVehicleType()
        {
            return "Троллейбус";
        }

        // Переопределение виртуального метода
        public override void Move()
        {
            if (IsAvailable)
            {
                Console.WriteLine($"Троллейбус {Model} (линия #{ElectricLineNumber}) движется по контактной сети.");
            }
            else
            {
                base.Move();
            }
        }

        // Переопределение метода получения информации
        public override string GetInfo()
        {
            return base.GetInfo() + $", Линия: {ElectricLineNumber}";
        }

        // Специфичный метод для троллейбуса
        public bool CheckPantograph()
        {
            Console.WriteLine($"Проверка токоприемника троллейбуса {Model}...");
            return true; // Упрощенная реализация
        }
    }
}