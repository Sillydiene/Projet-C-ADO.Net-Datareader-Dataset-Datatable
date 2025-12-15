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
    public partial class frmAdmin : Form
    {
        //declaration des variables globales 
        DataTable tabAdmin;
        int indexcourant;
        string mode = "";
        public frmAdmin()
        {
            InitializeComponent();
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            clsGlobal.setRemax = remplirdatasetfromDB();
            tabAdmin = clsGlobal.setRemax.Tables["Admin"] ;
            indexcourant = 0;
            Affichertabledanstextbox();
            montrerLesBouttons(true, false);
        }

        private void montrerLesBouttons(bool btnAjModSupp, bool btnSavAnn)
        {
            btnAjouter.Visible = btnModifier.Visible = btnSupprimer.Visible = btnAjModSupp;
            btnSauvegarder.Visible = btnAnnuler.Visible = btnSavAnn;
        }

        private DataSet remplirdatasetfromDB()
        {
            DataSet myset = new DataSet();
            SqlConnection mycon = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False");
            mycon.Open();

            //ETAPE 2 :    creation de l'objet command
            string sql = "Select * From Admin";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            clsGlobal.adpadmin = new SqlDataAdapter(mycmd);
            clsGlobal.adpadmin.Fill(myset, "Admin");
            mycon.Close();

            return myset;
        }

        private void Affichertabledanstextbox()
        {
            txtId.Text = tabAdmin.Rows[indexcourant]["ID"].ToString();
            txtPassword.Text = tabAdmin.Rows[indexcourant]["Password"].ToString();
            lblInfo.Text = "Admin " + (indexcourant + 1) + " sur un total de " + (tabAdmin.Rows.Count);

        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            indexcourant = 0;
            Affichertabledanstextbox();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (indexcourant > 0)
            {

                indexcourant--;
                Affichertabledanstextbox();
            }
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (indexcourant < tabAdmin.Rows.Count - 1)
            {
                indexcourant++;
                Affichertabledanstextbox();
            }
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            indexcourant = tabAdmin.Rows.Count - 1;
            Affichertabledanstextbox();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            mode = "Ajout";
            //vider textbx
            txtId.Text = txtPassword.Text = "";
            txtId.Focus();
            lblInfo.Text = "En mode Ajout";
            montrerLesBouttons(false, true);
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            mode = "modif";
            txtId.Enabled = false;
            txtPassword.Focus();
            lblInfo.Text = "En mode modification";
            montrerLesBouttons(false, true);
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            string titr = "Attention, Suppression de Admin";
            string msg = "Etes-vous sur ?";
            if (MessageBox.Show(msg, titr, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                tabAdmin.Rows[indexcourant].Delete();
                //sauvegarder le contenu du dataset dans la BD (synchronisation)
                SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpadmin);
                clsGlobal.adpadmin.Update(clsGlobal.setRemax, "Admin");
                indexcourant = 0;
                Affichertabledanstextbox();
            }
            montrerLesBouttons(false, true);
        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            string password= txtPassword.Text.Trim();
            if (mode == "Ajout")
            {
                //creer un nouveau client ou datarow
                DataRow myrow = tabAdmin.NewRow();
                //remplir le datarow avec les valeurs saisies
                myrow["ID"] = id;
                myrow["Password"] = password;
                
                //ajouter ce datarow dans la table
                tabAdmin.Rows.Add(myrow);

                indexcourant = tabAdmin.Rows.Count - 1;
            }
            else if (mode == "modif")
            {
                //pointer sur le client courant
                DataRow myrow = tabAdmin.Rows[indexcourant];
                // ecraser le datarow avec les valeurs saisies
                myrow["Password"] = password;


            }
            //sauvegarder le contenu du dataset dans la BD (synchronisation)
            SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpadmin);
            clsGlobal.adpadmin.Update(clsGlobal.setRemax, "Admin");
            Affichertabledanstextbox();
            montrerLesBouttons(true, false);
            txtId.Enabled = true;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Affichertabledanstextbox();
            montrerLesBouttons(true, false);
            txtId.Enabled = true;
        }
    }
}
