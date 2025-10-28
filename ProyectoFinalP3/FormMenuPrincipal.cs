using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinalP3
{
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private System.Windows.Forms.Timer timerHora;

        private void FormMenuPrincipal_Load(object sender, EventArgs e)
        {
            // Crear el Timer
            timerHora = new System.Windows.Forms.Timer();
            timerHora.Interval = 1000; // 1000 ms = 1 segundo
            timerHora.Tick += TimerHora_Tick; // Evento que se ejecuta cada segundo
            timerHora.Start(); // Iniciar el Timer
        }
        private void TimerHora_Tick(object sender, EventArgs e)
        {
            // Suponiendo que tenés un Label llamado lblFechaHora en panel2
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btnPacientesFMP_Click(object sender, EventArgs e)
        {
            FormPacientes formPacientes = new FormPacientes();
            formPacientes.Show();
            this.Hide();
        }

        private void btnMedicosFMP_Click(object sender, EventArgs e)
        {
            FormMedicos formMedicos = new FormMedicos();
            formMedicos.Show();
        }

        private void btnFichaMedicaFMP_Click(object sender, EventArgs e)
        {
            FormFichaMedica formFichaMedica = new FormFichaMedica();
            formFichaMedica.Show();
        }

        private void btnConsultaFMP_Click(object sender, EventArgs e)
        {
            FormConsulta formConsulta = new FormConsulta();
            formConsulta.Show();
        }

        private void btnReportarProblemaFMP_Click(object sender, EventArgs e)
        {
            FormReportarProblema formReportarProblema = new FormReportarProblema(); 
            formReportarProblema.Show();
        }
    }
}
