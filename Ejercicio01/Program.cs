// Ejemplo de uso de clases y objetos

using System;

// Poo - clase Vehiculo
public class Vehiculo
{
    // Campos privados
    private string marca = "";
    private string modelo = "";
    private int anio;

    // Propiedades
    public string Marca
    {
        get => marca;
        set => marca = value;
    }

    public string Modelo
    {
        get => modelo;
        set => modelo = value;
    }

    public int Anio
    {
        get => anio;
        set
        {
            if (value > 1990 && value <= DateTime.Now.Year)
            {
                anio = value;
            }
            else
            {
                Console.WriteLine("Año no válido. Debe ser mayor a 1990 y menor o igual al año actual.");
            }
        }
    }

    // Constructor
    public Vehiculo(string marca, string modelo, int anio)
    {
        Marca = marca;
        Modelo = modelo;
        Anio = anio;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
    }
}

// Clase principal
class Program
{
    static void Main(string[] args)
    {
        Vehiculo miAuto = new Vehiculo("Toyota", "Corolla", 2020);
        miAuto.MostrarInformacion();
    }
}
