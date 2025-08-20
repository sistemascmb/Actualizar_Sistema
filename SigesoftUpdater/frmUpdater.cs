using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoadingClass
{
    public partial class frmUpdater : Form
    {

        #region Variables GLobales
        private string _rutaPc;
        private string _rutaActualizacion;
        private string _exe;
        private Process[] _procesos;
        #endregion

        public frmUpdater()
        {
            InitializeComponent();
        }

        private void frmUpdater_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(3000);//Esperar que se cierre el proceso waClinika
            VerificadorwaClinikaCerrado();//Verificar que este cerrado waClinika
            ActualizadorSistema();//Actualizar waClinika
            MessageBox.Show("Actualizado Satisfactoriamente.", @"¡INFO!");
            this.Close();

            #region Ejecutar Sistema

            Process.Start(_rutaPc + "waClinika.exe");

            #endregion
        }

        private void VerificadorwaClinikaCerrado()
        {
            _exe = "waClinika";
            do
            {
                _procesos = Process.GetProcessesByName(_exe);
                if (_procesos.Length > 0)
                {
                    foreach (var proc in _procesos)
                    {
                        MessageBox.Show("Asegúrese que el proceso: " + _exe + " esté cerrado. \nLuego, haga click en ''Aceptar''.", @"¡ERROR!");
                    }
                }

            } while (_procesos.Length > 0);
        }

        private void ActualizadorSistema()
        {
            _rutaActualizacion = Utils.GetApplicationConfigValue("rutaActualizacion");
            _rutaPc = Utils.GetApplicationConfigValue("rutaPC");
            try
            {
                DirectoryInfo di = new DirectoryInfo(_rutaActualizacion);
                string message = "Actualizando Sistema...";
                using (new LoadingClass.PleaseWait(this.Location, message))
                {
                    foreach (var fi in di.GetFiles())
                    {
                        File.Copy(_rutaActualizacion + fi.Name, _rutaPc + fi.Name, true);
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), @"¡ERROR!");
                throw;
            }
        }

    }
}
