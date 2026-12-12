using System;

namespace homework_27
{
    abstract class SmartHome
    {
        protected string title; //название
        protected double power; //потребляемая мощность в Вт
        protected bool onOrOff; //включено ли устройство

        public SmartHome()
        {
            Console.WriteLine("Конструктор системы Умный Дом");
        }

        public string IsEnabled() //метод для изменения режима работы
        {
            string isEnabled;
            if (onOrOff) isEnabled = "включено.";
            else isEnabled = "выключено.";
            return isEnabled;
        }

        public virtual void PrintInfo() //вывод информации
        {
            Console.Write($"Устройство {title}, имеет мощность {power} Вт. В данный момент устройство {IsEnabled()}");
        }

        protected abstract double EnergyConsumption(); //абстрактный метод, расход электроэнергии за месяц

        public void ChangeMode(bool change)
        {
            onOrOff = change;
        }
    }

    class Socket : SmartHome //умная розетка
    {
        protected string connectedDevice;
        public Socket() : base() //конструктор для инициализации полей
        {
            base.title = "Умная розетка";
            base.power = 3500;
            base.onOrOff = true;
            connectedDevice = "Холодильник";
        }

        protected override double EnergyConsumption() //реализация абстрактного метода
        {
            return (power * 24 * 30) / 1000;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($" К устройству подключен {connectedDevice}, из-за чего оно работает постоянно" +
                $" и расход электроэнергии в прошлом месяце составил {EnergyConsumption()} кВт/ч.");
        }
    }

    class Lamp : SmartHome //умная розетка
    {
        protected double hoursInDay; //среднее время работы в сутки в часах
        protected ushort days; //количество дней рботы в месяц
        public Lamp() : base() //конструктор для инициализации полей
        {
            base.title = "Умная лампочка";
            base.power = 10;
            base.onOrOff = false;
            hoursInDay = 9;
            days = 28;
        }

        protected override double EnergyConsumption() //реализация абстрактного метода
        {
            return (power * hoursInDay * days) / 1000;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($" Устройство работает примерно {hoursInDay} часов {days} дней в месяц" +
                $" и расход электроэнергии в прошлом месяце составил {EnergyConsumption()} кВт/ч.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Blue;

            Socket obj = new Socket();
            obj.PrintInfo();
            obj.ChangeMode(false);
            Console.WriteLine($"Устройство {obj.IsEnabled()}");
            Console.WriteLine();
            Lamp obj1 = new Lamp();
            obj1.PrintInfo();
            obj1.ChangeMode(true);
            Console.WriteLine($"Устройство {obj1.IsEnabled()}");


            Console.ReadKey();
        }
    }
}
