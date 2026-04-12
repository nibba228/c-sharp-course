using Task2.Powertrain;

namespace Task2;

public abstract class CombustionVehicleBase : ACar, IMechanical
{
    protected override string PowertrainSummary => "car with combustion engine";
}
