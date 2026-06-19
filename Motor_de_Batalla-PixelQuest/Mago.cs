using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Motor_de_Batalla_PixelQuest
{
    internal class Mago : Personaje
    {
        public string ElementoMagico { get; set; }

        public override string Atacar()
        {
            return $"[Mago] {Nombre} lanza un poderoso hechizo de {ElementoMagico} desde la retaguardia.";
        }
    }
}
