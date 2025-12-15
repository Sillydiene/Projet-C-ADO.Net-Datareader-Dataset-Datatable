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
    public partial class frmMaison : Form
    {
        //variables global
        private readonly string cs =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False";

        DataTable dtMaisons = new DataTable();
        int indexCourant = 0;
        string mode = "";
        public frmMaison()
        {
            InitializeComponent();
        }
       

        private void frmMaison_Load(object sender, EventArgs e)
        {
            montrerLesBouttons(true, false);


        }
        private void AfficherDansTextBox()
        {
            if (dtMaisons.Rows.Count == 0)
            {
                MessageBox.Show("Veuillez rechercher d'abord.");
                return;
            }

           
            DataRow r = dtMaisons.Rows[indexCourant];

            txtNumero.Text = r["Numero"].ToString();
            txtType.Text = r["Type"].ToString();
            txtModele.Text = r["Modele"].ToString();
            txtProvince.Text = r["Province"].ToString();
            txtVille.Text = r["Ville"].ToString();

            lblinfo.Text = "Maison " + (indexCourant + 1) + " sur un total de " + dtMaisons.Rows.Count;
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string numagent = txtNumeroAgent.Text.Trim();

            if (string.IsNullOrEmpty(numagent))
            {
                MessageBox.Show("Veuillez saisir le numéro de l'agent.");
                return;
            }

            dtMaisons.Clear();
            indexCourant = 0;
           
            
            dtMaisons.Columns.Add("Numero");
            dtMaisons.Columns.Add("Type");
            dtMaisons.Columns.Add("Modele");
            dtMaisons.Columns.Add("Province");
            dtMaisons.Columns.Add("Ville");
            

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"
                            SELECT m.Numero, m.Type, m.Modele, m.Province, m.Ville
                                  FROM Maison m
                                        WHERE m.NumeroAgent = @numAgent";
                                            

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@numAgent", numagent);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dtMaisons.Rows.Add(
                                dr["Numero"].ToString(),
                                dr["Type"].ToString(),
                                dr["Modele"].ToString(),
                                dr["Province"].ToString(),
                                dr["Ville"].ToString()
                            );
                        }
                    }
                }
            }

            if (dtMaisons.Rows.Count == 0)
            {
                MessageBox.Show("Aucune maison trouvée pour cet agent.");
                ViderMaisonEtAgent();
                lblinfo.Text = "";
                return;
            }

            AfficherDansTextBox();

        }
        private void ViderMaisonEtAgent()
        {
            txtNumero.Clear();
            txtType.Clear();
            txtModele.Clear();
            txtProvince.Clear();
            txtVille.Clear();

        }
        private void montrerLesBouttons(bool btnAjModSupp, bool btnSavAnn)
        {
            btnAjouter.Visible = btnModifier.Visible = btnSupprimer.Visible = btnAjModSupp;
            btnSauvegarder.Visible = btnAnnuler.Visible = btnSavAnn;
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (dtMaisons.Rows.Count == 0) return;
            if (indexCourant < dtMaisons.Rows.Count - 1) indexCourant++;
            AfficherDansTextBox();
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (indexCourant > 0) indexCourant--;
            AfficherDansTextBox();
        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            indexCourant = 0;
            AfficherDansTextBox();
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            indexCourant = dtMaisons.Rows.Count - 1;
            AfficherDansTextBox();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            mode = "Ajout";
            //vider textbx
            txtNumero.Text =
            txtType.Text =
            txtModele.Text =
            txtProvince.Text =
            txtVille.Text = "";
            txtNumero.Focus();
            lblinfo.Text = "En mode Ajout";
            montrerLesBouttons(false, true);
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            mode = "modif";
            txtNumero.Enabled = false;
            txtType.Focus();
            lblinfo.Text = "En mode modification";
            montrerLesBouttons(false, true);
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            string titr = "Attention, Suppression de maison de l'agent";
            string msg = "Etes-vous sur ?";
            if (MessageBox.Show(msg, titr, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string numeroMaison = dtMaisons.Rows[indexCourant]["Numero"].ToString();

                SqlConnection con = new SqlConnection(cs);
                string sql = @"UPDATE Maison
                           SET NumeroAgent = NULL
                           WHERE Numero = @numeroMaison";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@numeroMaison", numeroMaison);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                dtMaisons.Rows.RemoveAt(indexCourant);
                MessageBox.Show("Agent retiré de la maison avec succès.");
                montrerLesBouttons(false, true);
            }

        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            string numero = txtNumero.Text.Trim();
            string type = txtType.Text.Trim();
            string modele = txtModele.Text.Trim();
            string province = txtProvince.Text.Trim();
            string ville = txtVille.Text.Trim();

            string numAgent = txtNumeroAgent.Text.Trim();

            
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    if (mode == "Ajout")
                    {
                        string sqlInsert = @"
                    INSERT INTO Maison (Numero, Type, Modele, Province, Ville, NumeroAgent)
                    VALUES (@Numero, @Type, @Modele, @Province, @Ville, @NumeroAgent)";

                        using (SqlCommand cmd = new SqlCommand(sqlInsert, con))
                        {
                            cmd.Parameters.AddWithValue("@Numero", numero);
                            cmd.Parameters.AddWithValue("@Type", type);
                            cmd.Parameters.AddWithValue("@Modele", modele);
                            cmd.Parameters.AddWithValue("@Province", province);
                            cmd.Parameters.AddWithValue("@Ville", ville);

                            
                        }

                        DataRow newRow = dtMaisons.NewRow();
                        newRow["Numero"] = numero;
                        newRow["Type"] = type;
                        newRow["Modele"] = modele;
                        newRow["Province"] = province;
                        newRow["Ville"] = ville;
                        dtMaisons.Rows.Add(newRow);

                        indexCourant = dtMaisons.Rows.Count - 1;
                        lblinfo.Text = "Maison ajoutée avec succès.";
                    }
                    else if (mode == "modif")
                    {
                        string sqlUpdate = @"
                    UPDATE Maison
                    SET Type = @Type,
                        Modele = @Modele,
                        Province = @Province,
                        Ville = @Ville
                    WHERE Numero = @Numero";

                        using (SqlCommand cmd = new SqlCommand(sqlUpdate, con))
                        {
                            cmd.Parameters.AddWithValue("@Type", type);
                            cmd.Parameters.AddWithValue("@Modele", modele);
                            cmd.Parameters.AddWithValue("@Province", province);
                            cmd.Parameters.AddWithValue("@Ville", ville);
                            cmd.Parameters.AddWithValue("@Numero", numero);

                        }

                        
                        
                        dtMaisons.Rows[indexCourant]["Type"] = type;
                        dtMaisons.Rows[indexCourant]["Modele"] = modele;
                        dtMaisons.Rows[indexCourant]["Province"] = province;
                        dtMaisons.Rows[indexCourant]["Ville"] = ville;
                        

                        lblinfo.Text = "Maison modifiée avec succès.";
                    }
                   
                }

                txtNumero.Enabled = true;
                mode = "";
                AfficherDansTextBox();
                montrerLesBouttons(true, false); 
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur SQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            montrerLesBouttons(true, false);

        }
    }
}
