using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetRemaxPartie2_Silly
{
    public partial class frmClient : Form
    {
        private readonly string cs =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Remax;Integrated Security=True;Encrypt=False";

        DataTable dtClients = new DataTable();
        int indexCourant = 0;
        string mode = "";
        public frmClient()
        {
            InitializeComponent();
        }

        private void frmClient_Load(object sender, EventArgs e)
        {
            montrerLesBouttons(true, false);

           
            cboType.Items.Clear();
            cboType.Items.Add("Acheteur");
            cboType.Items.Add("Vendeur");
            cboType.SelectedIndex = -1;
            
        }
        private void montrerLesBouttons(bool btnAjModSupp, bool btnSavAnn)
        {
            btnAjouter.Visible = btnModifier.Visible = btnSupprimer.Visible = btnAjModSupp;
            btnSauvegarder.Visible = btnAnnuler.Visible = btnSavAnn;
        }
        private void AfficherDansTextBox()
        {
           
            DataRow r = dtClients.Rows[indexCourant];

            txtNumero.Text = r["Numero"].ToString();
            txtNom.Text = r["Nom"].ToString();          
            cboType.Text = r["Type"].ToString();
            txtVille.Text = r["Ville"].ToString();

            lblinfo.Text = "Client " + (indexCourant + 1) + " sur un total de " + dtClients.Rows.Count;
        }
        private void ViderClient()
        {
            txtNumero.Clear();
            txtNom.Clear();
            cboType.Text = "";
            txtVille.Clear();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string numagent = txtNumeroAgent.Text.Trim();

            if (string.IsNullOrEmpty(numagent))
            {
                MessageBox.Show("Veuillez saisir le numéro de l'agent.");
                return;
            }

            dtClients.Clear();
            indexCourant = 0;

            
            dtClients.Columns.Add("Numero");
            dtClients.Columns.Add("Nom");
            dtClients.Columns.Add("Type");
            dtClients.Columns.Add("Ville");
            

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"SELECT Numero, Nom, Type, Ville
                               FROM Client
                               WHERE NumeroAgent = @numAgent";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@numAgent", numagent);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dtClients.Rows.Add(
                                dr["Numero"].ToString(),
                                dr["Nom"].ToString(),
                                dr["Type"].ToString(),
                                dr["Ville"].ToString()
                            );
                        }
                    }
                }
            }

            if (dtClients.Rows.Count == 0)
            {
                MessageBox.Show("Aucun client trouvé pour cet agent.");
                ViderClient();
                lblinfo.Text = "";
                return;
            }

            AfficherDansTextBox();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            mode = "Ajout";
            txtNumero.Enabled = true;

            txtNumero.Text =
            txtNom.Text =
            txtVille.Text = "";        
            cboType.Text = "";

            txtNumero.Focus();
            lblinfo.Text = "En mode Ajout";
            montrerLesBouttons(false, true);
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            mode = "modif";
            txtNumero.Enabled = false;
            txtNom.Focus();
            lblinfo.Text = "En mode modification";
            montrerLesBouttons(false, true);
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (indexCourant > 0) indexCourant--;
            AfficherDansTextBox();
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (indexCourant < dtClients.Rows.Count - 1) indexCourant++;
            AfficherDansTextBox();
        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            indexCourant = 0;
            AfficherDansTextBox();
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            indexCourant = dtClients.Rows.Count - 1;
            AfficherDansTextBox();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {

            string titr = "Attention, Suppression du client de l'agent";
            string msg = "Etes-vous sur ?";

            if (MessageBox.Show(msg, titr, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string numeroClient = dtClients.Rows[indexCourant]["Numero"].ToString();

                using (SqlConnection con = new SqlConnection(cs))
                {
                    string sql = @"UPDATE Client
                                   SET NumeroAgent = NULL
                                   WHERE Numero = @numeroClient";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@numeroClient", numeroClient);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                dtClients.Rows.RemoveAt(indexCourant);
                indexCourant = dtClients.Rows.Count - 1;  
                 AfficherDansTextBox();
               
                montrerLesBouttons(true, false);
                MessageBox.Show("Client retiré de l'agent avec succès.");
            }
        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            string numero = txtNumero.Text.Trim();
            string nom = txtNom.Text.Trim();
            string type = (cboType != null) ? cboType.Text.Trim() : cboType.Text.Trim();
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
                            INSERT INTO Client (Numero, Nom, Type, Ville, NumeroAgent)
                            VALUES (@Numero, @Nom, @Type, @Ville, @NumeroAgent)";

                        using (SqlCommand cmd = new SqlCommand(sqlInsert, con))
                        {
                            cmd.Parameters.AddWithValue("@Numero", numero);
                            cmd.Parameters.AddWithValue("@Nom", nom);
                            cmd.Parameters.AddWithValue("@Type", type);
                            cmd.Parameters.AddWithValue("@Ville", ville);
                            cmd.Parameters.AddWithValue("@NumeroAgent", numAgent);
                            cmd.ExecuteNonQuery();
                        }

                        DataRow newRow = dtClients.NewRow();
                        newRow["Numero"] = numero;
                        newRow["Nom"] = nom;
                        newRow["Type"] = type;
                        newRow["Ville"] = ville;
                        dtClients.Rows.Add(newRow);

                        indexCourant = dtClients.Rows.Count - 1;
                        lblinfo.Text = "Client ajouté avec succès.";
                    }
                    else if (mode == "modif")
                    {
                        string sqlUpdate = @"
                            UPDATE Client
                            SET Nom = @Nom,
                                Type = @Type,
                                Ville = @Ville
                            WHERE Numero = @Numero";

                        using (SqlCommand cmd = new SqlCommand(sqlUpdate, con))
                        {
                            cmd.Parameters.AddWithValue("@Nom", nom);
                            cmd.Parameters.AddWithValue("@Type", type);
                            cmd.Parameters.AddWithValue("@Ville", ville);
                            cmd.Parameters.AddWithValue("@Numero", numero);

                            cmd.ExecuteNonQuery();
                        }

                        dtClients.Rows[indexCourant]["Nom"] = nom;
                        dtClients.Rows[indexCourant]["Type"] = type;
                        dtClients.Rows[indexCourant]["Ville"] = ville;

                        lblinfo.Text = "Client modifié avec succès.";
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
            txtNumero.Enabled = true;
            mode = "";
            montrerLesBouttons(true, false);

            if (dtClients.Rows.Count > 0)
                AfficherDansTextBox();
            else
            {
                ViderClient();
                lblinfo.Text = "";
            }
        }
    }
}
