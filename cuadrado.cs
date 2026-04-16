using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea2
{
    internal class cuadrado: rectangulo
    {
        protected float L;

        public cuadrado(string nombre, float L) : base(nombre,L,L)
        {
            this.L = L;
        }

        public override float obtenerArea()
        {
            return L * L;
        }
    }
}
