using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Motor_de_Batalla_PixelQuest
{
    internal class Guerrero : Personaje
    {
        public int FuerzaEscudo { get; set; }

        public override string Atacar()
        {
            return $"[Guerrero] {Nombre} blande su gran espada infligiendo daño físico pesado (Escudo: {FuerzaEscudo}).";
        }
    }
}
