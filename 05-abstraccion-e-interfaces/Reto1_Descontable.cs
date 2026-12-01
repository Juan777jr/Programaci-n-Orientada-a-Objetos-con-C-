interface IDescontable
{
    decimal Precio { get; }
    decimal PrecioConDescuento(decimal pct) => Precio - Precio * pct / 100;
}

class Camiseta(decimal precio) : IDescontable
{
    public decimal Precio { get; } = precio;
}