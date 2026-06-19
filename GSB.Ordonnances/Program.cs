using System;
using System.Windows.Forms;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Views;

namespace GSB.Ordonnances
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            new MedecinController().HasherMotsDePasseExistants();

            LoginForm login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new PatientListForm());
            }
        }
    }
}