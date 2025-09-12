using Agenda.Clases;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.Xml;
using System.Xml.Serialization;
using Formatting = Newtonsoft.Json.Formatting;

namespace Agenda
{
    public partial class Form1 : Form
    {
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Parametros necesarios para iniciar la aplicacion
        int inicializaciones = 0;
        bool autoGuardar = false;
        string archivoJson = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "informacion.json");

        public Form1()
        {
            InitializeComponent();
            string json = File.ReadAllText(archivoJson);
            var registros = JsonConvert.DeserializeObject<BaseDatosJson>(json);
            cargarRegistros(registros);
            autoGuardar = true;
            toolStripStatusLabel4.Text = "No. registros: " + registros.TotalRegistros + "  Ultima modificacion: " + registros.UltimaActualizacion;

        }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void guarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var BaseDatos = CargarDatos();
            GuardarJson(BaseDatos);
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            inicializaciones++;
            if (autoGuardar == true && inicializaciones > 6)
                try
                {
                    var BaseDatos = CargarDatos();
                    GuardarJson(BaseDatos);
                    toolStripStatusLabel3.Text = "Autoguardado exitoso: " + DateTime.Now.ToString();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    toolStripStatusLabel3.Text = "Autoguardado fallido: " + DateTime.Now.ToString();
                }
        }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void sIToolStripMenuItem_Click(object sender, EventArgs e)//Autoguardado activado
        {
            autoGuardar = true;
            toolStripSplitBtnAutoguardado.Image = Properties.Resources.checkMarkTrue;
        }

        private void noToolStripMenuItem_Click(object sender, EventArgs e)//Autoguardado desactivado
        {
            autoGuardar = false;
            toolStripSplitBtnAutoguardado.Image = Properties.Resources.WhatsApp_Image_2025_09_10_at_11_30_15_AM;
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Cargar datos de un archivo Json
        private BaseDatosJson CargarDatos()
        {
            var registros = new BaseDatosJson();
            foreach (DataGridViewRow fila in dgvDatos.Rows)
            {
                if (fila.IsNewRow) continue;
                var persona = new Persona();
                {
                    persona.nombre = fila.Cells[0].Value?.ToString() ?? string.Empty;
                    persona.apPaterno = fila.Cells[1].Value?.ToString() ?? string.Empty;
                    persona.apMaterno = fila.Cells[2].Value?.ToString() ?? string.Empty;
                    persona.direccion = fila.Cells[3].Value?.ToString() ?? string.Empty;
                    persona.telefono = fila.Cells[4].Value?.ToString() ?? string.Empty;
                    persona.correo = fila.Cells[5].Value?.ToString() ?? string.Empty;
                }
                registros.personas.Add(persona);
            }
            registros.TotalRegistros = registros.personas.Count;
            return registros;
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Guarda la tabla en un archivo .Json
        private void GuardarJson(BaseDatosJson lista)//Guardar
        {
            var Caracteristicas = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                NullValueHandling = NullValueHandling.Ignore,
            };
            String json = JsonConvert.SerializeObject(lista, Caracteristicas);
            File.WriteAllText(archivoJson, json);
            toolStripStatusLabel4.Text = "No. registros: " + lista.TotalRegistros + "  Ultima modificacion: " + lista.UltimaActualizacion;

        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void cargarRegistros(BaseDatosJson registros)
        {
            dgvDatos.Rows.Clear();
            foreach (var persona in registros.personas)
            {
                dgvDatos.Rows.Add(persona.nombre, persona.apPaterno, persona.apMaterno, persona.direccion, persona.telefono, persona.correo);
                
            }
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Funcion para guardar una copia del archivo en una ruta especifica
        private void GuardarJsonEn(BaseDatosJson lista)
        {
            if (sfdBDJson.ShowDialog() == DialogResult.OK)
            {
                var Caracteristicas = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                    NullValueHandling = NullValueHandling.Ignore,
                };
                String json = JsonConvert.SerializeObject(lista, Caracteristicas);
                File.WriteAllText(sfdBDJson.FileName, json);
            }
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Funcion para guardar (solo util si esta desactivado el guardado automatico)
        private void guardarCopiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var BaseDatos = CargarDatos();
            GuardarJsonEn(BaseDatos);
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Boton para borrar toda la agenda
        private void borrarAgendaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de borrar toda la agenda? \nLos cambios no son reversibles",
                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                dgvDatos.Rows.Clear();
                var BaseDatos = CargarDatos();
                GuardarJson(BaseDatos);
                toolStripStatusLabel3.Text = "Autoguardado exitoso: " + DateTime.Now.ToString();
            }
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void dataGridView1_CancelRowEdit(object sender, QuestionEventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }
        private void timer_Tick(object sender, EventArgs e)
        {
        }

        
    }
}
