
character hero1 = new character("arjun");
hero1.takedamage(20);
Console.WriteLine(hero1.health);
character hero2 = new character("maya");

Console.WriteLine($"{hero1.Name} - HP: {hero1.health}");
Console.WriteLine($"{hero2.Name} - HP: {hero2.health}");

Console.WriteLine($"{hero1.Name} joined! HP: {hero1.health}");

warrior w = new("thor");
mage m = new("marlin");
w.Heavyslash();
m.castfireball();

List<character> squad = new();
{
    new warrior("thor");
    new mage("marlin");
    new warrior("smaug");
}