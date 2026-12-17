namespace YMH219_Chatbot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSol = new Panel();
            lstSohbetler = new ListBox();
            pnlSolAlt = new Panel();
            chkArsiv = new CheckBox();
            btnArsivle = new Button();
            btnSil = new Button();
            btnYeniSohbet = new Button();
            pnlYeniBosluk = new Panel();
            pnlUst = new Panel();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnKaydet = new Button();
            btnYukle = new Button();
            btnTemizle = new Button();
            lblRol = new Label();
            txtRol = new TextBox();
            rtbSohbet = new RichTextBox();
            pnlAlt = new Panel();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            durumCubugu = new StatusStrip();
            cmsSohbet = new ContextMenuStrip(components);
            tsmiYenidenAdlandir = new ToolStripMenuItem();
            tsmiArsivle = new ToolStripMenuItem();
            tsmiSil = new ToolStripMenuItem();
            lblDurum = new ToolStripStatusLabel();
            pnlSol.SuspendLayout();
            pnlSolAlt.SuspendLayout();
            pnlYeniBosluk.SuspendLayout();
            pnlUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            durumCubugu.SuspendLayout();
            cmsSohbet.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.Controls.Add(lstSohbetler);
            pnlSol.Controls.Add(pnlSolAlt);
            pnlSol.Controls.Add(pnlYeniBosluk);
            pnlSol.Controls.Add(btnYeniSohbet);
            pnlSol.Padding = new Padding(8, 10, 8, 4);
            pnlSol.Name = "pnlSol";
            pnlSol.BackColor = Color.FromArgb(243, 244, 246);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Size = new Size(240, 538);
            pnlSol.TabIndex = 1;
            // 
            // lstSohbetler
            // 
            lstSohbetler.Name = "lstSohbetler";
            lstSohbetler.BackColor = Color.FromArgb(243, 244, 246);
            lstSohbetler.BorderStyle = BorderStyle.None;
            lstSohbetler.ContextMenuStrip = cmsSohbet;
            lstSohbetler.Dock = DockStyle.Fill;
            lstSohbetler.Font = new Font("Segoe UI", 10F);
            lstSohbetler.IntegralHeight = false;
            lstSohbetler.ItemHeight = 17;
            lstSohbetler.Location = new Point(8, 52);
            lstSohbetler.MouseDown += lstSohbetler_MouseDown;
            lstSohbetler.SelectedIndexChanged += lstSohbetler_SelectedIndexChanged;
            lstSohbetler.Size = new Size(224, 412);
            lstSohbetler.TabIndex = 1;
            // 
            // pnlSolAlt
            // 
            pnlSolAlt.Controls.Add(chkArsiv);
            pnlSolAlt.Controls.Add(btnArsivle);
            pnlSolAlt.Controls.Add(btnSil);
            pnlSolAlt.Name = "pnlSolAlt";
            pnlSolAlt.Dock = DockStyle.Bottom;
            pnlSolAlt.Location = new Point(8, 464);
            pnlSolAlt.Size = new Size(224, 74);
            pnlSolAlt.TabIndex = 2;
            // 
            // chkArsiv
            // 
            chkArsiv.Name = "chkArsiv";
            chkArsiv.AutoSize = true;
            chkArsiv.CheckedChanged += chkArsiv_CheckedChanged;
            chkArsiv.Location = new Point(2, 8);
            chkArsiv.TabIndex = 0;
            chkArsiv.Text = "Arşivlenenleri göster";
            chkArsiv.UseVisualStyleBackColor = true;
            // 
            // btnArsivle
            // 
            btnArsivle.Name = "btnArsivle";
            btnArsivle.Click += btnArsivle_Click;
            btnArsivle.Location = new Point(0, 36);
            btnArsivle.Size = new Size(108, 28);
            btnArsivle.TabIndex = 1;
            btnArsivle.Text = "Arşivle";
            btnArsivle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Name = "btnSil";
            btnSil.Click += btnSil_Click;
            btnSil.Location = new Point(116, 36);
            btnSil.Size = new Size(108, 28);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnYeniSohbet
            // 
            btnYeniSohbet.Name = "btnYeniSohbet";
            btnYeniSohbet.Click += btnYeniSohbet_Click;
            btnYeniSohbet.Dock = DockStyle.Top;
            btnYeniSohbet.Location = new Point(8, 10);
            btnYeniSohbet.Size = new Size(224, 36);
            btnYeniSohbet.TabIndex = 0;
            btnYeniSohbet.Text = "+ Yeni sohbet";
            btnYeniSohbet.UseVisualStyleBackColor = true;
            // 
            // pnlYeniBosluk
            // 
            pnlYeniBosluk.Name = "pnlYeniBosluk";
            pnlYeniBosluk.Dock = DockStyle.Top;
            pnlYeniBosluk.Location = new Point(8, 46);
            pnlYeniBosluk.Size = new Size(224, 6);
            pnlYeniBosluk.TabIndex = 3;
            // 
            // pnlUst
            // 
            pnlUst.Controls.Add(lblModel);
            pnlUst.Controls.Add(cmbModel);
            pnlUst.Controls.Add(btnKaydet);
            pnlUst.Controls.Add(btnYukle);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Controls.Add(lblRol);
            pnlUst.Controls.Add(txtRol);
            pnlUst.Name = "pnlUst";
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(240, 0);
            pnlUst.Size = new Size(800, 78);
            pnlUst.TabIndex = 2;
            // 
            // lblModel
            // 
            lblModel.Name = "lblModel";
            lblModel.AutoSize = true;
            lblModel.Location = new Point(12, 15);
            lblModel.TabIndex = 0;
            lblModel.Text = "Model:";
            // 
            // cmbModel
            // 
            cmbModel.Name = "cmbModel";
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Location = new Point(80, 11);
            cmbModel.Size = new Size(200, 23);
            cmbModel.TabIndex = 1;
            // 
            // btnKaydet
            // 
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Click += btnKaydet_Click;
            btnKaydet.Location = new Point(464, 10);
            btnKaydet.Size = new Size(100, 27);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Dışa aktar";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnYukle
            // 
            btnYukle.Name = "btnYukle";
            btnYukle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYukle.Click += btnYukle_Click;
            btnYukle.Location = new Point(576, 10);
            btnYukle.Size = new Size(100, 27);
            btnYukle.TabIndex = 3;
            btnYukle.Text = "İçe aktar";
            btnYukle.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTemizle.Click += btnTemizle_Click;
            btnTemizle.Location = new Point(688, 10);
            btnTemizle.Size = new Size(100, 27);
            btnTemizle.TabIndex = 4;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // lblRol
            // 
            lblRol.Name = "lblRol";
            lblRol.AutoSize = true;
            lblRol.Location = new Point(12, 49);
            lblRol.TabIndex = 5;
            lblRol.Text = "Bot rolü:";
            // 
            // txtRol
            // 
            txtRol.Name = "txtRol";
            txtRol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRol.Location = new Point(80, 45);
            txtRol.Size = new Size(708, 23);
            txtRol.TabIndex = 6;
            // 
            // rtbSohbet
            // 
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.None;
            rtbSohbet.Dock = DockStyle.Fill;
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.Location = new Point(240, 78);
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(800, 378);
            rtbSohbet.TabIndex = 3;
            rtbSohbet.TabStop = false;
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(240, 456);
            pnlAlt.Size = new Size(800, 82);
            pnlAlt.TabIndex = 0;
            // 
            // txtMesaj
            // 
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            txtMesaj.Location = new Point(12, 10);
            txtMesaj.Multiline = true;
            txtMesaj.PlaceholderText = "Mesajınızı yazın (Enter: gönder, Shift+Enter: yeni satır)";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(664, 62);
            txtMesaj.TabIndex = 0;
            // 
            // btnGonder
            // 
            btnGonder.Name = "btnGonder";
            btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnGonder.Click += btnGonder_Click;
            btnGonder.Location = new Point(688, 10);
            btnGonder.Size = new Size(100, 62);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // durumCubugu
            // 
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum });
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Location = new Point(0, 538);
            durumCubugu.Size = new Size(1040, 22);
            durumCubugu.TabIndex = 4;
            // 
            // cmsSohbet
            // 
            cmsSohbet.Items.AddRange(new ToolStripItem[] { tsmiYenidenAdlandir, tsmiArsivle, tsmiSil });
            cmsSohbet.Size = new Size(170, 70);
            cmsSohbet.Name = "cmsSohbet";
            cmsSohbet.Opening += cmsSohbet_Opening;
            // 
            // tsmiYenidenAdlandir
            // 
            tsmiYenidenAdlandir.Name = "tsmiYenidenAdlandir";
            tsmiYenidenAdlandir.Size = new Size(169, 22);
            tsmiYenidenAdlandir.Text = "Yeniden adlandır";
            tsmiYenidenAdlandir.Click += tsmiYenidenAdlandir_Click;
            // 
            // tsmiArsivle
            // 
            tsmiArsivle.Name = "tsmiArsivle";
            tsmiArsivle.Size = new Size(169, 22);
            tsmiArsivle.Text = "Arşivle";
            tsmiArsivle.Click += btnArsivle_Click;
            // 
            // tsmiSil
            // 
            tsmiSil.Name = "tsmiSil";
            tsmiSil.Size = new Size(169, 22);
            tsmiSil.Text = "Sil";
            tsmiSil.Click += btnSil_Click;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 560);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlUst);
            Controls.Add(pnlAlt);
            Controls.Add(pnlSol);
            Controls.Add(durumCubugu);
            MinimumSize = new Size(860, 420);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            pnlSol.ResumeLayout(false);
            pnlSol.PerformLayout();
            pnlSolAlt.ResumeLayout(false);
            pnlSolAlt.PerformLayout();
            pnlYeniBosluk.ResumeLayout(false);
            pnlYeniBosluk.PerformLayout();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            cmsSohbet.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSol;
        private ListBox lstSohbetler;
        private Panel pnlSolAlt;
        private CheckBox chkArsiv;
        private Button btnArsivle;
        private Button btnSil;
        private Button btnYeniSohbet;
        private Panel pnlYeniBosluk;
        private Panel pnlUst;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnKaydet;
        private Button btnYukle;
        private Button btnTemizle;
        private Label lblRol;
        private TextBox txtRol;
        private RichTextBox rtbSohbet;
        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private StatusStrip durumCubugu;
        private ContextMenuStrip cmsSohbet;
        private ToolStripMenuItem tsmiYenidenAdlandir;
        private ToolStripMenuItem tsmiArsivle;
        private ToolStripMenuItem tsmiSil;
        private ToolStripStatusLabel lblDurum;
    }
}
