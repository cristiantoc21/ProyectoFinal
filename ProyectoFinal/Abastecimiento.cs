using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class Abastecimiento
    {
        
        private Class1 persona;
        private DateTime fecha;
        private double gastado;
        private double litros;
        private double preciolitro;
        private string tipo;
        private int bomba;//1 bomba 1, 2 bomba 2

        public Abastecimiento()
        {
            persona= null;
            fecha = DateTime.Now;
            gastado = 0;
            litros = 0;
            preciolitro = 0;
            tipo = "";
            bomba = 0;
            
        }

        public Abastecimiento(Class1 persona,double gastado,double litros,double preciolitro,string tipo ,int bomba)
        {
            this.persona= persona;
            this.fecha = DateTime.Now;
            this.gastado = gastado;
            this.litros = litros;
            this.preciolitro = preciolitro;
            this.tipo = tipo;
            this.bomba= bomba;
        }
        public Class1 Persona{ get => persona; set => persona= value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public double Gastado { get => gastado; set => gastado = value; }
        public double Litros { get => litros; set => litros = value; }
        public double Preciolitro { get => preciolitro; set => preciolitro = value; }
        public string Tipo { get => tipo; set => tipo = value; }
        public int Bomba { get => bomba; set => bomba = value; }
    }
}
