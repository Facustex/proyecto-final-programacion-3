namespace ProyectoFinalP3
{
    partial class FormPacientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnReportarProblemaFP = new System.Windows.Forms.Button();
            this.btnSalirFP = new System.Windows.Forms.Button();
            this.btnMenuPrincipalFP = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.btnReportarProblemaFP);
            this.panel1.Controls.Add(this.btnSalirFP);
            this.panel1.Controls.Add(this.btnMenuPrincipalFP);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 561);
            this.panel1.TabIndex = 2;
            // 
            // btnReportarProblemaFP
            // 
            this.btnReportarProblemaFP.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnReportarProblemaFP.Location = new System.Drawing.Point(0, 421);
            this.btnReportarProblemaFP.Name = "btnReportarProblemaFP";
            this.btnReportarProblemaFP.Size = new System.Drawing.Size(200, 70);
            this.btnReportarProblemaFP.TabIndex = 5;
            this.btnReportarProblemaFP.Text = "Reportar un problema";
            this.btnReportarProblemaFP.UseVisualStyleBackColor = true;
            // 
            // btnSalirFP
            // 
            this.btnSalirFP.BackColor = System.Drawing.Color.MistyRose;
            this.btnSalirFP.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSalirFP.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnSalirFP.Location = new System.Drawing.Point(0, 491);
            this.btnSalirFP.Name = "btnSalirFP";
            this.btnSalirFP.Size = new System.Drawing.Size(200, 70);
            this.btnSalirFP.TabIndex = 4;
            this.btnSalirFP.Text = "Salir";
            this.btnSalirFP.UseVisualStyleBackColor = false;
            this.btnSalirFP.Click += new System.EventHandler(this.btnSalirFP_Click);
            // 
            // btnMenuPrincipalFP
            // 
            this.btnMenuPrincipalFP.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuPrincipalFP.Location = new System.Drawing.Point(0, 0);
            this.btnMenuPrincipalFP.Name = "btnMenuPrincipalFP";
            this.btnMenuPrincipalFP.Size = new System.Drawing.Size(200, 70);
            this.btnMenuPrincipalFP.TabIndex = 0;
            this.btnMenuPrincipalFP.Text = "Menú Principal";
            this.btnMenuPrincipalFP.UseVisualStyleBackColor = true;
            this.btnMenuPrincipalFP.Click += new System.EventHandler(this.btnMenuPrincipalFP_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridView1.Location = new System.Drawing.Point(200, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(784, 455);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(200, 461);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(784, 100);
            this.panel2.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Left;
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(260, 100);
            this.button1.TabIndex = 1;
            this.button1.Text = "Agregar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Dock = System.Windows.Forms.DockStyle.Left;
            this.button2.Location = new System.Drawing.Point(260, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(264, 100);
            this.button2.TabIndex = 2;
            this.button2.Text = "Modificar";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Dock = System.Windows.Forms.DockStyle.Right;
            this.button3.Location = new System.Drawing.Point(524, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(260, 100);
            this.button3.TabIndex = 3;
            this.button3.Text = "Eliminar";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // FormPacientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "FormPacientes";
            this.Text = "FormPacientes";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnReportarProblemaFP;
        private System.Windows.Forms.Button btnSalirFP;
        private System.Windows.Forms.Button btnMenuPrincipalFP;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}