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
    public partial class frmToutLesClients : Form
    {
        string numChoisi;
        int indexChoisi;
        DataTable tabClient;
        int indexcourant;
        string mode = "";
        public frmToutLesClients()
        {
            InitializeComponent();
        }

        private void frmToutLesClients_Load(object sender, EventArgs e)
        {
            clsGlobal.setRemax = remplirdatasetfromDB();
            tabClient = clsGlobal.setRemax.Tables["Client"];
            indexcourant = 0;
            montrerLesBouttons(true, false);
            remplirlistType();
            remplirListeNumero();

            //Affichertabledanstextbox();

        }

        private void Affichertabledanstextbox()
        {
            txtNumero.Text = tabClient.Rows[indexcourant]["Numero"].ToString();
            txtNom.Text = tabClient.Rows[indexcourant]["Nom"].ToString();
            comboType.Text = tabClient.Rows[indexcourant]["Type"].ToString();
            txtVille.Text = tabClient.Rows[indexcourant]["Ville"].ToString();
            txtNumeroAgent.Text = tabClient.Rows[indexcourant]["NumeroAgent"].ToString();
            lblInfo.Text = "Client " + (indexcourant + 1) + " sur un total de " + (tabClient.Rows.Count);


        }

        private DataSet remplirdatasetfromDB()
        {
            DataSet myset = new DataSet();
            SqlConnection mycon = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False");
            mycon.Open();

            //ETAPE 2 :    creation de l'objet command
            string sql = "Select * From Client";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            clsGlobal.adpclient = new SqlDataAdapter(mycmd);
            clsGlobal.adpclient.Fill(myset, "Client");
            mycon.Close();

            return myset;
        }

        private void montrerLesBouttons(bool btnAjModSupp, bool btnSavAnn)
        {
            btnAjouter.Visible = btnModifier.Visible = btnSupprimer.Visible = btnAjModSupp;
            btnSauvegarder.Visible = btnAnnuler.Visible = btnSavAnn;
        }

        private void remplirlistType()
        {
            comboType.Items.Add("Acheteur");
            comboType.Items.Add("Vendeur");
            

        }

        private void remplirListeNumero()
        {
            SqlConnection mycon = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False");
            mycon.Open();
            //etape 2 : creer la command
            SqlCommand mycmd = new SqlCommand("Select Numero From Client", mycon);

            //etape 3 : creer le data reader
            SqlDataReader myrder = mycmd.ExecuteReader();


            // gridResultats.DataSource = temp;

            //boucler dans myreader jusau'a la fin,ajouter chaque numero dans le listbox
            while (myrder.Read() == true) //tant qu'il ya des donnees a lire
            {
                lstNumero.Items.Add(myrder["Numero"].ToString());


            }
            myrder.Close();
        }

        private void lstNumero_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNumero.SelectedItem != null)
            {
                //recuperer le num choisi
                numChoisi = lstNumero.SelectedItem.ToString();

                //garder l'index du cours choisi pour affichage apres modification
                indexChoisi = lstNumero.SelectedIndex;

                SqlConnection mycon = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False");
                mycon.Open();
                //etape 2 : la command
                SqlCommand mycmd = new SqlCommand("Select Numero, Nom, Type, Ville, NumeroAgent From Client WHERE Numero = '" + numChoisi + "'", mycon);


                //etape 3 data reader
                SqlDataReader myrder = mycmd.ExecuteReader();


                if (myrder.Read() == true)
                {


                    txtNumero.Text = myrder["Numero"].ToString();
                    txtNom.Text = myrder["Nom"].ToString();
                    comboType.Text = myrder["Type"].ToString();
                    txtVille.Text = myrder["Ville"].ToString();
                    txtNumeroAgent.Text = myrder["NumeroAgent"].ToString();
                    lblInfo.Text = "Client " + (indexChoisi + 1) + " sur un total de " + (tabClient.Rows.Count);

                }
                myrder.Close();

            }

        }
        private bool VerifierSiNumeroClient(string numcherche)
        {
            //boucler dans la liste des numero pour chercher numero modifier ou a ajouter
            foreach (object element in lstNumero.Items)
            {
                if (element.ToString() == numcherche)
                {
                    MessageBox.Show("Le numero de client " + numcherche + " existe deja ! ", " Doublon semblable,Choisir un autre ");
                    return true;
                }
            }
            return false;
        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            indexcourant = 0;
            Affichertabledanstextbox();
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (indexcourant < tabClient.Rows.Count - 1)
            {
                indexcourant++;
                Affichertabledanstextbox();
            }
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (indexcourant > 0)
            {

                indexcourant--;
                Affichertabledanstextbox();
            }
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            indexcourant = tabClient.Rows.Count - 1;
            Affichertabledanstextbox();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            mode = "Ajout";
            //vider textbx
            txtNumero.Text = txtNom.Text = txtVille.Text = txtNumeroAgent.Text = "";
            comboType.Text = "";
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
            string titr = "Attention, Suppression de client";
            string msg = "Etes-vous sur ?";
            if (MessageBox.Show(msg, titr, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                tabClient.Rows[indexcourant].Delete();
                //sauvegarder le contenu du dataset dans la BD (synchronisation)
                SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpclient);
                clsGlobal.adpclient.Update(clsGlobal.setRemax, "Client");
                indexcourant = 0;
                Affichertabledanstextbox();
            }
            montrerLesBouttons(false, true);
        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            //recuperer les valeur saisi
            string numsaisi = txtNumero.Text.Trim();
            string typesaisi = comboType.SelectedItem.ToString();
            string nomsaisi = txtNom.Text.ToString();          
            string ville = txtVille.Text.Trim();
            string numerosaisi = txtNumeroAgent.Text;
            if (VerifierSiNumeroClient(numsaisi) == false)
            {
                if (mode == "ajout")
                {
                    DataRow myrow = tabClient.NewRow();

                    myrow["Numero"] = numsaisi;
                    myrow["Type"] = typesaisi;
                    myrow["Nom"] = nomsaisi;
                    myrow["Ville"] = typesaisi;
                    myrow["NumeroAgent"] = ville;


                    tabClient.Rows.Add(myrow);
                    indexcourant = tabClient.Rows.Count - 1;

                }
                else if (mode == "modif")
                {
                    DataRow myrow = tabClient.Rows[indexcourant];

                    myrow["Type"] = typesaisi;
                    myrow["Nom"] = nomsaisi;
                    myrow["Ville"] = typesaisi;
                    myrow["NumeroAgent"] = ville;

                }
                //sauvegarder le contenu du dataset dans la BD (synchronisation)
                SqlCommandBuilder mybuilder = new SqlCommandBuilder(clsGlobal.adpclient);
                clsGlobal.adpclient.Update(clsGlobal.setRemax, "Client");
                montrerLesBouttons(true, false);

                txtNumero.Enabled = true;
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Affichertabledanstextbox();
            montrerLesBouttons(true, false);
            txtNumero.Enabled = true;
        }
    }
}

