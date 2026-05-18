public class Moto : Vehiculo
{
    public int Cilindrada { get; set; }
    public bool TieneMaletero { get; set; }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Cilindrada: {Cilindrada} cc");

        if (TieneMaletero == true)
        {
            Console.WriteLine("Tiene Maletero: Si");
        }
        else
        {
            Console.WriteLine("Tiene Maletero: No");
        }

        Console.WriteLine();
    }
}