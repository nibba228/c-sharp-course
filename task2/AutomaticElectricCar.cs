using Task2.Transmission;

namespace Task2;

public abstract class AutomaticElectricCar : ElectricVehicleBase, IAutomatical
{
    protected override string TransmissionPhrase => "автоматической коробкой передач";
}
