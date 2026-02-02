

namespace Homework15;

abstract class Carnivore
{
    public int Power { get; set; }
    public abstract void Eat(Herbivore herbivore);
}

class Lion : Carnivore
{

    public Lion()
    {
        Power = 80;
    }
    public override void Eat(Herbivore herbivore)
    {
        if (!herbivore.Life)
        {
            Console.WriteLine($"{herbivore.GetType().Name} dead.");
            return;
        }
        if (Power > herbivore.Weight)
        {
            Power += 10;
            herbivore.Life = false;
            Console.WriteLine($"Carnivore won! Power = {Power}");
        }
        else
        {
            Power -= 10;
            Console.WriteLine($"Carnivore did not win! Power = {Power}");
        }
    }
}

class Wolf : Carnivore
{
    public Wolf()
    {
        Power = 150;
    }
    public override void Eat(Herbivore herbivore)
    {
        if (!herbivore.Life)
        {
            Console.WriteLine($"{herbivore.GetType().Name} dead.");
            return;
        }

        Console.WriteLine($"{GetType().Name} hunts for {herbivore.GetType().Name}");

        if (Power > herbivore.Weight)
        {
            Power += 10;
            herbivore.Life = false;
            Console.WriteLine($"Carnivore won! Power = {Power}");
        }
        else
        {
            Power -= 10;
            Console.WriteLine($"Carnivore did not win! Power = {Power}");
        }
    }
}


abstract class Herbivore
{
    public int Weight { get; set; }

    public bool Life { get; set; } = true;

    public abstract void EatGrass();
}

internal class Wildebeest : Herbivore
{

    public Wildebeest()
    {
        Weight = 95;
    }
    public override void EatGrass()
    {
        Weight += 10;
        Console.WriteLine($"{GetType().Name} eat grass. Weight = {Weight}");
    }
}

class Bison : Herbivore
{
    public Bison()
    {
        Weight = 125;
    }
    public override void EatGrass()
    {
        Weight += 10;
        Console.WriteLine($"{GetType().Name} eat grass. Weight = {Weight}");
    }
}


abstract class Continent
{
    public abstract Herbivore CreateHerbivore();
    public abstract Carnivore CreateCarnivore();
}

class Africa: Continent
{
    public override Herbivore CreateHerbivore()
    {
        return new Wildebeest();
    }

    public override Carnivore CreateCarnivore()
    {
        return new Lion();
    }
}
class NorthAmerica : Continent
{
    public override Herbivore CreateHerbivore()
    {
        return new Bison();
    }

    public override Carnivore CreateCarnivore()
    {
        return new Wolf();
    }
}

class AnimalWorld
{
    private Herbivore herbivore;
    private Carnivore carnivore;

    public AnimalWorld(Continent continent)
    {
        herbivore = continent.CreateHerbivore();
        carnivore = continent.CreateCarnivore();

        Console.WriteLine("Animal  world created");
        Console.WriteLine($"Herbivore: {herbivore.GetType().Name}");
        Console.WriteLine($"Carnivore: {carnivore.GetType().Name}");
        Console.WriteLine();
    }
    public void MealsHerbivores()
    {
        Console.WriteLine("Feeding herbivores");
        herbivore.EatGrass();
        Console.WriteLine();
    }
    public void NutritionCarnivores()
    {
        Console.WriteLine("Carnivores hunting");
        carnivore.Eat(herbivore);
        Console.WriteLine();
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        Continent africa = new Africa();
        AnimalWorld world = new AnimalWorld(africa);

        world.MealsHerbivores();
        world.NutritionCarnivores();
    }
}
