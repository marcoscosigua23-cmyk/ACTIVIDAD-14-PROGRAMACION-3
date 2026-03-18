using System;
using System.Security.Cryptography.X509Certificates;


List<ESTUDIANTES> estudiantes = new List<ESTUDIANTES>();
Console.WriteLine("CUANTOS ESTUDIANTES DESEA INGRESAR");
int n = int.Parse(Console.ReadLine());
for (int i = 0; i < n; i++)
{
    ESTUDIANTES E = new ESTUDIANTES();
    Console.WriteLine($"\nESTUDIANTE NO.{1 + i}");
    Console.WriteLine("NOMBRE DEL ESTUDIANTE:_"); E.NOMBRE = Console.ReadLine();
    Console.WriteLine("NOTA 1:_"); E.nota1 = double.Parse(Console.ReadLine());
    Console.WriteLine("NOTA 2:_"); E.nota2 = double.Parse(Console.ReadLine());
    Console.WriteLine("NOTA 3:_"); E.nota3 = double.Parse(Console.ReadLine());
    estudiantes.Add(E);
}

double sumapromedio = 0;
    ESTUDIANTES mejor = estudiantes[0];
Console.WriteLine("\n---LISTADO DE ESTUDIANTES---");
foreach (ESTUDIANTES e in estudiantes)
{
    e.mostrarinformacion();
    sumapromedio += e.CALCULAR_PROMEDIO();
    if (e.CALCULAR_PROMEDIO() > mejor.CALCULAR_PROMEDIO()) { mejor = e; }
}
Console.WriteLine();
Console.WriteLine("-----MEJOR ESTUDIANTE:------");
mejor.mostrarinformacion();
class ESTUDIANTES
{     public string NOMBRE;
    public double nota1;
    public double nota2;
    public double nota3;
    
    public double CALCULAR_PROMEDIO()
    {
        return (nota1 + nota2 + nota3) / 3;
    }
    public string  estadoestudiante()
    {
       
        if (CALCULAR_PROMEDIO() >= 60)
        {
            return "APROBADO";
        }
        else
        {
            return "REPROBADO";
        }
    }
    public void mostrarinformacion()
    {
        Console.WriteLine( $"NOMBRE: {NOMBRE}|PROMEDIO: {CALCULAR_PROMEDIO():F2}|ESTADO: {estadoestudiante()}");
    }
}