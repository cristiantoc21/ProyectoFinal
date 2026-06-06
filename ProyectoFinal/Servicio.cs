using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class Servicio
    {
        private string nombregasolinera;
        private double preciolitro;
        private List<Bomba> bombas;
        private List<Abastecimiento> abastecimientos;

        public string Nombregasolinera { get => nombregasolinera; set => nombregasolinera = value; }
        public double Preciolitro { get => preciolitro; set => preciolitro = value; }
        internal List<Bomba> Bombas { get => bombas; set => bombas = value; }
        internal List<Abastecimiento> Abastecimientos { get => abastecimientos; set => abastecimientos = value; }


        public Servicio()
        {
            nombregasolinera = "";
            preciolitro = 0;

            bombas = new List<Bomba>();
            abastecimientos = new List<Abastecimiento>();
        }

        public Servicio(string nombregasolinera,double preciolitro)
        {
            this.nombregasolinera = nombregasolinera;
            this.preciolitro = preciolitro;
            this.bombas = new List<Bomba>();
            this.abastecimientos = new List<Abastecimiento>();
        }

        public void agregarboma(Bomba b)
        {
            bombas.Add(b);
        }
        public void agregarabastecimiento(Abastecimiento a)
        {
            abastecimientos.Add(a);
        }

    }
}
