using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Motor_de_Batalla_PixelQuest
{
    internal class Personaje
    {
        private string _nombre;
        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _nombre = "Héroe Misterioso";
                }
                else
                {
                    _nombre = value;
                }
            }
        }

        public virtual string Atacar()
        {
            return $"{Nombre} realiza un ataque básico.";
        }
    }
}
