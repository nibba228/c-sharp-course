namespace Task2;

public static class CarFactory
{
    public static ICar Create(CarType type) => type switch
    {
        CarType.Tesla => new TeslaCar(),
        CarType.BMW => new BmwCar(),
        CarType.Mercedes => new MercedesCar(),
        CarType.Toyota => new ToyotaCar(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, message: null),
    };
}
