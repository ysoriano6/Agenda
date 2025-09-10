namespace Agenda
{
    public partial class Form1 : Form
    {
        int inicializaciones = 0;
        bool autoGuardar = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void guarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            inicializaciones++;
            if (inicializaciones > 6 && autoGuardar == true)
                MessageBox.Show("Si jala");
        }

        private void dataGridView1_CancelRowEdit(object sender, QuestionEventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
