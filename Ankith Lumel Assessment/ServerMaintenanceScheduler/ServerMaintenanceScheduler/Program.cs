using System.Collections.Generic;
using System;

class Program
{
    static void Main()
    {
        var tasks = new List<int[]>
        {
            new int[] { 900, 1030 },
            new int[] { 1000, 1100 },
            new int[] { 1030, 1130 },
            new int[] { 1100, 1200 }
        };

        Console.WriteLine(Scheduler.MaxTasks(tasks));
        //Console.ReadLine just to make output window to not close after showing the data to make it user friendly
        Console.ReadLine();
    }
}