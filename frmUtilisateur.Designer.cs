using System;
using System.Windows.Forms;

namespace ProjetRemaxPartie2_Silly
{
    partial class frmUtilisateur
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblInfoMaison = new System.Windows.Forms.Label();
            this.combModele = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRechercheMaison = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtNumeroAgent = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtModele = new System.Windows.Forms.TextBox();
            this.btnDernier = new System.Windows.Forms.Button();
            this.btnSuivant = new System.Windows.Forms.Button();
            this.btnPremier = new System.Windows.Forms.Button();
            this.btnPrecedent = new System.Windows.Forms.Button();
            this.txtProvince = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gridMaison = new System.Windows.Forms.DataGridView();
            this.gridAgent = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.btnDernierr = new System.Windows.Forms.Button();
            this.btnSuivantt = new System.Windows.Forms.Button();
            this.btnPremierr = new System.Windows.Forms.Button();
            this.btnPrecedentt = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtNumeroAgenttt = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblInfoAgent = new System.Windows.Forms.Label();
            this.txtNumeroAgentt = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btnRechercheAgent = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMaison)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAgent)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.DarkKhaki;
            this.groupBox2.Controls.Add(this.lblInfoMaison);
            this.groupBox2.Controls.Add(this.combModele);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btnRechercheMaison);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 79);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(425, 224);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Recherche de modele";
            // 
            // lblInfoMaison
            // 
            this.lblInfoMaison.ForeColor = System.Drawing.Color.Red;
            this.lblInfoMaison.Location = new System.Drawing.Point(57, 185);
            this.lblInfoMaison.Name = "lblInfoMaison";
            this.lblInfoMaison.Size = new System.Drawing.Size(293, 16);
            this.lblInfoMaison.TabIndex = 16;
            this.lblInfoMaison.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // combModele
            // 
            this.combModele.FormattingEnabled = true;
            this.combModele.Location = new System.Drawing.Point(143, 37);
            this.combModele.Name = "combModele";
            this.combModele.Size = new System.Drawing.Size(155, 24);
            this.combModele.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Modele : ";
            // 
            // btnRechercheMaison
            // 
            this.btnRechercheMaison.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnRechercheMaison.Location = new System.Drawing.Point(307, 80);
            this.btnRechercheMaison.Name = "btnRechercheMaison";
            this.btnRechercheMaison.Size = new System.Drawing.Size(109, 32);
            this.btnRechercheMaison.TabIndex = 14;
            this.btnRechercheMaison.Text = "Rechercher";
            this.btnRechercheMaison.UseVisualStyleBackColor = false;
            this.btnRechercheMaison.Click += new System.EventHandler(this.btnRechercheMaison_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.DarkKhaki;
            this.groupBox3.Controls.Add(this.txtNumeroAgent);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txtVille);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txtModele);
            this.groupBox3.Controls.Add(this.btnDernier);
            this.groupBox3.Controls.Add(this.btnSuivant);
            this.groupBox3.Controls.Add(this.btnPremier);
            this.groupBox3.Controls.Add(this.btnPrecedent);
            this.groupBox3.Controls.Add(this.txtProvince);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.txtType);
            this.groupBox3.Controls.Add(this.txtNumero);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(445, 79);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(430, 224);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Information de la maison";
            // 
            // txtNumeroAgent
            // 
            this.txtNumeroAgent.Location = new System.Drawing.Point(151, 196);
            this.txtNumeroAgent.Name = "txtNumeroAgent";
            this.txtNumeroAgent.Size = new System.Drawing.Size(128, 22);
            this.txtNumeroAgent.TabIndex = 25;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 199);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 16);
            this.label2.TabIndex = 24;
            this.label2.Text = "Numero agent :";
            // 
            // txtVille
            // 
            this.txtVille.Location = new System.Drawing.Point(151, 158);
            this.txtVille.Name = "txtVille";
            this.txtVille.Size = new System.Drawing.Size(128, 22);
            this.txtVille.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 16);
            this.label4.TabIndex = 22;
            this.label4.Text = "Ville :";
            // 
            // txtModele
            // 
            this.txtModele.Location = new System.Drawing.Point(151, 93);
            this.txtModele.Name = "txtModele";
            this.txtModele.Size = new System.Drawing.Size(128, 22);
            this.txtModele.TabIndex = 21;
            // 
            // btnDernier
            // 
            this.btnDernier.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnDernier.Location = new System.Drawing.Point(307, 112);
            this.btnDernier.Name = "btnDernier";
            this.btnDernier.Size = new System.Drawing.Size(89, 23);
            this.btnDernier.TabIndex = 20;
            this.btnDernier.Text = "Dernier";
            this.btnDernier.UseVisualStyleBackColor = false;
            this.btnDernier.Click += new System.EventHandler(this.btnDernier_Click);
            // 
            // btnSuivant
            // 
            this.btnSuivant.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnSuivant.Location = new System.Drawing.Point(307, 57);
            this.btnSuivant.Name = "btnSuivant";
            this.btnSuivant.Size = new System.Drawing.Size(89, 23);
            this.btnSuivant.TabIndex = 13;
            this.btnSuivant.Text = "Suivant";
            this.btnSuivant.UseVisualStyleBackColor = false;
            this.btnSuivant.Click += new System.EventHandler(this.btnSuivant_Click);
            // 
            // btnPremier
            // 
            this.btnPremier.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnPremier.Location = new System.Drawing.Point(307, 28);
            this.btnPremier.Name = "btnPremier";
            this.btnPremier.Size = new System.Drawing.Size(89, 23);
            this.btnPremier.TabIndex = 11;
            this.btnPremier.Text = "Premier";
            this.btnPremier.UseVisualStyleBackColor = false;
            this.btnPremier.Click += new System.EventHandler(this.btnPremier_Click);
            // 
            // btnPrecedent
            // 
            this.btnPrecedent.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnPrecedent.Location = new System.Drawing.Point(307, 83);
            this.btnPrecedent.Name = "btnPrecedent";
            this.btnPrecedent.Size = new System.Drawing.Size(89, 23);
            this.btnPrecedent.TabIndex = 12;
            this.btnPrecedent.Text = "Precedent";
            this.btnPrecedent.UseVisualStyleBackColor = false;
            this.btnPrecedent.Click += new System.EventHandler(this.btnPrecedent_Click);
            // 
            // txtProvince
            // 
            this.txtProvince.Location = new System.Drawing.Point(151, 126);
            this.txtProvince.Name = "txtProvince";
            this.txtProvince.Size = new System.Drawing.Size(128, 22);
            this.txtProvince.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(32, 129);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 16);
            this.label7.TabIndex = 18;
            this.label7.Text = "Province :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(32, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 16);
            this.label6.TabIndex = 16;
            this.label6.Text = "Modele :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Numero :";
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(151, 60);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(128, 22);
            this.txtType.TabIndex = 13;
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(151, 28);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(128, 22);
            this.txtNumero.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(32, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 16);
            this.label5.TabIndex = 14;
            this.label5.Text = "Type :";
            // 
            // gridMaison
            // 
            this.gridMaison.AllowUserToAddRows = false;
            this.gridMaison.AllowUserToDeleteRows = false;
            this.gridMaison.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMaison.Location = new System.Drawing.Point(879, 79);
            this.gridMaison.Name = "gridMaison";
            this.gridMaison.ReadOnly = true;
            this.gridMaison.RowHeadersWidth = 51;
            this.gridMaison.RowTemplate.Height = 24;
            this.gridMaison.Size = new System.Drawing.Size(501, 224);
            this.gridMaison.TabIndex = 17;
            this.gridMaison.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMaison_CellContentClick);
            // 
            // gridAgent
            // 
            this.gridAgent.AllowUserToAddRows = false;
            this.gridAgent.AllowUserToDeleteRows = false;
            this.gridAgent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAgent.Location = new System.Drawing.Point(879, 371);
            this.gridAgent.Name = "gridAgent";
            this.gridAgent.ReadOnly = true;
            this.gridAgent.RowHeadersWidth = 51;
            this.gridAgent.RowTemplate.Height = 24;
            this.gridAgent.Size = new System.Drawing.Size(501, 224);
            this.gridAgent.TabIndex = 20;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.groupBox1.Controls.Add(this.txtTelephone);
            this.groupBox1.Controls.Add(this.btnDernierr);
            this.groupBox1.Controls.Add(this.btnSuivantt);
            this.groupBox1.Controls.Add(this.btnPremierr);
            this.groupBox1.Controls.Add(this.btnPrecedentt);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtNom);
            this.groupBox1.Controls.Add(this.txtNumeroAgenttt);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(445, 371);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(430, 224);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Information de l\'agent";
            // 
            // txtTelephone
            // 
            this.txtTelephone.Location = new System.Drawing.Point(151, 93);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(128, 22);
            this.txtTelephone.TabIndex = 21;
            // 
            // btnDernierr
            // 
            this.btnDernierr.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnDernierr.Location = new System.Drawing.Point(307, 112);
            this.btnDernierr.Name = "btnDernierr";
            this.btnDernierr.Size = new System.Drawing.Size(89, 23);
            this.btnDernierr.TabIndex = 20;
            this.btnDernierr.Text = "Dernier";
            this.btnDernierr.UseVisualStyleBackColor = false;
            this.btnDernierr.Click += new System.EventHandler(this.btnDernierr_Click);
            // 
            // btnSuivantt
            // 
            this.btnSuivantt.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnSuivantt.Location = new System.Drawing.Point(307, 57);
            this.btnSuivantt.Name = "btnSuivantt";
            this.btnSuivantt.Size = new System.Drawing.Size(89, 23);
            this.btnSuivantt.TabIndex = 13;
            this.btnSuivantt.Text = "Suivant";
            this.btnSuivantt.UseVisualStyleBackColor = false;
            this.btnSuivantt.Click += new System.EventHandler(this.btnSuivantt_Click);
            // 
            // btnPremierr
            // 
            this.btnPremierr.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnPremierr.Location = new System.Drawing.Point(307, 28);
            this.btnPremierr.Name = "btnPremierr";
            this.btnPremierr.Size = new System.Drawing.Size(89, 23);
            this.btnPremierr.TabIndex = 11;
            this.btnPremierr.Text = "Premier";
            this.btnPremierr.UseVisualStyleBackColor = false;
            this.btnPremierr.Click += new System.EventHandler(this.btnPremierr_Click);
            // 
            // btnPrecedentt
            // 
            this.btnPrecedentt.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnPrecedentt.Location = new System.Drawing.Point(307, 83);
            this.btnPrecedentt.Name = "btnPrecedentt";
            this.btnPrecedentt.Size = new System.Drawing.Size(89, 23);
            this.btnPrecedentt.TabIndex = 12;
            this.btnPrecedentt.Text = "Precedent";
            this.btnPrecedentt.UseVisualStyleBackColor = false;
            this.btnPrecedentt.Click += new System.EventHandler(this.btnPrecedentt_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(32, 96);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(90, 16);
            this.label11.TabIndex = 16;
            this.label11.Text = "Telephone :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(32, 31);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(69, 16);
            this.label12.TabIndex = 5;
            this.label12.Text = "Numero :";
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(151, 60);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(128, 22);
            this.txtNom.TabIndex = 13;
            // 
            // txtNumeroAgenttt
            // 
            this.txtNumeroAgenttt.Location = new System.Drawing.Point(151, 28);
            this.txtNumeroAgenttt.Name = "txtNumeroAgenttt";
            this.txtNumeroAgenttt.Size = new System.Drawing.Size(128, 22);
            this.txtNumeroAgenttt.TabIndex = 4;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(32, 60);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(47, 16);
            this.label13.TabIndex = 14;
            this.label13.Text = "Nom :";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.groupBox4.Controls.Add(this.lblInfoAgent);
            this.groupBox4.Controls.Add(this.txtNumeroAgentt);
            this.groupBox4.Controls.Add(this.label14);
            this.groupBox4.Controls.Add(this.btnRechercheAgent);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(12, 371);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(425, 224);
            this.groupBox4.TabIndex = 18;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Recherche d\'agent";
            // 
            // lblInfoAgent
            // 
            this.lblInfoAgent.ForeColor = System.Drawing.Color.Red;
            this.lblInfoAgent.Location = new System.Drawing.Point(30, 181);
            this.lblInfoAgent.Name = "lblInfoAgent";
            this.lblInfoAgent.Size = new System.Drawing.Size(355, 20);
            this.lblInfoAgent.TabIndex = 27;
            this.lblInfoAgent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNumeroAgentt
            // 
            this.txtNumeroAgentt.Location = new System.Drawing.Point(170, 37);
            this.txtNumeroAgentt.Name = "txtNumeroAgentt";
            this.txtNumeroAgentt.Size = new System.Drawing.Size(128, 22);
            this.txtNumeroAgentt.TabIndex = 26;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(30, 40);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(116, 16);
            this.label14.TabIndex = 0;
            this.label14.Text = "Numero agent : ";
            // 
            // btnRechercheAgent
            // 
            this.btnRechercheAgent.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnRechercheAgent.Location = new System.Drawing.Point(310, 78);
            this.btnRechercheAgent.Name = "btnRechercheAgent";
            this.btnRechercheAgent.Size = new System.Drawing.Size(109, 32);
            this.btnRechercheAgent.TabIndex = 14;
            this.btnRechercheAgent.Text = "Rechercher";
            this.btnRechercheAgent.UseVisualStyleBackColor = false;
            this.btnRechercheAgent.Click += new System.EventHandler(this.btnRechercheAgent_Click);
            // 
            // frmUtilisateur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1389, 652);
            this.Controls.Add(this.gridAgent);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.gridMaison);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Name = "frmUtilisateur";
            this.Text = "frmUtilisateur";
            this.Load += new System.EventHandler(this.frmUtilisateur_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMaison)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAgent)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        private void gridMaison_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRechercheMaison;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtVille;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtModele;
        private System.Windows.Forms.Button btnDernier;
        private System.Windows.Forms.Button btnSuivant;
        private System.Windows.Forms.Button btnPremier;
        private System.Windows.Forms.Button btnPrecedent;
        private System.Windows.Forms.TextBox txtProvince;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView gridMaison;
        private System.Windows.Forms.ComboBox combModele;
        private System.Windows.Forms.TextBox txtNumeroAgent;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gridAgent;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.Button btnDernierr;
        private System.Windows.Forms.Button btnSuivantt;
        private System.Windows.Forms.Button btnPremierr;
        private System.Windows.Forms.Button btnPrecedentt;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtNumeroAgenttt;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtNumeroAgentt;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnRechercheAgent;
        private System.Windows.Forms.Label lblInfoMaison;
        private System.Windows.Forms.Label lblInfoAgent;
    }
}