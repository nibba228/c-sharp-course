using Task2.Transmission;

namespace Task2;

public abstract class AutomaticCombustionCar : CombustionVehicleBase, IAutomatical
{
    protected override string TransmissionPhrase => "автоматической коробкой передач";
}
