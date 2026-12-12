using System;
using System.Threading.Tasks;

class Kitchen
{
    static async Task Main()
    {
        await MakeToast();
        await MakeMilk();
        await MakePastry();
    }

    static async Task MakeToast()
    {
        Console.WriteLine("Toast: start");
        await Task.Delay(3000);
        Console.WriteLine("Toast: done");
    }

    static async Task MakeMilk()
    {
        Console.WriteLine("Milk: start");
        await Task.Delay(1000);
        Console.WriteLine("Milk: done");
    }

    static async Task MakePastry()
    {
        Console.WriteLine("Pastry: start");
        await Task.Delay(2000);
        Console.WriteLine("Pastry: done");
    }
}
