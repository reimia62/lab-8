using System;

namespace CityTransportSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система управления городским транспортом ===\n");

            try
            {
                // Создание расписания
                Schedule schedule1 = new Schedule(20);
                Schedule schedule2 = new Schedule(15);

                // Создание маршрутов
                Route route1 = new Route(1, "Центр - Вокзал", schedule1);
                Route route2 = new Route(2, "Южный район - Северный", schedule2);

                // Создание транспорта
                Bus bus1 = new Bus("МАЗ-203", 80, "Дизель");
                Bus bus2 = new Bus("МАЗ-215", 120, "Газ");

                Trolleybus trolleybus1 = new Trolleybus("БКМ-321", 100, 5);
                Trolleybus trolleybus2 = new Trolleybus("БКМ-333", 120, 3);

                Tram tram1 = new Tram("ЛМ-2008", 150, "Стандартные");
                Tram tram2 = new Tram("71-623", 180, "Низкопольные");

                // Назначение транспорта на маршруты
                Console.WriteLine("\n--- Назначение транспорта на маршруты ---");
                route1.AssignVehicle(bus1);
                route1.AssignVehicle(trolleybus1);
                route2.AssignVehicle(tram1);
                route2.AssignVehicle(bus2);

                // Попытка назначить уже занятый транспорт
                route1.AssignVehicle(bus1);

                // Вывод информации
                Console.WriteLine("\n--- Информация о маршрутах ---");
                Console.WriteLine(route1.GetRouteInfo());
                Console.WriteLine(route2.GetRouteInfo());

                Console.WriteLine("\n--- Информация о транспорте ---");
                Console.WriteLine(bus1.GetInfo());
                Console.WriteLine(trolleybus1.GetInfo());
                Console.WriteLine(tram1.GetInfo());

                Console.WriteLine("\n--- Движение транспорта ---");
                bus1.Move(); // Не должен двигаться - на маршруте
                trolleybus1.Move(); // Не должен двигаться - на маршруте
                tram2.Move(); // Должен двигаться - свободен

                Console.WriteLine("\n--- Специфичные действия транспорта ---");
                bus2.Refuel(50.5);
                trolleybus2.CheckPantograph();
                tram2.RingBell();

                // Снятие транспорта с маршрута
                Console.WriteLine("\n--- Снятие транспорта с маршрута ---");
                route1.RemoveVehicle(bus1);
                bus1.Move(); // Теперь должен двигаться

                // Статистика
                Console.WriteLine("\n--- Статистика ---");
                Console.WriteLine($"Всего создано транспорта: {Vehicle.GetVehicleCount()}");

                // Обработка исключений
                Console.WriteLine("\n--- Тест обработки ошибок ---");
                try
                {
                    Bus invalidBus = new Bus("", 100, "Дизель");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка создания транспорта: {ex.Message}");
                }

                try
                {
                    Schedule invalidSchedule = new Schedule(100); // Неправильный интервал
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка создания расписания: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }

            Console.WriteLine("\n=== Работа программы завершена ===");
        }
    }
}