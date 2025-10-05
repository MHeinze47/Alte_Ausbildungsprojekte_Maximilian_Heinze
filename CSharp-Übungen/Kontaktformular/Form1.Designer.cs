
namespace Kontaktformular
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
            this.rbFrau = new System.Windows.Forms.RadioButton();
            this.rbHerr = new System.Windows.Forms.RadioButton();
            this.gbAnrede = new System.Windows.Forms.GroupBox();
            this.gbAdresse = new System.Windows.Forms.GroupBox();
            this.tbWohnort = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPLZ = new System.Windows.Forms.TextBox();
            this.tbHausnummer = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbStraße = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbVorname = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbNachname = new System.Windows.Forms.TextBox();
            this.bSpeichern = new System.Windows.Forms.Button();
            this.bAbbrechen = new System.Windows.Forms.Button();
            this.bLoeschen = new System.Windows.Forms.Button();
            this.gbAnrede.SuspendLayout();
            this.gbAdresse.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbFrau
            // 
            this.rbFrau.AutoSize = true;
            this.rbFrau.Checked = true;
            this.rbFrau.Location = new System.Drawing.Point(51, 34);
            this.rbFrau.Name = "rbFrau";
            this.rbFrau.Size = new System.Drawing.Size(48, 19);
            this.rbFrau.TabIndex = 0;
            this.rbFrau.TabStop = true;
            this.rbFrau.Text = "Frau";
            this.rbFrau.UseVisualStyleBackColor = true;
            // 
            // rbHerr
            // 
            this.rbHerr.AutoSize = true;
            this.rbHerr.Location = new System.Drawing.Point(211, 34);
            this.rbHerr.Name = "rbHerr";
            this.rbHerr.Size = new System.Drawing.Size(48, 19);
            this.rbHerr.TabIndex = 1;
            this.rbHerr.Text = "Herr";
            this.rbHerr.UseVisualStyleBackColor = false;
            this.rbHerr.CheckedChanged += new System.EventHandler(this.rbHerr_CheckedChanged);
            // 
            // gbAnrede
            // 
            this.gbAnrede.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.gbAnrede.Controls.Add(this.rbFrau);
            this.gbAnrede.Controls.Add(this.rbHerr);
            this.gbAnrede.Location = new System.Drawing.Point(38, 21);
            this.gbAnrede.Name = "gbAnrede";
            this.gbAnrede.Size = new System.Drawing.Size(311, 78);
            this.gbAnrede.TabIndex = 2;
            this.gbAnrede.TabStop = false;
            this.gbAnrede.Text = "Anrede";
            this.gbAnrede.Enter += new System.EventHandler(this.gbAnrede_Enter);
            // 
            // gbAdresse
            // 
            this.gbAdresse.Controls.Add(this.tbWohnort);
            this.gbAdresse.Controls.Add(this.label4);
            this.gbAdresse.Controls.Add(this.tbPLZ);
            this.gbAdresse.Controls.Add(this.tbHausnummer);
            this.gbAdresse.Controls.Add(this.label3);
            this.gbAdresse.Controls.Add(this.tbStraße);
            this.gbAdresse.Controls.Add(this.label2);
            this.gbAdresse.Controls.Add(this.tbVorname);
            this.gbAdresse.Controls.Add(this.label1);
            this.gbAdresse.Controls.Add(this.tbNachname);
            this.gbAdresse.Location = new System.Drawing.Point(38, 130);
            this.gbAdresse.Name = "gbAdresse";
            this.gbAdresse.Size = new System.Drawing.Size(311, 216);
            this.gbAdresse.TabIndex = 3;
            this.gbAdresse.TabStop = false;
            this.gbAdresse.Text = "Adresse";
            this.gbAdresse.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // tbWohnort
            // 
            this.tbWohnort.Location = new System.Drawing.Point(92, 166);
            this.tbWohnort.Name = "tbWohnort";
            this.tbWohnort.Size = new System.Drawing.Size(203, 23);
            this.tbWohnort.TabIndex = 13;
            this.tbWohnort.TextChanged += new System.EventHandler(this.tbWohnort_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Wohnort";
            // 
            // tbPLZ
            // 
            this.tbPLZ.Location = new System.Drawing.Point(6, 166);
            this.tbPLZ.Name = "tbPLZ";
            this.tbPLZ.Size = new System.Drawing.Size(65, 23);
            this.tbPLZ.TabIndex = 11;
            this.tbPLZ.TextChanged += new System.EventHandler(this.tbPLZ_TextChanged);
            this.tbPLZ.Leave += new System.EventHandler(this.tbPLZ_Leave);
            this.tbPLZ.Validating += new System.ComponentModel.CancelEventHandler(this.tbPLZ_Validating);
            this.tbPLZ.Validated += new System.EventHandler(this.tbPLZ_Validated);
            // 
            // tbHausnummer
            // 
            this.tbHausnummer.Location = new System.Drawing.Point(253, 107);
            this.tbHausnummer.Name = "tbHausnummer";
            this.tbHausnummer.Size = new System.Drawing.Size(42, 23);
            this.tbHausnummer.TabIndex = 10;
            this.tbHausnummer.TextChanged += new System.EventHandler(this.tbHausnummer_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "Straße";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tbStraße
            // 
            this.tbStraße.Location = new System.Drawing.Point(6, 107);
            this.tbStraße.Name = "tbStraße";
            this.tbStraße.Size = new System.Drawing.Size(229, 23);
            this.tbStraße.TabIndex = 8;
            this.tbStraße.TextChanged += new System.EventHandler(this.tbStraße_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(160, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "Vorname";
            // 
            // tbVorname
            // 
            this.tbVorname.Location = new System.Drawing.Point(160, 49);
            this.tbVorname.Name = "tbVorname";
            this.tbVorname.Size = new System.Drawing.Size(135, 23);
            this.tbVorname.TabIndex = 6;
            this.tbVorname.TextChanged += new System.EventHandler(this.tbVorname_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nachname";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tbNachname
            // 
            this.tbNachname.Location = new System.Drawing.Point(6, 49);
            this.tbNachname.Name = "tbNachname";
            this.tbNachname.Size = new System.Drawing.Size(135, 23);
            this.tbNachname.TabIndex = 4;
            // 
            // bSpeichern
            // 
            this.bSpeichern.Location = new System.Drawing.Point(63, 362);
            this.bSpeichern.Name = "bSpeichern";
            this.bSpeichern.Size = new System.Drawing.Size(74, 26);
            this.bSpeichern.TabIndex = 14;
            this.bSpeichern.Text = "Speichern";
            this.bSpeichern.UseVisualStyleBackColor = true;
            this.bSpeichern.Click += new System.EventHandler(this.bSpeichern_Click);
            // 
            // bAbbrechen
            // 
            this.bAbbrechen.Location = new System.Drawing.Point(249, 362);
            this.bAbbrechen.Name = "bAbbrechen";
            this.bAbbrechen.Size = new System.Drawing.Size(74, 26);
            this.bAbbrechen.TabIndex = 15;
            this.bAbbrechen.Text = "Abbrechen";
            this.bAbbrechen.UseVisualStyleBackColor = true;
            this.bAbbrechen.Click += new System.EventHandler(this.bAbbrechen_Click);
            // 
            // bLoeschen
            // 
            this.bLoeschen.Location = new System.Drawing.Point(155, 362);
            this.bLoeschen.Name = "bLoeschen";
            this.bLoeschen.Size = new System.Drawing.Size(74, 26);
            this.bLoeschen.TabIndex = 16;
            this.bLoeschen.Text = "Löschen";
            this.bLoeschen.UseVisualStyleBackColor = true;
            this.bLoeschen.Click += new System.EventHandler(this.bLoeschen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 418);
            this.Controls.Add(this.bLoeschen);
            this.Controls.Add(this.bAbbrechen);
            this.Controls.Add(this.bSpeichern);
            this.Controls.Add(this.gbAdresse);
            this.Controls.Add(this.gbAnrede);
            this.Name = "Form1";
            this.Text = "Kontaktformular";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbAnrede.ResumeLayout(false);
            this.gbAnrede.PerformLayout();
            this.gbAdresse.ResumeLayout(false);
            this.gbAdresse.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton rbFrau;
        private System.Windows.Forms.RadioButton rbHerr;
        private System.Windows.Forms.GroupBox gbAnrede;
        private System.Windows.Forms.GroupBox gbAdresse;
        private System.Windows.Forms.TextBox tbNachname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbHausnummer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbStraße;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbVorname;
        private System.Windows.Forms.TextBox tbWohnort;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbPLZ;
        private System.Windows.Forms.Button bSpeichern;
        private System.Windows.Forms.Button bAbbrechen;
        private System.Windows.Forms.Button bLoeschen;
    }
}

