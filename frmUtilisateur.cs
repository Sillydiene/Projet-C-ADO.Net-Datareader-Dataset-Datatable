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
    public partial class frmUtilisateur : Form
    {
        // variables globales
        int indexcourant = 0;

        public frmUtilisateur()
        {
            InitializeComponent();
        }

        private void frmUtilisateur_Load(object sender, EventArgs e)
        {
            indexcourant = 0;
            remplircombobox();
        }

        private readonly string cs=  "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False"; 

        private void remplircombobox()
        {
            combModele.Items.Add("1 etage");
            combModele.Items.Add("2 etages");
            combModele.Items.Add("3 etages");



        }

        private void btnRechercheMaison_Click(object sender, EventArgs e)
        {
            string type = combModele.Text.Trim();
            if (string.IsNullOrEmpty(type))
            {
                MessageBox.Show("Veuillez choisir un modèle.");
                return;
            }

            dtMaisons.Clear();
            indexcourant = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"SELECT Numero, Type, Modele, Province, Ville, NumeroAgent
                           FROM Maison
                           WHERE Type = @type
                          ";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        da.SelectCommand.Parameters.Add("@type", SqlDbType.VarChar).Value = type;
                        da.Fill(dtMaisons);
                    }
                }

                gridMaison.AutoGenerateColumns = true;
                gridMaison.DataSource = dtMaisons;

                if (dtMaisons.Rows.Count > 0)
                    AfficherMaisonCourante();   // ou AfficherMaisonDepuisRow(dtMaisons.Rows[0])
                else
                {
                    MessageBox.Show("Aucune maison trouvée pour ce modèle.");
                    viderChampsMaison();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        private void AfficherMaisonDepuisRow(DataRow r)
        {
            txtNumero.Text = r["Numero"].ToString();
            txtType.Text = r["Type"].ToString();
            txtModele.Text = r["Modele"].ToString();
            txtProvince.Text = r["Province"].ToString();
            txtVille.Text = r["Ville"].ToString();
            txtNumeroAgent.Text = r["NumeroAgent"].ToString();
        }


        private void viderChampsMaison()
        {
            txtNumero.Clear();
            txtType.Clear();
            txtModele.Clear();
            txtProvince.Clear();
            txtVille.Clear();
            txtNumeroAgent.Clear();
        }
        DataTable dtMaisons = new DataTable();
        DataTable dtagent = new DataTable();
        int indexAgent = 0; // index pour navigation agent (mieux que réutiliser indexcourant)



        private void AfficherMaisonCourante()
        {
            if (dtMaisons == null || dtMaisons.Rows.Count == 0)
            {
                viderChampsMaison();
                return;
            }

            if (indexcourant < 0) indexcourant = 0;
            if (indexcourant >= dtMaisons.Rows.Count) indexcourant = dtMaisons.Rows.Count - 1;

            DataRow r = dtMaisons.Rows[indexcourant];

            txtNumero.Text = r["Numero"].ToString();
            txtType.Text = r["Type"].ToString();
            txtModele.Text = r["Modele"].ToString();
            txtProvince.Text = r["Province"].ToString();
            txtVille.Text = r["Ville"].ToString();
            txtNumeroAgent.Text = r["NumeroAgent"].ToString();

        }
        private void btnPremier_Click(object sender, EventArgs e)
        {
            if (dtMaisons.Rows.Count == 0) return;
            indexcourant = 0;
            AfficherMaisonCourante();
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (dtMaisons.Rows.Count == 0) return;
            if (indexcourant < dtMaisons.Rows.Count - 1)
                indexcourant++;
            AfficherMaisonCourante();
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (dtMaisons.Rows.Count == 0) return;
            if (indexcourant > 0)
                indexcourant--;
            AfficherMaisonCourante();
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            if (dtMaisons.Rows.Count == 0) return;
            indexcourant = dtMaisons.Rows.Count - 1;
            AfficherMaisonCourante();
        }

        private void gridMaison_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnRechercheAgent_Click(object sender, EventArgs e)
        {
            string agent = txtNumeroAgentt.Text.Trim(); // ton textbox de recherche

            if (string.IsNullOrEmpty(agent))
            {
                MessageBox.Show("Veuillez saisir le numéro d'agent.");
                return;
            }

            dtagent.Clear();
            indexAgent = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"SELECT Numero, Nom, Telephone
                           FROM Agent
                           WHERE Numero = @numero";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        // Si Numero est INT dans ta BD, remplace VarChar par Int :
                        // da.SelectCommand.Parameters.Add("@agent", SqlDbType.Int).Value = int.Parse(agent);
                        da.SelectCommand.Parameters.Add("@numero", SqlDbType.VarChar).Value = agent;

                        da.Fill(dtagent);
                    }
                }

                gridAgent.AutoGenerateColumns = true;
                gridAgent.DataSource = dtagent;

                if (dtagent.Rows.Count > 0)
                    AfficherAgentCourante();
                else
                {
                    MessageBox.Show("Aucun agent trouvé.");
                    viderChampsagent();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        private void AfficherAgentCourante()
        {
            if (dtagent == null || dtagent.Rows.Count == 0)
            {
                viderChampsagent();
                return;
            }

            if (indexAgent < 0) indexAgent = 0;
            if (indexAgent >= dtagent.Rows.Count) indexAgent = dtagent.Rows.Count - 1;

            DataRow r = dtagent.Rows[indexAgent];

            txtNumeroAgenttt.Text = r["Numero"].ToString();   // TextBox "Numero" dans Information agent
            txtNom.Text = r["Nom"].ToString();         // TextBox "Nom"
            txtTelephone.Text = r["Telephone"].ToString(); // TextBox "Telephone"
        }

        private void viderChampsagent()
        {
            txtNumeroAgenttt.Clear();
            txtNom.Clear();
            txtTelephone.Clear();
        }

        private void btnPremierr_Click(object sender, EventArgs e)
        {
            if (dtagent.Rows.Count == 0) return;
            indexAgent = 0;
            AfficherAgentCourante();
        }

        private void btnSuivantt_Click(object sender, EventArgs e)
        {
            if (dtagent.Rows.Count == 0) return;
            if (indexAgent < dtagent.Rows.Count - 1) indexAgent++;
            AfficherAgentCourante();
        }

        private void btnPrecedentt_Click(object sender, EventArgs e)
        {
            if (dtagent.Rows.Count == 0) return;
            if (indexAgent > 0) indexAgent--;
            AfficherAgentCourante();
        }

        private void btnDernierr_Click(object sender, EventArgs e)
        {
            if (dtagent.Rows.Count == 0) return;
            indexAgent = dtagent.Rows.Count - 1;
            AfficherAgentCourante();
        }
    }
}
