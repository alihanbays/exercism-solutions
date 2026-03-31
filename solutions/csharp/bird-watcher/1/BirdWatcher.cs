using System.Runtime.CompilerServices;

class BirdCount
{
    private int[] birdsPerDay;
    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return [0, 2, 5, 3, 7, 8, 4];
    }

    public int Today()
    {
        return birdsPerDay[birdsPerDay.Length - 1];
    }

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Length - 1] += 1;
    }

    public bool HasDayWithoutBirds()
    {
        foreach (var day in birdsPerDay)
        {
            if (day == 0)
            {
                return true;
            }
        }

        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int result = 0;

        for (int i = 0; i < numberOfDays; i++)
        {
            result += birdsPerDay[i];
        }

        return result;
    }

    public int BusyDays()
    {
        int busyDayVal = 5;
        int result = 0;
        
        foreach (int day in birdsPerDay)
        {
            if (day >= busyDayVal)
            {
                result += 1;
            }
        }

        return result;
    }
}
