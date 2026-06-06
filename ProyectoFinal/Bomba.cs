
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class Bomba
    {

        private int numero;
        private string nombre;
        private int usos;
        private double porcentajedellenado;

        public int Numero { get => numero; set => numero = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int Usos { get => usos; set => usos = value; }
        public double Porcentajedellenado { get => porcentajedellenado; set => porcentajedellenado = value; }

        public Bomba()
        {
        }

        public Bomba(int numero, string nombre)
        {
            this.numero = numero;
            this.nombre = nombre;
            this.usos++;
            this.porcentajedellenado = 3;
        }
        public void actualizarporcentajellenado(double porcentaje)
        {
            this.porcentajedellenado = this.porcentajedellenado-porcentaje;
        }
        public void uso()
        {
            this.usos++;
        }
    }
}
