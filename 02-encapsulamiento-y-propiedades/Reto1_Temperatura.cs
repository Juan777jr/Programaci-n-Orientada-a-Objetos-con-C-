class Temperatura
{
    private double celsius;

    public double Celsius
    {
        get => celsius;
        set
        {
            if (value < -273.15)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "La temperatura no puede ser menor al cero absoluto (-273.15 °C).");
            }

            celsius = value;
        }
    }

    public double Fahrenheit => Celsius * 9 / 5 + 32;
}