using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea2
{
    internal class triangulo:figura
    {
        protected float B;
        protected float A;

        public triangulo(string nombre, float B, float A) : base(nombre)
        {
            this.B = B;
            this.A = A;
        }

        public override float obtenerArea()
        {
            return (B * A)/2;
        }

    }
}
