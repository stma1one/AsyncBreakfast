using System;
using System.Threading;

class Kitchen
{
    static void Main()
    {
        MakeNoamBreakfast();
    }

    public static void MakeNoamBreakfast()
    {
        PrepareIngredients();
        Toast toast = MakeToast();
        Coffee coffee = PrepareDrink();
    }

    static void PrepareIngredients()
    {
        Console.WriteLine("ingredients started");
        Thread.Sleep(2000);
        Console.WriteLine("ingredients ready");
    }

    static Toast MakeToast()
    {
        Console.WriteLine("toast started");
        Thread.Sleep(3000);
        Console.WriteLine("toast ready");
        return new Toast();
    }

    static void HeatWater()
    {
        Console.WriteLine("water started");
        Thread.Sleep(2000);
        Console.WriteLine("water ready");
    }

    static Coffee PrepareDrink()
    {
        HeatWater();
        Console.WriteLine("drink started");
        Thread.Sleep(1000);
        Console.WriteLine("drink ready");
        return new Coffee();
    }
}

class Toast { }
class Coffee { }
