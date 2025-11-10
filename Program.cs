using System;

public class Vehicle
{
    public int Speed { get; protected set; }

    public Vehicle(int speed = 0)
    {
        Speed = speed;
    }

    public virtual void Move()
    {
        Console.WriteLine($"Vehicle is moving at {Speed} km/h");
    }
}

public class Car : Vehicle
{
    public string Model { get; }

    public Car(string model, int speed = 0) : base(speed)
    {
        Model = model;
    }

    public override void Move()
    {
        Console.WriteLine($"Car Model {Model} is moving at {Speed} km/h");
    }

    public void Move(int newSpeed)
    {
        Speed = newSpeed;
        Console.WriteLine($"Car Model {Model} is moving at {Speed} km/h");
    }
}

public class Program
{
    public static void Main()
    {
        Car car1 = new Car("BMW");
        car1.Move();
        car1.Move(120);
    }
}
