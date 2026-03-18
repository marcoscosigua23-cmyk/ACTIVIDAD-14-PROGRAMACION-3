using System;
List<Empleado> empleados = new List<Empleado>();
Console.WriteLine("CUANTOS EMPLEADOS DESEA INGRESAR");
int n = int.Parse(Console.ReadLine());
for (int i = 0; i < n; i++)
{
    Empleado E = new Empleado();
    Console.WriteLine($"\nEMPLEADO NO.{1 + i}");
    Console.WriteLine("NOMBRE DEL EMPLEADO:_"); E.nombre = Console.ReadLine();
    Console.WriteLine("PUESTO:_"); E.puesto =Console.ReadLine();
    Console.WriteLine("SALARIO MENSUAL:_"); E.salariomensual = int.Parse(Console.ReadLine());
    empleados.Add(E);
}

Console.WriteLine("\n---LISTADO DE EMPLEADOS---");
foreach (Empleado e in empleados)
{
    e.mostrarinformacion();
}

class Empleado 
{
    public string nombre;
    public string puesto;
    public int salariomensual;
    public double salarioanual()
    {
        return salariomensual * 12 ;
    }
    public double bonificacion()
    {
        if (salariomensual < 3000)
        {
            return salariomensual * 0.05;
        }
        else if (salariomensual <= 5000)
        {
            return salariomensual * 0.1;
        }
        else return salariomensual * 0.15;
    }
    public string niveldesalario()
    {
        if (salariomensual < 3000)
        {
            return "SALARIO BAJO";
        }
        else if (salariomensual <= 5000)
        {
            return "SALARIO MEDIO";
        }
        else return "SALARIO ALTO";
    }
    public void mostrarinformacion()
    {
        Console.WriteLine($"EMPLEADO: {nombre}|PUESTO {puesto}|: SALARIO MENSUAL: Q{salariomensual:F2}|SALARIO ANUAL: Q{salarioanual():F2}|BONO:Q{bonificacion()}|NIVEL: {niveldesalario()}");
    }
}