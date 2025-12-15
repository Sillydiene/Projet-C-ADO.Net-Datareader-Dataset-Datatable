using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetRemaxPartie2_Silly
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void agentsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void agentsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmGestionAgent ga = new frmGestionAgent();
            ga.ShowDialog();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdmin admin = new frmAdmin();
            admin.ShowDialog();
        }

        private void maisonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmToutLesMaison maison = new frmToutLesMaison();
            maison.ShowDialog();
        }

        private void acheteurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClient clientAcheteur = new frmClient();
            clientAcheteur.ShowDialog();
        }

        private void agentsToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void propreClientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClient clientAcheteur = new frmClient();
            clientAcheteur.ShowDialog();
        }

        private void clientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmToutLesClients clients = new frmToutLesClients();
            clients.ShowDialog();
        }

        private void btnConnexionUtilisateur_Click(object sender, EventArgs e)
        {
            frmUtilisateur uti = new frmUtilisateur();
            uti.ShowDialog();
        }

        private void propreMaisonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMaison m = new frmMaison();
            m.ShowDialog();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            demarrerToolStripMenuItem.Enabled = false;
            agentsToolStripMenuItem2.Enabled = false;

            txtPassword.UseSystemPasswordChar = true;

            
        }
        

        private void btnConnexionAdmin_Click(object sender, EventArgs e)
        {
            string idadmin = txtId.Text.Trim();
            string pwd = txtPassword.Text.Trim();

            if (idadmin == "" || pwd == "")
            {
                MessageBox.Show("Veuillez entrer ID et Password.");
                return;
            }
            SqlConnection mycon = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False");

            

            string sql = "Select * FROM Admin where ID = @idadmin and Password = @pwd" ;
            mycon.Open();

            SqlCommand cmd = new SqlCommand(sql, mycon);
            cmd.Parameters.AddWithValue("@idadmin", idadmin);
            cmd.Parameters.AddWithValue("@pwd", pwd);
           

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read()) 
            {
                demarrerToolStripMenuItem.Enabled = true;
                agentsToolStripMenuItem2.Enabled = true;

                MessageBox.Show("Connexion réussie ");

                txtId.Clear();
                txtPassword.Clear();
                txtId.Focus();
            }
            else
            {
                demarrerToolStripMenuItem.Enabled = false;
                agentsToolStripMenuItem2.Enabled = false;

                MessageBox.Show("ID ou mot de passe incorrect ");
                txtPassword.SelectAll();
                txtPassword.Focus();
            }

            dr.Close();
            mycon.Close();
        }
        // ID : silly2001
        //Password = sillydiene2001
    }
}

