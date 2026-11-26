using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.FrezeTK.Sprint2.Task5.V8.Lib
{
    public class DataService : ISprint2Task5V8
    {
        public string FindDateOfPreviousDay(int m, int n)
        {
            int prevDay = n;
            int prevMonth = m;

            if (n > 1)
            {
                prevDay = n - 1;
            }
            else
            {
                prevMonth = m - 1;
                switch (prevMonth)
                {
                    case 1:
                    case 3:
                    case 5:
                    case 7:
                    case 8:
                    case 10:
                    case 12:
                        prevDay = 31;
                        break;
                    case 4:
                    case 6:
                    case 9:
                    case 11:
                        prevDay = 30;
                        break;
                    case 2:
                        prevDay = 28;
                        break;
                    default:
                        throw new ArgumentException($"Некорректный номер месяца: {m}");
                }
            }

            string dayStr = prevDay < 10 ? $"0{prevDay}" : $"{prevDay}";
            string monthStr = prevMonth < 10 ? $"0{prevMonth}" : $"{prevMonth}";

            return $"{dayStr}.{monthStr}";
        }
    }
}
