namespace ProjetRemaxPartie2_Silly
{
    partial class frmPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.demarrerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agentsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.maisonsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agentsToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.propreClientsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.propreMaisonsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grpConnexion = new System.Windows.Forms.GroupBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.btnConnexionAdmin = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnConnexionUtilisateur = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.menuStrip2.SuspendLayout();
            this.grpConnexion.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(826, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.demarrerToolStripMenuItem,
            this.agentsToolStripMenuItem2});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(826, 28);
            this.menuStrip2.TabIndex = 2;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // demarrerToolStripMenuItem
            // 
            this.demarrerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agentsToolStripMenuItem,
            this.maisonsToolStripMenuItem,
            this.clientsToolStripMenuItem});
            this.demarrerToolStripMenuItem.Name = "demarrerToolStripMenuItem";
            this.demarrerToolStripMenuItem.Size = new System.Drawing.Size(121, 24);
            this.demarrerToolStripMenuItem.Text = "Administrateur";
            // 
            // agentsToolStripMenuItem
            // 
            this.agentsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adminToolStripMenuItem,
            this.agentsToolStripMenuItem1});
            this.agentsToolStripMenuItem.Name = "agentsToolStripMenuItem";
            this.agentsToolStripMenuItem.Size = new System.Drawing.Size(156, 26);
            this.agentsToolStripMenuItem.Text = "Employes";
            this.agentsToolStripMenuItem.Click += new System.EventHandler(this.agentsToolStripMenuItem_Click);
            // 
            // adminToolStripMenuItem
            // 
            this.adminToolStripMenuItem.Name = "adminToolStripMenuItem";
            this.adminToolStripMenuItem.Size = new System.Drawing.Size(138, 26);
            this.adminToolStripMenuItem.Text = "Admin";
            this.adminToolStripMenuItem.Click += new System.EventHandler(this.adminToolStripMenuItem_Click);
            // 
            // agentsToolStripMenuItem1
            // 
            this.agentsToolStripMenuItem1.Name = "agentsToolStripMenuItem1";
            this.agentsToolStripMenuItem1.Size = new System.Drawing.Size(138, 26);
            this.agentsToolStripMenuItem1.Text = "Agents";
            this.agentsToolStripMenuItem1.Click += new System.EventHandler(this.agentsToolStripMenuItem1_Click);
            // 
            // maisonsToolStripMenuItem
            // 
            this.maisonsToolStripMenuItem.Name = "maisonsToolStripMenuItem";
            this.maisonsToolStripMenuItem.Size = new System.Drawing.Size(156, 26);
            this.maisonsToolStripMenuItem.Text = "Maisons";
            this.maisonsToolStripMenuItem.Click += new System.EventHandler(this.maisonsToolStripMenuItem_Click);
            // 
            // clientsToolStripMenuItem
            // 
            this.clientsToolStripMenuItem.Name = "clientsToolStripMenuItem";
            this.clientsToolStripMenuItem.Size = new System.Drawing.Size(156, 26);
            this.clientsToolStripMenuItem.Text = "Clients";
            this.clientsToolStripMenuItem.Click += new System.EventHandler(this.clientsToolStripMenuItem_Click);
            // 
            // agentsToolStripMenuItem2
            // 
            this.agentsToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.propreClientsToolStripMenuItem,
            this.propreMaisonsToolStripMenuItem});
            this.agentsToolStripMenuItem2.Name = "agentsToolStripMenuItem2";
            this.agentsToolStripMenuItem2.Size = new System.Drawing.Size(63, 24);
            this.agentsToolStripMenuItem2.Text = "Agent";
            this.agentsToolStripMenuItem2.Click += new System.EventHandler(this.agentsToolStripMenuItem2_Click);
            // 
            // propreClientsToolStripMenuItem
            // 
            this.propreClientsToolStripMenuItem.Name = "propreClientsToolStripMenuItem";
            this.propreClientsToolStripMenuItem.Size = new System.Drawing.Size(194, 26);
            this.propreClientsToolStripMenuItem.Text = "Propre clients";
            this.propreClientsToolStripMenuItem.Click += new System.EventHandler(this.propreClientsToolStripMenuItem_Click);
            // 
            // propreMaisonsToolStripMenuItem
            // 
            this.propreMaisonsToolStripMenuItem.Name = "propreMaisonsToolStripMenuItem";
            this.propreMaisonsToolStripMenuItem.Size = new System.Drawing.Size(194, 26);
            this.propreMaisonsToolStripMenuItem.Text = "Propre maisons";
            this.propreMaisonsToolStripMenuItem.Click += new System.EventHandler(this.propreMaisonsToolStripMenuItem_Click);
            // 
            // grpConnexion
            // 
            this.grpConnexion.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.grpConnexion.Controls.Add(this.txtPassword);
            this.grpConnexion.Controls.Add(this.txtId);
            this.grpConnexion.Controls.Add(this.btnConnexionAdmin);
            this.grpConnexion.Controls.Add(this.label2);
            this.grpConnexion.Controls.Add(this.label1);
            this.grpConnexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConnexion.Location = new System.Drawing.Point(186, 108);
            this.grpConnexion.Name = "grpConnexion";
            this.grpConnexion.Size = new System.Drawing.Size(332, 163);
            this.grpConnexion.TabIndex = 3;
            this.grpConnexion.TabStop = false;
            this.grpConnexion.Text = "Identification admin";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(118, 83);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(100, 22);
            this.txtPassword.TabIndex = 4;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(118, 39);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 22);
            this.txtId.TabIndex = 3;
            // 
            // btnConnexionAdmin
            // 
            this.btnConnexionAdmin.BackColor = System.Drawing.SystemColors.Info;
            this.btnConnexionAdmin.Location = new System.Drawing.Point(219, 114);
            this.btnConnexionAdmin.Name = "btnConnexionAdmin";
            this.btnConnexionAdmin.Size = new System.Drawing.Size(107, 27);
            this.btnConnexionAdmin.TabIndex = 2;
            this.btnConnexionAdmin.Text = "Connexion";
            this.btnConnexionAdmin.UseVisualStyleBackColor = false;
            this.btnConnexionAdmin.Click += new System.EventHandler(this.btnConnexionAdmin_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID :";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.groupBox1.Controls.Add(this.btnConnexionUtilisateur);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(78, 338);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Utilisateur simple";
            // 
            // btnConnexionUtilisateur
            // 
            this.btnConnexionUtilisateur.BackColor = System.Drawing.SystemColors.Info;
            this.btnConnexionUtilisateur.Location = new System.Drawing.Point(87, 46);
            this.btnConnexionUtilisateur.Name = "btnConnexionUtilisateur";
            this.btnConnexionUtilisateur.Size = new System.Drawing.Size(107, 35);
            this.btnConnexionUtilisateur.TabIndex = 3;
            this.btnConnexionUtilisateur.Text = "Ici";
            this.btnConnexionUtilisateur.UseVisualStyleBackColor = false;
            this.btnConnexionUtilisateur.Click += new System.EventHandler(this.btnConnexionUtilisateur_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(75, 315);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(385, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Vous voulez juste rechercher une maison ou un agent ?";
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(826, 475);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpConnexion);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmPrincipal";
            this.Text = "frmPrincipal";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.grpConnexion.ResumeLayout(false);
            this.grpConnexion.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem demarrerToolStripMenuItem;
        private System.Windows.Forms.GroupBox grpConnexion;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Button btnConnexionAdmin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ToolStripMenuItem maisonsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agentsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem agentsToolStripMenuItem2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnConnexionUtilisateur;
        private System.Windows.Forms.ToolStripMenuItem propreClientsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem propreMaisonsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientsToolStripMenuItem;
    }
}