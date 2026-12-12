using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Kitchen
{
    static async Task Main()
    {
        await NoamBreakfast();
    }

    static async Task NoamBreakfast()
    {
        Task<Meal> toastTask = new Toast().Make();
        Task<Meal> milkTask = new Milk().Make();
        Task<Meal> pastryTask = new Pastry().Make();

        List<Task<Meal>> mealTasks = new List<Task<Meal>>();
        mealTasks.Add(toastTask);
        mealTasks.Add(milkTask);
        mealTasks.Add(pastryTask);

        Meal[] meals = await Task.WhenAll(mealTasks);
        foreach (Meal meal in meals)
        {
            Console.WriteLine(meal.Name + " on the plate");
        }

        Console.WriteLine("breakfast ready");
    }
}

class Meal
{
    public string Name { get; }
    public int PrepMs { get; }
    private bool isReady;

    public Meal(string name, int prepMs)
    {
        Name = name;
        PrepMs = prepMs;
        isReady = false;
    }

    public virtual async Task<Meal> Make()
    {
        Console.WriteLine(Name + ": start");
        await Task.Delay(PrepMs);
        Console.WriteLine(Name + ": done");
        isReady = true;
        return this;
    }
}

class Toast : Meal
{
    public Toast() : base("Toast", 3000) { }
}

class Milk : Meal
{
    public Milk() : base("Milk", 1000) { }
}

class Pastry : Meal
{
    public Pastry() : base("Pastry", 2000) { }
}
