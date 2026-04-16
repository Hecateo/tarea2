using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea2
{
    internal class circulo: figura
    {
        protected float R;
        protected float PI = 3.1416f;

        public circulo(string nombre,float R) : base(nombre)
        {
            this.R = R;
        }
        public override float obtenerArea()
        {
            return PI * R * R;
        }
    }
}
