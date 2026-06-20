using System;
using System.Collections.Generic;
using System.Text;

namespace Plantilla_Proyecto_Veterinaria.Veterinaria.Modelos
{
    public class Mascota
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public int Edad { get; set; }
        public string Propietario { get; set; }
        public double Peso { get; set; }

        public Mascota()
        {
        }

        public Mascota(string nombre, string tipo, int edad,
                       string propietario, double peso)
        {
            Nombre = nombre;
            Tipo = tipo;
            Edad = edad;
            Propietario = propietario;
            Peso = peso;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre} | Tipo: {Tipo} | Edad: {Edad} años | Propietario: {Propietario} | Peso: {Peso} kg";
        }
    }
}
