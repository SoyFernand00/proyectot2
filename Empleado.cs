using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    internal class Empleado
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public int antiguedad { get; set; }

        public Empleado(int codigo, string nombre, int antiguedad)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.antiguedad = antiguedad;
        }

        public override string? ToString()
        {
            return $"{codigo} {nombre} {antiguedad}";
        }
    }

}
