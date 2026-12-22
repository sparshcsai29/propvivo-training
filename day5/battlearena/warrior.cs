class warrior : character
{
    public warrior(string name) : base(name) { }
    public void Heavyslash() =>
        Console.WriteLine($"{Name} uses heavy slash!");
}