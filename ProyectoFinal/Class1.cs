using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class Class1
    {

        private int id;
        private string nombre;
        private string apellido;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public Class1()
        {
            id = 0;
            nombre = "";
            apellido = "";

        }

        public Class1(int id, string nombre, string apellido)
        { 
            this.id = id;
            this.nombre = nombre;
            this.apellido = apellido;
        }



    }
}
