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
    public partial class frmGestionAgent : Form
    {
        //declaration variable global
        DataTable tabAgent;
        int indexcourant;
        string mode = "";
        public frmGestionAgent()
        {
            InitializeComponent();
        }

        private void frmGestionAgent_Load(object sender, EventArgs e)
        {
            clsGlobal.setRemax = remplirdatasetfromDB();
            tabAgent = clsGlobal.setRemax.Tables["Agent"];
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
            string sql = "Select * From Agent";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            clsGlobal.adpagent = new SqlDataAdapter(mycmd);
            clsGlobal.adpagent.Fill(myset, "Agent");
            mycon.Close();

            return myset;
        }

        private void Affichertabledanstextbox()
        {
            txtNumero.Text = tabAgent.Rows[indexcourant]["Numero"].ToString();
            txtNom.Text = tabAgent.Rows[indexcourant]["Nom"].ToString();
            txtTelephone.Text = tabAgent.Rows[indexcourant]["Telephone"].ToString();

            lblInfo.Text = "Agent " + (indexcourant + 1) + " sur un total de " + (tabAgent.Rows.Count);

        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            indexcourant = 0;
            Affichertabledanstextbox();
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (indexcourant > 0)
            {

                indexcourant--;
                Affichertabledanstextbox();
            }
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (indexcourant < tabAgent.Rows.Count - 1)
            {
                indexcourant++;
                Affichertabledanstextbox();
            }
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            indexcourant = tabAgent.Rows.Count - 1;
            Affichertabledanstextbox();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            mode = "Ajout";
            //vider textbx
            txtNumero.Text = txtNom.Text = txtTelephone.Text= "";
            txtNumero.Focus();
            lblInfo.Text = "En mode Ajout";
            montrerLesBouttons(false, true);
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            mode = "modif";
            txtNumero.Enabled = false;
            txtNom.Focus();
            lblInfo.Text = "En mode modification";
            montrerLesBouttons(false, true);
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            string titr = "Attention, Suppression de Agent";
            string msg = "Etes-vous sur ?";
            if (MessageBox.Show(msg, titr, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                tabAgent.Rows[indexcourant].Delete();
                //sauvegarder le contenu du dataset dans la BD (synchronisation)
                SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpagent);
                clsGlobal.adpagent.Update(clsGlobal.setRemax, "Agent");
                indexcourant = 0;
                Affichertabledanstextbox();
            }
            montrerLesBouttons(false, true);
        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            string numero = txtNumero.Text.Trim();
            string Nom = txtNom.Text;
            string telephone = txtTelephone.Text.Trim();
            if (mode == "Ajout")
            {
                //creer un nouveau client ou datarow
                DataRow myrow = tabAgent.NewRow();
                //remplir le datarow avec les valeurs saisies
                myrow["Numero"] = numero;
                myrow["Nom"] = Nom;
                myrow["Telephone"] = telephone;

                //ajouter ce datarow dans la table
                tabAgent.Rows.Add(myrow);

                indexcourant = tabAgent.Rows.Count - 1;
            }
            else if (mode == "modif")
            {
                //pointer sur le client courant
                DataRow myrow = tabAgent.Rows[indexcourant];
                // ecraser le datarow avec les valeurs saisies
                myrow["Nom"] = Nom;
                myrow["Telephone"] = telephone;

            }
            //sauvegarder le contenu du dataset dans la BD (synchronisation)
            SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpagent);
            clsGlobal.adpagent.Update(clsGlobal.setRemax, "Agent");
            Affichertabledanstextbox();
            montrerLesBouttons(true, false);
            txtNumero.Enabled = true;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Affichertabledanstextbox();
            montrerLesBouttons(true, false);
            txtNumero.Enabled = true;
        }
    }
}
