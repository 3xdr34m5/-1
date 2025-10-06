using System;

namespace КаталогУстройств.App
{
    /// <summary>
    /// Базовый класс "Устройство"
    /// </summary>
    public class Устройство
    {
        public const int МинГод = 1970;

        private string _бренд;
        private string _модель;
        private decimal _цена;
        private int _год;

        public Устройство(string бренд, string модель, decimal цена, int год)
        {
            Бренд = бренд;
            Модель = модель;
            Цена = цена;
            Год = год;
        }

        public string Бренд
        {
            get => _бренд;
            set => _бренд = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Бренд не может быть пустым.") : value.Trim();
        }

        public string Модель
        {
            get => _модель;
            set => _модель = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Модель не может быть пустой.") : value.Trim();
        }

        public decimal Цена
        {
            get => _цена;
            set
            {
                if (value < 0m) throw new ArgumentOutOfRangeException(nameof(Цена), "Цена должна быть неотрицательной.");
                _цена = decimal.Round(value, 2);
            }
        }

        public int Год
        {
            get => _год;
            set
            {
                int максГод = DateTime.Now.Year;
                if (value < МинГод || value > максГод)
                    throw new ArgumentOutOfRangeException(nameof(Год), $"Год должен быть от {МинГод} до {максГод}.");
                _год = value;
            }
        }

        public virtual string ПолучитьИнфо()
        {
            return $"Бренд: {Бренд}\nМодель: {Модель}\nЦена: {Цена:C}\nГод выпуска: {Год}";
        }

        public override string ToString() => ПолучитьИнфо();
    }
}
