namespace Agenda
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvDatos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            guarToolStripMenuItem = new ToolStripMenuItem();
            guardarCopiaToolStripMenuItem = new ToolStripMenuItem();
            borrarAgendaToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripSplitBtnAutoguardado = new ToolStripSplitButton();
            noToolStripMenuItem = new ToolStripMenuItem();
            sIToolStripMenuItem = new ToolStripMenuItem();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            sfdBDJson = new SaveFileDialog();
            ofdBDJson = new OpenFileDialog();
            toolStripStatusLabel4 = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column6, Column4, Column5 });
            dgvDatos.Dock = DockStyle.Fill;
            dgvDatos.Location = new Point(0, 24);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(893, 426);
            dgvDatos.TabIndex = 0;
            dgvDatos.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // Column1
            // 
            Column1.HeaderText = "Nombre";
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "Ap. Paterno";
            Column2.Name = "Column2";
            Column2.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "Ap. Materno";
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // Column6
            // 
            Column6.HeaderText = "Direccion";
            Column6.Name = "Column6";
            Column6.Width = 150;
            // 
            // Column4
            // 
            Column4.HeaderText = "Telefono";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Correo";
            Column5.Name = "Column5";
            Column5.Width = 150;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(893, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { guarToolStripMenuItem, guardarCopiaToolStripMenuItem, borrarAgendaToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "&Archivo";
            // 
            // guarToolStripMenuItem
            // 
            guarToolStripMenuItem.Name = "guarToolStripMenuItem";
            guarToolStripMenuItem.Size = new Size(180, 22);
            guarToolStripMenuItem.Text = "&Guardar";
            guarToolStripMenuItem.Click += guarToolStripMenuItem_Click;
            // 
            // guardarCopiaToolStripMenuItem
            // 
            guardarCopiaToolStripMenuItem.Name = "guardarCopiaToolStripMenuItem";
            guardarCopiaToolStripMenuItem.Size = new Size(180, 22);
            guardarCopiaToolStripMenuItem.Text = "G&uardar copia";
            guardarCopiaToolStripMenuItem.Click += guardarCopiaToolStripMenuItem_Click;
            // 
            // borrarAgendaToolStripMenuItem
            // 
            borrarAgendaToolStripMenuItem.Name = "borrarAgendaToolStripMenuItem";
            borrarAgendaToolStripMenuItem.Size = new Size(180, 22);
            borrarAgendaToolStripMenuItem.Text = "&Borrar agenda";
            borrarAgendaToolStripMenuItem.Click += borrarAgendaToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripSplitBtnAutoguardado, toolStripStatusLabel3, toolStripStatusLabel4 });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(893, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 17);
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(84, 17);
            toolStripStatusLabel2.Text = "Autoguardado";
            // 
            // toolStripSplitBtnAutoguardado
            // 
            toolStripSplitBtnAutoguardado.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripSplitBtnAutoguardado.DropDownItems.AddRange(new ToolStripItem[] { noToolStripMenuItem, sIToolStripMenuItem });
            toolStripSplitBtnAutoguardado.Image = Properties.Resources.checkMarkTrue;
            toolStripSplitBtnAutoguardado.ImageTransparentColor = Color.MediumAquamarine;
            toolStripSplitBtnAutoguardado.Name = "toolStripSplitBtnAutoguardado";
            toolStripSplitBtnAutoguardado.Size = new Size(32, 20);
            toolStripSplitBtnAutoguardado.Text = "toolStripSplitButton1";
            // 
            // noToolStripMenuItem
            // 
            noToolStripMenuItem.Name = "noToolStripMenuItem";
            noToolStripMenuItem.Size = new Size(90, 22);
            noToolStripMenuItem.Text = "No";
            noToolStripMenuItem.Click += noToolStripMenuItem_Click;
            // 
            // sIToolStripMenuItem
            // 
            sIToolStripMenuItem.Name = "sIToolStripMenuItem";
            sIToolStripMenuItem.Size = new Size(90, 22);
            sIToolStripMenuItem.Text = "Si";
            sIToolStripMenuItem.Click += sIToolStripMenuItem_Click;
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(124, 17);
            toolStripStatusLabel3.Text = "Autoguardado exitoso";
            // 
            // ofdBDJson
            // 
            ofdBDJson.FileName = "ofdBDJson";
            // 
            // toolStripStatusLabel4
            // 
            toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            toolStripStatusLabel4.Size = new Size(10, 17);
            toolStripStatusLabel4.Text = ".";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(893, 450);
            Controls.Add(statusStrip1);
            Controls.Add(dgvDatos);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDatos;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem guarToolStripMenuItem;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripSplitButton toolStripSplitBtnAutoguardado;
        private ToolStripMenuItem noToolStripMenuItem;
        private ToolStripMenuItem sIToolStripMenuItem;
        private SaveFileDialog sfdBDJson;
        private OpenFileDialog ofdBDJson;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripMenuItem guardarCopiaToolStripMenuItem;
        private ToolStripMenuItem borrarAgendaToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel4;
    }
}
