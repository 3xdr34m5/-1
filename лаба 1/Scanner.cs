using System;

namespace КаталогУстройств.App
{
    /// <summary>
    /// Класс "Сканер"
    /// </summary>
    public class Сканер : Устройство
    {
        private int _бумага;

        public Сканер(string бренд, string модель, decimal цена, int год, int бумага)
            : base(бренд, модель, цена, год)
        {
            Бумага = бумага;
        }

        public int Бумага
        {
            get => _бумага;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Бумага), "Количество бумаги не может быть отрицательным.");
                _бумага = value;
            }
        }

        public override string ПолучитьИнфо()
        {
            return base.ПолучитьИнфо() + $"\nВместимость бумаги: {Бумага} листов";
        }
    }
}
