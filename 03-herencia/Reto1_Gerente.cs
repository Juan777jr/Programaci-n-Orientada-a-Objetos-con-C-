class Empleado(string nombre, decimal salario)
{
    public string Nombre { get; } = nombre;
    public decimal Salario { get; } = salario;
}

sealed class Gerente(string nombre, decimal salario, decimal bono) : Empleado(nombre, salario)
{
    public decimal Bono { get; } = bono;

    public decimal Total() => Salario + Bono;
}