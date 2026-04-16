using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea2
{
    internal class figura
    {
        protected string nombre;

        public string Nombre {  get { return nombre; } }

        public figura(string nombre)
        {
            this.nombre = nombre;
        }

        public virtual float obtenerArea()
        {
            return 0;
        }
    }
}
