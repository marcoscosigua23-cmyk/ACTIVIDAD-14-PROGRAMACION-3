using System;
using System.ComponentModel;
List<venta> ventas = new List<venta>();
Console.WriteLine("CUANTAS VENTAS DESEA INGRESAR");
int n = int.Parse(Console.ReadLine());
for (int i = 0; i < n; i++)
{
    venta v = new venta();
    Console.WriteLine($"\nVENTA NO.{1 + i}");
    Console.WriteLine("NOMBRE DEL PRODUCTO:_"); v.producto = Console.ReadLine();
    Console.WriteLine("PRECIO:_"); v.precio = double.Parse(Console.ReadLine());
    Console.WriteLine("CANTIDAD:_"); v.cantidad = int.Parse(Console.ReadLine());
    ventas.Add(v);
}

double totalventas = 0;
Console.WriteLine("\n---LISTADO DE VENTAS---");
foreach (var v in ventas)
{
    v.mostrarinformacion();
    totalventas += v.valortotal();
}
Console.WriteLine($"\n TOTAL DE VENTAS: Q{totalventas:F2}");




class venta
{
    public string producto;
    public double precio;
    public int cantidad;

    public double calcularsubtotal()
    {
        return precio * cantidad;
    }

    public double Descuento()
    {
        if (calcularsubtotal() >= 500)
        {
            return calcularsubtotal() * 0.10;
        }
        else if (calcularsubtotal() >= 200)
        {
            return calcularsubtotal() * 0.05;
        }
        else return 0;
    }
    public double valortotal()
    {
        return calcularsubtotal() - Descuento();
    }
    public void mostrarinformacion()
    {
        Console.WriteLine($"PRODUCTO: {producto}|PRECIO: Q{precio:F2}|CANTIDAD: {cantidad}|SUBTOTAL: Q{calcularsubtotal():F2}|DESCUENTO: Q{Descuento():F2}|TOTAL A PAGAR: Q{valortotal():F2}");
    }
}