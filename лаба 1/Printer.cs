using System;

namespace КаталогУстройств.App
{
    /// <summary>
    /// Класс "Принтер"
    /// </summary>
    public class Принтер : Устройство
    {
        private int _мощностьВт;

        public Принтер(string бренд, string модель, decimal цена, int год, int мощностьВт)
            : base(бренд, модель, цена, год)
        {
            МощностьВт = мощностьВт;
        }

        public int МощностьВт
        {
            get => _мощностьВт;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(МощностьВт), "Мощность должна быть неотрицательной.");
                _мощностьВт = value;
            }
        }

        public override string ПолучитьИнфо()
        {
            return base.ПолучитьИнфо() + $"\nПотребляемая мощность: {МощностьВт} Вт";
        }
    }
}
