class dragon : character, iflyable
{
    public dragon(string name) : base(name) { }
    public override void attack() =>
        Console.WriteLine("${Name} breathes fire!");  
    public void fly()=>
        Console.WriteLine($"{Name} takes flight!");
}