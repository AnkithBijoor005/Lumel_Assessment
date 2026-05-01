using System;
using System.Collections.Generic;

public class Scheduler
{
    public static int MaxTasks(List<int[]> intervals)
    {
        if (intervals == null || intervals.Count == 0)
            return 0;

        // sort by end time as there may be possibility that the first work may be take huge time
        intervals.Sort((a, b) =>
        {
            if (a[1] < b[1]) return -1;
            if (a[1] > b[1]) return 1;
            return 0;
        });

        int count = 0;
        int currentTime = 0;

        for (int i = 0; i < intervals.Count; i++)
        {
            int start = intervals[i][0];
            int end = intervals[i][1];

            if (start >= currentTime)
            {
                count++;
                currentTime = end;
            }
        }

        return count;
    }
}