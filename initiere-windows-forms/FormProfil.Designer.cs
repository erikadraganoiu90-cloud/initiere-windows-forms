namespace initiere_windows_forms
{
    partial class FormProfil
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
            labelNumeNou = new Label();
            txtNume = new TextBox();
            labelParolaNoua = new Label();
            labelConfirmareParola = new Label();
            txtParolaNoua = new TextBox();
            txtConfirmaParola = new TextBox();
            chkArataParola = new CheckBox();
            btnSalveaza = new Button();
            btnAnuleaza = new Button();
            SuspendLayout();
            // 
            // labelNumeNou
            // 
            labelNumeNou.AutoSize = true;
            labelNumeNou.Location = new Point(42, 41);
            labelNumeNou.Name = "labelNumeNou";
            labelNumeNou.Size = new Size(49, 20);
            labelNumeNou.TabIndex = 0;
            labelNumeNou.Text = "Nume";
            // 
            // txtNume
            // 
            txtNume.Location = new Point(42, 64);
            txtNume.Name = "txtNume";
            txtNume.ReadOnly = true;
            txtNume.Size = new Size(125, 27);
            txtNume.TabIndex = 1;
            // 
            // labelParolaNoua
            // 
            labelParolaNoua.AutoSize = true;
            labelParolaNoua.Location = new Point(42, 126);
            labelParolaNoua.Name = "labelParolaNoua";
            labelParolaNoua.Size = new Size(87, 20);
            labelParolaNoua.TabIndex = 2;
            labelParolaNoua.Text = "Parolă nouă";
            // 
            // labelConfirmareParola
            // 
            labelConfirmareParola.AutoSize = true;
            labelConfirmareParola.Location = new Point(42, 206);
            labelConfirmareParola.Name = "labelConfirmareParola";
            labelConfirmareParola.Size = new Size(117, 20);
            labelConfirmareParola.TabIndex = 3;
            labelConfirmareParola.Text = "Confirmă parola";
            // 
            // txtParolaNoua
            // 
            txtParolaNoua.Location = new Point(42, 159);
            txtParolaNoua.Name = "txtParolaNoua";
            txtParolaNoua.Size = new Size(125, 27);
            txtParolaNoua.TabIndex = 4;
            txtParolaNoua.UseSystemPasswordChar = true;
            // 
            // txtConfirmaParola
            // 
            txtConfirmaParola.Location = new Point(42, 239);
            txtConfirmaParola.Name = "txtConfirmaParola";
            txtConfirmaParola.Size = new Size(125, 27);
            txtConfirmaParola.TabIndex = 5;
            txtConfirmaParola.UseSystemPasswordChar = true;
            // 
            // chkArataParola
            // 
            chkArataParola.AutoSize = true;
            chkArataParola.Location = new Point(42, 298);
            chkArataParola.Name = "chkArataParola";
            chkArataParola.Size = new Size(114, 24);
            chkArataParola.TabIndex = 6;
            chkArataParola.Text = "Arată parola";
            chkArataParola.UseVisualStyleBackColor = true;
            chkArataParola.CheckedChanged += chkArataParola_CheckedChanged;
            // 
            // btnSalveaza
            // 
            btnSalveaza.Location = new Point(163, 342);
            btnSalveaza.Name = "btnSalveaza";
            btnSalveaza.Size = new Size(94, 29);
            btnSalveaza.TabIndex = 7;
            btnSalveaza.Text = "OK";
            btnSalveaza.UseVisualStyleBackColor = true;
            // 
            // btnAnuleaza
            // 
            btnAnuleaza.Location = new Point(292, 342);
            btnAnuleaza.Name = "btnAnuleaza";
            btnAnuleaza.Size = new Size(94, 29);
            btnAnuleaza.TabIndex = 8;
            btnAnuleaza.Text = "Anulează";
            btnAnuleaza.UseVisualStyleBackColor = true;
            // 
            // FormProfil
            // 
            AcceptButton = btnSalveaza;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnAnuleaza;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnuleaza);
            Controls.Add(btnSalveaza);
            Controls.Add(chkArataParola);
            Controls.Add(txtConfirmaParola);
            Controls.Add(txtParolaNoua);
            Controls.Add(labelConfirmareParola);
            Controls.Add(labelParolaNoua);
            Controls.Add(txtNume);
            Controls.Add(labelNumeNou);
            Name = "FormProfil";
            Text = "Profil";
            Load += FormProfil_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelNumeNou;
        private TextBox txtNume;
        private Label labelParolaNoua;
        private Label labelConfirmareParola;
        private TextBox txtParolaNoua;
        private TextBox txtConfirmaParola;
        private CheckBox chkArataParola;
        private Button btnSalveaza;
        private Button btnAnuleaza;
    }
}