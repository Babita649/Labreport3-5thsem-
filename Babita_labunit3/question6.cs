using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Babita_labunit3
{
    /*

    class Time
    {
        int hours, minutes, seconds;

        public Time()
        {
            hours = minutes = seconds = 0;
        }

        public Time(int h, int m, int s)
        {
            hours = h;
            minutes = m;
            seconds = s;
        }

        public Time Add(Time t)
        {
            int s = seconds + t.seconds;
            int m = minutes + t.minutes + s / 60;
            int h = hours + t.hours + m / 60;

            return new Time(h, m % 60, s % 60);
        }

        public Time Subtract(Time t)
        {
            int total1 = hours * 3600 + minutes * 60 + seconds;
            int total2 = t.hours * 3600 + t.minutes * 60 + t.seconds;

            int diff = Math.Abs(total1 - total2);

            int h = diff / 3600;
            int m = (diff % 3600) / 60;
            int s = diff % 60;

            return new Time(h, m, s);
        }

        public void Display()
        {
            Console.WriteLine(hours + ":" + minutes + ":" + seconds);
        }
    }

    class Program
    {
        static void Main()
        {
            Time t1 = new Time(3, 30, 45);
            Time t2 = new Time(2, 20, 35);

            Console.Write("Addition: ");
            t1.Add(t2).Display();

            Console.Write("Subtraction: ");
            t1.Subtract(t2).Display();
        }
    }*/
}
