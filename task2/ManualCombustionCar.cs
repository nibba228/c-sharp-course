using Task2.Transmission;

namespace Task2;

public abstract class ManualCombustionCar : CombustionVehicleBase, Transmission.IMechanical
{
    protected override string TransmissionPhrase => "механической коробкой передач";
}
