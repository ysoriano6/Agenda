using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agenda.Clases
{
    internal class BaseDatosJson
    {
        //Atributos
        public List<Persona> personas { get; set; }
        public DateTime UltimaActualizacion { get; set; }
        public int TotalRegistros { get; set; }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Constructores
        public BaseDatosJson()//Constructor vacio
        {
            personas = new List<Persona>();
            UltimaActualizacion = DateTime.Now;
        }
        public BaseDatosJson(List<Persona> personas)//Constructor con parametros
        {
            this.personas = personas;
            UltimaActualizacion = DateTime.Now;
            TotalRegistros = personas.Count;
        }
    }
}
