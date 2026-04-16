using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea2
{
    internal class rectangulo : figura
    {
        protected float B;
        protected float A;

        public rectangulo(string nombre,float B, float A): base(nombre) 
        {
            this.B = B;
            this.A = A;
        }
        public override float obtenerArea()
        {
            return B * A;
        }
    }
}
