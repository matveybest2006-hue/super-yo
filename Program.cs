/* 
 * Банковская задача
 * Входные данные; Сумма; Срок вклада
 * Выходные данные; Сумма на счету в конце срока
 * Банковский процент - Датчик случайных чисел
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Задание_ConsoleBank1_22_ИТ_ШИРШИКОВ_МЕНЬШИКОВ
{
    internal class Program
    {
        /// <summary>
        /// Точка входа/выхода из приложения
        /// </summary>
        /// <param name="args">Параметры командной строки</param>
        static void Main(string[] args)
        {
            //Объявление величин
            double summa, persent, bonusInDay, bonusTotal;
            string temp;
            int countDays;

            //Оформление консоли
            Console.Title = "Банковская задача";
            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.Clear();

            //Ввод данных с клавиатуры
            Console.Write("Введите сумму вклада: ");    //Монитор
            temp = Console.ReadLine();    //клавиатура
            try
            {               
                summa = Convert.ToDouble(temp); //Преобразование строки в дробное число
            }
            catch (Exception)
            {
                //Обработка вохомжного сбоя
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Вы ошиблись при вводе суммы счета. Приложение будет завершено");
                Console.ReadKey();
                return;   //Завершение приложения
            }
            Console.Write("Введите срок вклада: "); //монитор
            temp = Console.ReadLine(); //клавиатура
            try
            {
                countDays = Convert.ToInt32(temp);
            }
           catch (Exception)
           
            {
                //обработка возможного сбоя
                Console.WriteLine("Вы ошиблись при вводе срока вклада. приложение будет завершено");
                Console.ReadKey();
                return; // завершение приложения
            }
            //Ввод срока
            Console.WriteLine("Ваши данные приняты");
           
            //Получение банковского % с помощью Рандом
            Random random = new Random();  //создать обьект
            //[a=5,25; b15,86]
            //число = a + Датчик(b-a+1)
            persent = 5.25 + random.NextDouble() * (15.86 - 5.25 + 1);
            Console.WriteLine("Вам назначен банковский годовой процент = {0:N2}", persent);

            //Банковские расчеты
            bonusInDay = persent / 100 / 365 * summa; //доход одного дня
            bonusTotal = bonusInDay + countDays; //доход за весь период
            summa += bonusTotal; //сумма на счету

            //Вывод результатов
            Console.WriteLine("Сумма вашего дохода = {0:N2} руб.", bonusTotal);
            Console.WriteLine("Сумма на вашем счету = {0:N2} руб.", summa);

            Console.ReadKey();
        }
    }
}
