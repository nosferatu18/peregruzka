using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//перегрузка по кол-ву параметров
namespace pizzeria224
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            Console.WriteLine(calculator.Add(4, 5));
            Console.WriteLine(calculator.Add(4, 5, 7));
            Printer printer = new Printer();
            printer.Print(34);
            printer.Print("Тридцать четыре");
            printer.Print(34.90);

            Demo demo = new Demo();
            demo.Show("228", 67);
            demo.Show(14, "88");
        }
    }
    class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public int Add(int a, int b, int c) 
        {
            return a + b + c;
        }
    }
    //перегрузка по типам параметров
    class Printer
    {
        public void Print(int value)
        {
            Console.WriteLine($"Целое число: {value}");
        }
        public void Print(string value)
        {
            Console.WriteLine($"Строка: {value}");
        }
        public void Print(double value)
        {
            Console.WriteLine($"Дробное число: {value:F2}");
        }
    }
    //перегрузка с разным порядком параметров
    class Demo
    {
        public void Show(int a, string  b)
        {
            Console.WriteLine($"int: {a}, string {b}");
        }
        public void Show(string a, int b)//обязательно нужно менять полностью просто поменять местами a и b мало
        {
            Console.WriteLine($"int: {b}, string {a}");
        }
    }
}
