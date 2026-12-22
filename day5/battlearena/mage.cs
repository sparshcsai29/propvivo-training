class mage : character {
    public mage(string name) : base(name) { }
    public void castfireball() =>
        Console.WriteLine($"{Name} casts fireball");
    public override void attack() =>
        Console.WriteLine($"{Name}swings sword!");
}