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
    public partial class frmToutLesMaison : Form
    {
        //declaration variable global
        DataTable tabMaison;
        int indexcourant;
        string mode = "";
        public frmToutLesMaison()
        {
            InitializeComponent();
        }

        private void frmToutLesMaison_Load(object sender, EventArgs e)
        {
            clsGlobal.setRemax = remplirdatasetfromDB();
            tabMaison = clsGlobal.setRemax.Tables["Maison"];
            indexcourant = 0;
            montrerLesBouttons(true, false);
            remplirlistType();

            Affichertabledanstextbox();
        }

        private void remplirlistType()
        {
            cboType.Items.Add("1 etage");
            cboType.Items.Add("2 etages");
            cboType.Items.Add("3 etages");

            cboModele.Items.Add("grand");
            cboModele.Items.Add("moyen");
            cboModele.Items.Add("petit");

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
            string sql = "Select * From Maison";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            clsGlobal.adpmaison = new SqlDataAdapter(mycmd);
            clsGlobal.adpmaison.Fill(myset, "Maison");
            mycon.Close();

            return myset;
        }

        private void Affichertabledanstextbox()
        {
            txtNumero.Text = tabMaison.Rows[indexcourant]["Numero"].ToString();
            cboType.Text = tabMaison.Rows[indexcourant]["Type"].ToString();
            cboModele.Text = tabMaison.Rows[indexcourant]["Modele"].ToString();
            txtProvince.Text = tabMaison.Rows[indexcourant]["Province"].ToString();
            txtVille.Text = tabMaison.Rows[indexcourant]["Ville"].ToString();
            txtNumeroAgent.Text = tabMaison.Rows[indexcourant]["NumeroAgent"].ToString();


            lblInfo.Text = "Maison " + (indexcourant + 1) + " sur un total de " + (tabMaison.Rows.Count);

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
            if (indexcourant < tabMaison.Rows.Count - 1)
            {
                indexcourant++;
                Affichertabledanstextbox();
            }
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            indexcourant = tabMaison.Rows.Count - 1;
            Affichertabledanstextbox();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            mode = "Ajout";
            //vider textbx
            txtNumero.Text = txtProvince.Text = txtVille.Text = txtNumeroAgent.Text = "";
            cboType.Text = cboModele.Text = "";
            txtNumero.Focus();
            lblInfo.Text = "En mode Ajout";
            montrerLesBouttons(false, true);
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            mode = "modif";
            txtNumero.Enabled = false;
            cboType.Focus();
            lblInfo.Text = "En mode modification";
            montrerLesBouttons(false, true);
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            string titr = "Attention, Suppression de maison";
            string msg = "Etes-vous sur ?";
            if (MessageBox.Show(msg, titr, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                tabMaison.Rows[indexcourant].Delete();
                //sauvegarder le contenu du dataset dans la BD (synchronisation)
                SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpmaison);
                clsGlobal.adpmaison.Update(clsGlobal.setRemax, "Maison");
                indexcourant = 0;
                Affichertabledanstextbox();
            }
            montrerLesBouttons(false, true);
        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            //recuperer les valeur saisi
            string numsaisi = txtNumero.Text.Trim();
            string typesaisi = cboType.SelectedItem.ToString();
            string modelesaisi = cboModele.SelectedItem.ToString();
            string Province = txtProvince.Text.Trim();
            string ville = txtVille.Text.Trim();
            string numerosaisi = txtNumeroAgent.Text;
            if (mode == "ajout")
            {
                DataRow myrow = tabMaison.NewRow();

                myrow["Numero"] = numsaisi;
                myrow["Type"] = typesaisi;
                myrow["Modele"] = modelesaisi;
                myrow["Province"] = Province;
                myrow["Ville"] = typesaisi;
                myrow["NumeroAgent"] = ville;


                tabMaison.Rows.Add(myrow);
                indexcourant = tabMaison.Rows.Count - 1;

            }
            else if (mode == "modif")
            {
                DataRow myrow = tabMaison.Rows[indexcourant];

                myrow["Type"] = typesaisi;
                myrow["Modele"] = modelesaisi;
                myrow["Province"] = Province;
                myrow["Ville"] = ville;
                myrow["NumeroAgent"] = numerosaisi;

            }
            //sauvegarder le contenu du dataset dans la BD (synchronisation)
            SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpmaison);
            clsGlobal.adpmaison.Update(clsGlobal.setRemax, "Maison");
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
