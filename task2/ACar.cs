namespace Task2;

public abstract class ACar : ICar
{
    protected abstract string BrandName { get; }

    protected virtual int Seats => 5;

    protected abstract string PowertrainSummary { get; }

    protected abstract string TransmissionPhrase { get; }

    protected virtual string InfotainmentSummary => "стандартная мультимедиа";

    public string GetDescription()
    {
        var seats = FormatSeatPhrase(Seats);
        return $"«{BrandName}: {PowertrainSummary} with {TransmissionPhrase}, {seats}, {InfotainmentSummary}»";
    }

    private static string FormatSeatPhrase(int count) =>
        count == 1 ? "1 местом" : $"{count} местами";
}
