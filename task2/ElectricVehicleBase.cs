using Task2.Powertrain;

namespace Task2;

public abstract class ElectricVehicleBase : ACar, IElectric
{
    protected override string PowertrainSummary => "electrical car";
}
