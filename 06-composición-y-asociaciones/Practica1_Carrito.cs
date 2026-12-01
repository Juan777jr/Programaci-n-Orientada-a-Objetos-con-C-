record Item(string Nombre, decimal Precio);

class Carrito
{
    private readonly List<Item> items = [];

    public IReadOnlyList<Item> Items => items;

    public void Agregar(string nombre, decimal precio)
    {
        items.Add(new Item(nombre, precio));
    }

    public decimal Total => items.Sum(i => i.Precio);
}