namespace ProyectoFinalP3
{
    partial class FormMenuPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnReportarProblemaFMP = new System.Windows.Forms.Button();
            this.btnSalirFMP = new System.Windows.Forms.Button();
            this.btnConsultaFMP = new System.Windows.Forms.Button();
            this.btnFichaMedicaFMP = new System.Windows.Forms.Button();
            this.btnMedicosFMP = new System.Windows.Forms.Button();
            this.btnPacientesFMP = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblFechaHora = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.btnReportarProblemaFMP);
            this.panel1.Controls.Add(this.btnSalirFMP);
            this.panel1.Controls.Add(this.btnConsultaFMP);
            this.panel1.Controls.Add(this.btnFichaMedicaFMP);
            this.panel1.Controls.Add(this.btnMedicosFMP);
            this.panel1.Controls.Add(this.btnPacientesFMP);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 561);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnReportarProblemaFMP
            // 
            this.btnReportarProblemaFMP.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnReportarProblemaFMP.Location = new System.Drawing.Point(0, 421);
            this.btnReportarProblemaFMP.Name = "btnReportarProblemaFMP";
            this.btnReportarProblemaFMP.Size = new System.Drawing.Size(200, 70);
            this.btnReportarProblemaFMP.TabIndex = 5;
            this.btnReportarProblemaFMP.Text = "Reportar un problema";
            this.btnReportarProblemaFMP.UseVisualStyleBackColor = true;
            this.btnReportarProblemaFMP.Click += new System.EventHandler(this.btnReportarProblemaFMP_Click);
            // 
            // btnSalirFMP
            // 
            this.btnSalirFMP.BackColor = System.Drawing.Color.MistyRose;
            this.btnSalirFMP.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSalirFMP.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnSalirFMP.Location = new System.Drawing.Point(0, 491);
            this.btnSalirFMP.Name = "btnSalirFMP";
            this.btnSalirFMP.Size = new System.Drawing.Size(200, 70);
            this.btnSalirFMP.TabIndex = 4;
            this.btnSalirFMP.Text = "Salir";
            this.btnSalirFMP.UseVisualStyleBackColor = false;
            this.btnSalirFMP.Click += new System.EventHandler(this.button5_Click);
            // 
            // btnConsultaFMP
            // 
            this.btnConsultaFMP.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnConsultaFMP.Location = new System.Drawing.Point(0, 210);
            this.btnConsultaFMP.Name = "btnConsultaFMP";
            this.btnConsultaFMP.Size = new System.Drawing.Size(200, 70);
            this.btnConsultaFMP.TabIndex = 3;
            this.btnConsultaFMP.Text = "Consulta";
            this.btnConsultaFMP.UseVisualStyleBackColor = true;
            this.btnConsultaFMP.Click += new System.EventHandler(this.btnConsultaFMP_Click);
            // 
            // btnFichaMedicaFMP
            // 
            this.btnFichaMedicaFMP.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFichaMedicaFMP.Location = new System.Drawing.Point(0, 140);
            this.btnFichaMedicaFMP.Name = "btnFichaMedicaFMP";
            this.btnFichaMedicaFMP.Size = new System.Drawing.Size(200, 70);
            this.btnFichaMedicaFMP.TabIndex = 2;
            this.btnFichaMedicaFMP.Text = "Ficha Médica";
            this.btnFichaMedicaFMP.UseVisualStyleBackColor = true;
            this.btnFichaMedicaFMP.Click += new System.EventHandler(this.btnFichaMedicaFMP_Click);
            // 
            // btnMedicosFMP
            // 
            this.btnMedicosFMP.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMedicosFMP.Location = new System.Drawing.Point(0, 70);
            this.btnMedicosFMP.Name = "btnMedicosFMP";
            this.btnMedicosFMP.Size = new System.Drawing.Size(200, 70);
            this.btnMedicosFMP.TabIndex = 1;
            this.btnMedicosFMP.Text = "Médicos";
            this.btnMedicosFMP.UseVisualStyleBackColor = true;
            this.btnMedicosFMP.Click += new System.EventHandler(this.btnMedicosFMP_Click);
            // 
            // btnPacientesFMP
            // 
            this.btnPacientesFMP.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPacientesFMP.Location = new System.Drawing.Point(0, 0);
            this.btnPacientesFMP.Name = "btnPacientesFMP";
            this.btnPacientesFMP.Size = new System.Drawing.Size(200, 70);
            this.btnPacientesFMP.TabIndex = 0;
            this.btnPacientesFMP.Text = "Pacientes";
            this.btnPacientesFMP.UseVisualStyleBackColor = true;
            this.btnPacientesFMP.Click += new System.EventHandler(this.btnPacientesFMP_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(360, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Rol:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblFechaHora);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(200, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(784, 561);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblFechaHora
            // 
            this.lblFechaHora.AutoSize = true;
            this.lblFechaHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaHora.Location = new System.Drawing.Point(10, 517);
            this.lblFechaHora.Name = "lblFechaHora";
            this.lblFechaHora.Size = new System.Drawing.Size(0, 31);
            this.lblFechaHora.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(348, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bienvenido \"USUARIO\"";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            // 
            // FormMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FormMenuPrincipal";
            this.Text = "FormMenuPrincipal";
            this.Load += new System.EventHandler(this.FormMenuPrincipal_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnReportarProblemaFMP;
        private System.Windows.Forms.Button btnSalirFMP;
        private System.Windows.Forms.Button btnConsultaFMP;
        private System.Windows.Forms.Button btnFichaMedicaFMP;
        private System.Windows.Forms.Button btnMedicosFMP;
        private System.Windows.Forms.Button btnPacientesFMP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblFechaHora;
    }
}