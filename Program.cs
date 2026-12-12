using System;
using System.Threading;

class Breakfast
{
    static void Main()
    {
        PrepareIngredients();
        MakeToast();
        HeatWater();
        PrepareDrink();
    }

    static void PrepareIngredients()
    {
        Console.WriteLine("ingredients");
        Thread.Sleep(2000);
    }

    static void MakeToast()
    {
        Console.WriteLine("toast started");
        Thread.Sleep(3000);
        Console.WriteLine("toast ready");
    }

    static void HeatWater()
    {
        Console.WriteLine("water started");
        Thread.Sleep(2000);
        Console.WriteLine("water ready");
    }

    static void PrepareDrink()
    {
        Console.WriteLine("drink started");
        Thread.Sleep(1000);
        Console.WriteLine("drink ready");
    }
}
