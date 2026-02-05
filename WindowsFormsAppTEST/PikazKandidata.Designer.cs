namespace WindowsFormsAppTEST
{
    partial class PikazKandidata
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.imeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.prezimeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pozicijaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lstKandidati = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnTrazi = new System.Windows.Forms.Button();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.imeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(95, 26);
            // 
            // imeToolStripMenuItem
            // 
            this.imeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.prezimeToolStripMenuItem});
            this.imeToolStripMenuItem.Name = "imeToolStripMenuItem";
            this.imeToolStripMenuItem.Size = new System.Drawing.Size(94, 22);
            this.imeToolStripMenuItem.Text = "Ime";
            // 
            // prezimeToolStripMenuItem
            // 
            this.prezimeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pozicijaToolStripMenuItem});
            this.prezimeToolStripMenuItem.Name = "prezimeToolStripMenuItem";
            this.prezimeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.prezimeToolStripMenuItem.Text = "Prezime";
            // 
            // pozicijaToolStripMenuItem
            // 
            this.pozicijaToolStripMenuItem.Name = "pozicijaToolStripMenuItem";
            this.pozicijaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.pozicijaToolStripMenuItem.Text = "Pozicija";
            // 
            // lstKandidati
            // 
            this.lstKandidati.FormattingEnabled = true;
            this.lstKandidati.Location = new System.Drawing.Point(15, 67);
            this.lstKandidati.Name = "lstKandidati";
            this.lstKandidati.Size = new System.Drawing.Size(180, 160);
            this.lstKandidati.TabIndex = 2;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(92, 41);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ime ili pozicija:";
            // 
            // btnTrazi
            // 
            this.btnTrazi.Location = new System.Drawing.Point(117, 233);
            this.btnTrazi.Name = "btnTrazi";
            this.btnTrazi.Size = new System.Drawing.Size(75, 23);
            this.btnTrazi.TabIndex = 5;
            this.btnTrazi.Text = "Trazi";
            this.btnTrazi.UseVisualStyleBackColor = true;
            // 
            // PikazKandidata
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTrazi);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lstKandidati);
            this.Name = "PikazKandidata";
            this.Text = "PrikazKandidata";
            this.Load += new System.EventHandler(this.PikazKandidata_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem imeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem prezimeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pozicijaToolStripMenuItem;
        private System.Windows.Forms.ListBox lstKandidati;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTrazi;
    }
}