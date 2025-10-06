using System;
using System.Collections.Generic;
using System.Globalization;

namespace КаталогУстройств.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var устройства = new List<Устройство>();

            while (true)
            {
                Console.WriteLine("1 - Добавить устройство");
                Console.WriteLine("2 - Показать список устройств");
                Console.WriteLine("3 - Выход");
                Console.Write("Выберите действие: ");

                if (!int.TryParse(Console.ReadLine(), out int выбор))
                {
                    Console.WriteLine("Ошибка ввода.\n");
                    continue;
                }

                if (выбор == 3) break;

                switch (выбор)
                {
                    case 1:
                        ДобавитьУстройство(устройства);
                        break;
                    case 2:
                        Console.WriteLine("\nСписок устройств:");
                        foreach (var d in устройства)
                        {
                            Console.WriteLine("--------------------");
                            Console.WriteLine(d);
                        }
                        Console.WriteLine("--------------------\n");
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда.\n");
                        break;
                }
            }
        }

        private static void ДобавитьУстройство(List<Устройство> устройства)
        {
            Console.WriteLine("Выберите тип (1 - Устройство, 2 - Принтер, 3 - Сканер):");
            if (!int.TryParse(Console.ReadLine(), out int тип)) { Console.WriteLine("Ошибка."); return; }

            try
            {
                Console.Write("Введите бренд: ");
                string бренд = Console.ReadLine();

                Console.Write("Введите модель: ");
                string модель = Console.ReadLine();

                Console.Write("Введите цену: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal цена)) { Console.WriteLine("Неверный формат цены."); return; }

                Console.Write("Введите год выпуска: ");
                if (!int.TryParse(Console.ReadLine(), out int год)) { Console.WriteLine("Неверный формат года."); return; }

                switch (тип)
                {
                    case 1:
                        устройства.Add(new Устройство(бренд, модель, цена, год));
                        Console.WriteLine("Устройство добавлено.\n");
                        break;
                    case 2:
                        Console.Write("Введите мощность (Вт): ");
                        if (!int.TryParse(Console.ReadLine(), out int мощность)) { Console.WriteLine("Неверная мощность."); return; }
                        устройства.Add(new Принтер(бренд, модель, цена, год, мощность));
                        Console.WriteLine("Принтер добавлен.\n");
                        break;
                    case 3:
                        Console.Write("Введите количество бумаги (листов): ");
                        if (!int.TryParse(Console.ReadLine(), out int бумага)) { Console.WriteLine("Неверное число."); return; }
                        устройства.Add(new Сканер(бренд, модель, цена, год, бумага));
                        Console.WriteLine("Сканер добавлен.\n");
                        break;
                    default:
                        Console.WriteLine("Неизвестный тип устройства.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}\n");
            }
        }
    }
}
