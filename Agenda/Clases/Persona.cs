using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agenda.Clases
{
    internal class Persona
    {
        //Atributos
        public string nombre { get; set; }
        public string apPaterno { get; set; }
        public string apMaterno { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string correo { get; set; }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Constructores
        public Persona(string nombre, string apPaterno, string apMaterno, string direccion, string telefono, string correo)
        {
            this.nombre = nombre;
            this.apPaterno = apPaterno;
            this.apMaterno = apMaterno;
            this.direccion = direccion;
            this.telefono = telefono;
            this.correo = correo;
        }

        public Persona()
        {
            this.nombre = "";
            this.apPaterno = "";
            this.apMaterno = "";
            this.direccion = "";
            this.telefono = "";
            this.correo = "";
        }
    }
}
