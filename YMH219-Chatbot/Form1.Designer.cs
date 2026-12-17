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
            rtbSohbet = new RichTextBox();
            pnlAlt = new Panel();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            pnlAlt.SuspendLayout();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            // 
            // rtbSohbet
            // 
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.None;
            rtbSohbet.Dock = DockStyle.Fill;
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.ReadOnly = true;
            rtbSohbet.TabIndex = 2;
            rtbSohbet.TabStop = false;
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Location = new Point(0, 456);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Dock = DockStyle.Bottom;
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
            durumCubugu.Location = new Point(0, 538);
            durumCubugu.Size = new Size(800, 22);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.TabIndex = 3;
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
            ClientSize = new Size(800, 560);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(durumCubugu);
            MinimumSize = new Size(640, 420);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbSohbet;
        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
    }
}
