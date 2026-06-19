using Motor_de_Batalla_PixelQuest;

internal class Program
{
    private static void Main(string[] args)
    {
        static void Main(string[] args)
        {
            List<Personaje> equipoHéroes = new List<Personaje>();

            equipoHéroes.Add(new Guerrero { Nombre = "Ragnar", FuerzaEscudo = 85 });
            equipoHéroes.Add(new Mago { Nombre = "Valeria", ElementoMagico = "Fuego" });
            equipoHéroes.Add(new Guerrero { Nombre = " ", FuerzaEscudo = 40 }); 

            Console.WriteLine("=== ⚔️ BITÁCORA DE BATALLA: TURNO DE COMBATE ⚔️ ===");
            Console.WriteLine();

            foreach (var heroe in equipoHéroes)
            {
                string mensajeDeBatalla = heroe.Atacar();
                Console.WriteLine(mensajeDeBatalla);
            }

            Console.ReadLine();
        }
    }
}