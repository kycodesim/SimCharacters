class Sim
{
    public string Name {get; set; }
    public int Age {get; set; }
    public string HairColor {get; set; }
    public int Hunger {get; set; }
    public double Money{get; set; }
    
    public void BuyItem(double price)
    {
        Money -= price;
        Console.WriteLine($"Item purchased for ${price:F2}, net income for {Name} is now ${Money:F2}.");
    }
    public void SellItem(double price)
    {
        Money += price;
        Console.WriteLine($"Item sold for ${price:F2}, net income for {Name} is now ${Money:F2}.");
    }
    
    public void Eat()
    {
        Hunger = Math.Min(Hunger + 10, 100);
        Console.WriteLine($"{Name} eats and is {Hunger}% full.");
    }


    static void Main()
    {
        Sim mom = new Sim();
        mom.Name = "Martha";
        mom.Age = 42;
        mom.Hunger = 20;
        mom.HairColor = "Brown";
        mom.Money = 3049.64;

        Sim dad = new Sim();
        dad.Name = "Henry";
        dad.Age = 45;
        dad.Hunger = 80;
        dad.HairColor = "Brown";
        dad.Money = 1321.95;

        Sim son = new Sim();
        son.Name = "Ben";
        son.Age = 15;
        son.Hunger = 60;
        son.HairColor = "Brown";
        son.Money = 0;

        mom.Eat();
        son.Eat();
        dad.SellItem(450.32);
        mom.BuyItem(300.21);

    }
}