class character
{
    public string Name;


    public int health { get; private set; } = 100;

    public void takedamage(int damage)
    {
        if (damage <= 0) return;
        health -= damage;
    }

    public character(string name)
    {
        Name = name;
    }

    public virtual void attack() =>
       Console.WriteLine("${Name} attacks!");

    public void attack(int power) =>
        Console.WriteLine($"{Name}deals{power}dmg");




}