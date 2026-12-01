Console.WriteLine("=== MODULO 0 ===");
var gatoM0 = new Mascota("Misu", 3);
gatoM0.Presentarse();
Console.WriteLine(new Saludo().Decir("Ana"));

Console.WriteLine("\n=== MODULO 1 ===");
var l1M1 = new Libro("Cien años de soledad", "García Márquez");
var l2M1 = new Libro("El coronel no tiene quien le escriba");
l1M1.Prestar();
Console.WriteLine(l1M1.Descripcion());
Console.WriteLine(l2M1.Descripcion());

var rM1 = new Rectangulo(3, 4);
Console.WriteLine(rM1.Area());
Console.WriteLine(rM1.Perimetro());

var aM1 = new Punto(1, 2);
var bM1 = aM1;
var cM1 = aM1.Clonar();
aM1.X = 99;
Console.WriteLine($"{bM1.X} {cM1.X}");

Console.WriteLine("\n=== MODULO 2 ===");
var cuentaM2 = new CuentaBancaria { Titular = "  Laura Gómez  " };
cuentaM2.Depositar(500_000m);
bool okM2 = cuentaM2.Retirar(700_000m);
Console.WriteLine($"{cuentaM2.Titular}|{cuentaM2.Saldo}|{okM2}");
cuentaM2.Retirar(200_000m);
Console.WriteLine(cuentaM2.Saldo);

var tM2 = new Temperatura { Celsius = 100 };
Console.WriteLine(tM2.Fahrenheit);

var uM2 = new Usuario { Email = "a@b.co" };
Console.WriteLine($"{uM2.Email} {uM2.Rol}");

Console.WriteLine("\n=== MODULO 3 ===");
Console.WriteLine(new Auto("ABC123", 4).Detalle());
Console.WriteLine(new Moto("XYZ987").Detalle());

var gM3 = new Gerente("Ana", 5_000_000m, 800_000m);
Console.WriteLine($"{gM3.Nombre}: {gM3.Total()}");

var pM3 = new Perro("Rex", "Labrador");
Console.WriteLine($"{pM3.Nombre} ({pM3.Raza})");

Console.WriteLine("\n=== MODULO 4 ===");
List<Figura> figuras = [new Figura(), new RectanguloFigura(2, 3), new Triangulo(4, 5)];
foreach (var f in figuras)
{
    Console.WriteLine($"{f.Nombre()}: {f.Area()}");
}

static string Describir(object? o) => o switch
{
    int n => $"entero {n}",
    string s => $"texto {s}",
    null => "nada",
    _ => "otro"
};

Console.WriteLine(Describir(42));
Console.WriteLine(Describir("hola"));
Console.WriteLine(Describir(null));
Console.WriteLine(Describir(3.5));

Console.WriteLine(new Producto("Café", 4500));

Console.WriteLine("\n=== MODULO 5 ===");
Notificador[] canales = [new Email("ana@mail.com"), new Sms("3001234567")];
foreach (var c in canales)
{
    c.Notificar("Tu pedido salió");
}

IDescontable item = new Camiseta(50_000m);
Console.WriteLine(item.PrecioConDescuento(20)); 

var r = new Robot();
r.Mover();
r.Hablar();

Console.WriteLine("\n=== MODULO 6 ===");
var carrito = new Carrito();
carrito.Agregar("Café", 4500m);
carrito.Agregar("Pan", 2500m);
Console.WriteLine($"{carrito.Items.Count} ítems, total {carrito.Total}");

new Servicio(new ConsoleLogger()).Ejecutar();