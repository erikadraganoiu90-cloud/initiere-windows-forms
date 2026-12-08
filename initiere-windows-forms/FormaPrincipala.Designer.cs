namespace initiere_windows_forms
{
    partial class FormaPrincipala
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
            components = new System.ComponentModel.Container();
            lblSalut = new Label();
            lblNume = new Label();
            lblEmail = new Label();
            lblVarsta = new Label();
            btnSterge = new Button();
            txtPrenume = new TextBox();
            btnAdauga = new Button();
            tabPage5 = new TabPage();
            tabPage4 = new TabPage();
            tabPage3 = new TabPage();
            tabPage2 = new TabPage();
            tabPage1 = new TabPage();
            cmbFiltru = new ComboBox();
            lstStudenti = new ListBox();
            TabControlPrincipal = new TabControl();
            tabPageStudenti = new TabPage();
            tabPageCursuri = new TabPage();
            dgvCursuri = new DataGridView();
            tabPageOptiuni = new TabPage();
            grpFundal = new GroupBox();
            rbFundalGalben = new RadioButton();
            rbFundalAlb = new RadioButton();
            grpCuloare = new GroupBox();
            rbAlbastru = new RadioButton();
            rbRosu = new RadioButton();
            rbNegru = new RadioButton();
            chkItalic = new CheckBox();
            chkBold = new CheckBox();
            lblProba = new Label();
            tabPageInscriere = new TabPage();
            btnInscrieMa = new Button();
            lblValoareLocuriDorite = new Label();
            lblLocuriOcupateText = new Label();
            lblLocuriOcupate = new Label();
            lblCurs = new Label();
            prgLocuriOcupate = new ProgressBar();
            lblLocuriDorite = new Label();
            trkLocuriDorite = new TrackBar();
            lblDataInscrierii = new Label();
            dtpDataInscrierii = new DateTimePicker();
            lblVarstaInscriere = new Label();
            nudVarsta = new NumericUpDown();
            cmbCurs = new ComboBox();
            tabPagePozaSiCeas = new TabPage();
            btnAlegePoza = new Button();
            chkCeasPornit = new CheckBox();
            lblCeas = new Label();
            pictureBoxPoza = new PictureBox();
            contToolStripMenuItem = new ToolStripMenuItem();
            ProfilToolStripMenuItem = new ToolStripMenuItem();
            IesireToolStripMenuItem = new ToolStripMenuItem();
            fisierToolStripMenuItem = new ToolStripMenuItem();
            NavigareToolStripMenuItem = new ToolStripMenuItem();
            studentiToolStripMenuItem = new ToolStripMenuItem();
            cursuriToolStripMenuItem = new ToolStripMenuItem();
            optiuniToolStripMenuItem = new ToolStripMenuItem();
            inscriereToolStripMenuItem = new ToolStripMenuItem();
            pozaSiCeasToolStripMenuItem = new ToolStripMenuItem();
            exercitiiToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            timer1 = new System.Windows.Forms.Timer(components);
            ofdCoperta = new OpenFileDialog();
            TabControlPrincipal.SuspendLayout();
            tabPageStudenti.SuspendLayout();
            tabPageCursuri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCursuri).BeginInit();
            tabPageOptiuni.SuspendLayout();
            grpFundal.SuspendLayout();
            grpCuloare.SuspendLayout();
            tabPageInscriere.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkLocuriDorite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVarsta).BeginInit();
            tabPagePozaSiCeas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPoza).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblSalut
            // 
            lblSalut.AutoSize = true;
            lblSalut.Location = new Point(16, 48);
            lblSalut.Name = "lblSalut";
            lblSalut.Size = new Size(42, 20);
            lblSalut.TabIndex = 2;
            lblSalut.Text = "Salut";
            // 
            // lblNume
            // 
            lblNume.AutoSize = true;
            lblNume.Location = new Point(584, 76);
            lblNume.Name = "lblNume";
            lblNume.Size = new Size(62, 20);
            lblNume.TabIndex = 3;
            lblNume.Text = "Nume: -";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(587, 107);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(59, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email: -";
            // 
            // lblVarsta
            // 
            lblVarsta.AutoSize = true;
            lblVarsta.Location = new Point(587, 139);
            lblVarsta.Name = "lblVarsta";
            lblVarsta.Size = new Size(62, 20);
            lblVarsta.TabIndex = 5;
            lblVarsta.Text = "Vârstă: -";
            // 
            // btnSterge
            // 
            btnSterge.Enabled = false;
            btnSterge.Location = new Point(408, 411);
            btnSterge.Name = "btnSterge";
            btnSterge.Size = new Size(94, 29);
            btnSterge.TabIndex = 6;
            btnSterge.Text = "Șterge";
            btnSterge.UseVisualStyleBackColor = true;
            btnSterge.Click += btnSterge_Click;
            // 
            // txtPrenume
            // 
            txtPrenume.Location = new Point(12, 411);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.Size = new Size(259, 27);
            txtPrenume.TabIndex = 7;
            txtPrenume.TextChanged += txtPrenume_TextChanged;
            // 
            // btnAdauga
            // 
            btnAdauga.Enabled = false;
            btnAdauga.Location = new Point(292, 411);
            btnAdauga.Name = "btnAdauga";
            btnAdauga.Size = new Size(94, 29);
            btnAdauga.TabIndex = 8;
            btnAdauga.Text = "Adaugă";
            btnAdauga.UseVisualStyleBackColor = true;
            btnAdauga.Click += btnAdauga_Click;
            // 
            // tabPage5
            // 
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(368, 92);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Poza si ceas";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(368, 92);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Inscriere";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(368, 92);
            tabPage3.TabIndex = 2;
            tabPage3.Text = " Optiuni";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(368, 92);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cursuri";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(368, 92);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Studenti";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // cmbFiltru
            // 
            cmbFiltru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltru.FormattingEnabled = true;
            cmbFiltru.Items.AddRange(new object[] { "Toti", "Sub 18", "18+" });
            cmbFiltru.Location = new Point(-4, 0);
            cmbFiltru.Name = "cmbFiltru";
            cmbFiltru.Size = new Size(372, 28);
            cmbFiltru.TabIndex = 1;
            cmbFiltru.SelectedIndexChanged += cmbFiltru_SelectedIndexChanged;
            // 
            // lstStudenti
            // 
            lstStudenti.FormattingEnabled = true;
            lstStudenti.Location = new Point(3, 34);
            lstStudenti.Name = "lstStudenti";
            lstStudenti.Size = new Size(376, 164);
            lstStudenti.TabIndex = 0;
            lstStudenti.SelectedIndexChanged += lstStudenti_SelectedIndexChanged;
            // 
            // TabControlPrincipal
            // 
            TabControlPrincipal.Controls.Add(tabPageStudenti);
            TabControlPrincipal.Controls.Add(tabPageCursuri);
            TabControlPrincipal.Controls.Add(tabPageOptiuni);
            TabControlPrincipal.Controls.Add(tabPageInscriere);
            TabControlPrincipal.Controls.Add(tabPagePozaSiCeas);
            TabControlPrincipal.Location = new Point(12, 92);
            TabControlPrincipal.Name = "TabControlPrincipal";
            TabControlPrincipal.SelectedIndex = 0;
            TabControlPrincipal.Size = new Size(542, 313);
            TabControlPrincipal.TabIndex = 9;
            // 
            // tabPageStudenti
            // 
            tabPageStudenti.Controls.Add(cmbFiltru);
            tabPageStudenti.Controls.Add(lstStudenti);
            tabPageStudenti.Location = new Point(4, 29);
            tabPageStudenti.Name = "tabPageStudenti";
            tabPageStudenti.Padding = new Padding(3);
            tabPageStudenti.Size = new Size(534, 280);
            tabPageStudenti.TabIndex = 0;
            tabPageStudenti.Text = "Studenți";
            tabPageStudenti.UseVisualStyleBackColor = true;
            // 
            // tabPageCursuri
            // 
            tabPageCursuri.Controls.Add(dgvCursuri);
            tabPageCursuri.Location = new Point(4, 29);
            tabPageCursuri.Name = "tabPageCursuri";
            tabPageCursuri.Padding = new Padding(3);
            tabPageCursuri.Size = new Size(534, 280);
            tabPageCursuri.TabIndex = 1;
            tabPageCursuri.Text = "Cursuri";
            tabPageCursuri.UseVisualStyleBackColor = true;
            // 
            // dgvCursuri
            // 
            dgvCursuri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCursuri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCursuri.Dock = DockStyle.Fill;
            dgvCursuri.Location = new Point(3, 3);
            dgvCursuri.Name = "dgvCursuri";
            dgvCursuri.RowHeadersWidth = 51;
            dgvCursuri.Size = new Size(528, 274);
            dgvCursuri.TabIndex = 0;
            // 
            // tabPageOptiuni
            // 
            tabPageOptiuni.Controls.Add(grpFundal);
            tabPageOptiuni.Controls.Add(grpCuloare);
            tabPageOptiuni.Controls.Add(chkItalic);
            tabPageOptiuni.Controls.Add(chkBold);
            tabPageOptiuni.Controls.Add(lblProba);
            tabPageOptiuni.Location = new Point(4, 29);
            tabPageOptiuni.Name = "tabPageOptiuni";
            tabPageOptiuni.Size = new Size(534, 280);
            tabPageOptiuni.TabIndex = 2;
            tabPageOptiuni.Text = "Opțiuni";
            tabPageOptiuni.UseVisualStyleBackColor = true;
            // 
            // grpFundal
            // 
            grpFundal.Controls.Add(rbFundalGalben);
            grpFundal.Controls.Add(rbFundalAlb);
            grpFundal.Location = new Point(248, 76);
            grpFundal.Name = "grpFundal";
            grpFundal.Size = new Size(250, 125);
            grpFundal.TabIndex = 4;
            grpFundal.TabStop = false;
            grpFundal.Text = "Fundal";
            // 
            // rbFundalGalben
            // 
            rbFundalGalben.AutoSize = true;
            rbFundalGalben.Location = new Point(23, 70);
            rbFundalGalben.Name = "rbFundalGalben";
            rbFundalGalben.Size = new Size(124, 24);
            rbFundalGalben.TabIndex = 1;
            rbFundalGalben.TabStop = true;
            rbFundalGalben.Text = "Fundal galben";
            rbFundalGalben.UseVisualStyleBackColor = true;
            // 
            // rbFundalAlb
            // 
            rbFundalAlb.AutoSize = true;
            rbFundalAlb.Location = new Point(19, 29);
            rbFundalAlb.Name = "rbFundalAlb";
            rbFundalAlb.Size = new Size(99, 24);
            rbFundalAlb.TabIndex = 0;
            rbFundalAlb.TabStop = true;
            rbFundalAlb.Text = "Fundal alb";
            rbFundalAlb.UseVisualStyleBackColor = true;
            // 
            // grpCuloare
            // 
            grpCuloare.Controls.Add(rbAlbastru);
            grpCuloare.Controls.Add(rbRosu);
            grpCuloare.Controls.Add(rbNegru);
            grpCuloare.Location = new Point(96, 76);
            grpCuloare.Name = "grpCuloare";
            grpCuloare.Size = new Size(146, 125);
            grpCuloare.TabIndex = 3;
            grpCuloare.TabStop = false;
            grpCuloare.Text = "Culoare";
            // 
            // rbAlbastru
            // 
            rbAlbastru.AutoSize = true;
            rbAlbastru.Location = new Point(5, 95);
            rbAlbastru.Name = "rbAlbastru";
            rbAlbastru.Size = new Size(85, 24);
            rbAlbastru.TabIndex = 2;
            rbAlbastru.TabStop = true;
            rbAlbastru.Text = "Albastru";
            rbAlbastru.UseVisualStyleBackColor = true;
            // 
            // rbRosu
            // 
            rbRosu.AutoSize = true;
            rbRosu.Location = new Point(5, 62);
            rbRosu.Name = "rbRosu";
            rbRosu.Size = new Size(62, 24);
            rbRosu.TabIndex = 1;
            rbRosu.TabStop = true;
            rbRosu.Text = "Roșu";
            rbRosu.UseVisualStyleBackColor = true;
            // 
            // rbNegru
            // 
            rbNegru.AutoSize = true;
            rbNegru.Location = new Point(6, 26);
            rbNegru.Name = "rbNegru";
            rbNegru.Size = new Size(71, 24);
            rbNegru.TabIndex = 0;
            rbNegru.TabStop = true;
            rbNegru.Text = "Negru";
            rbNegru.UseVisualStyleBackColor = true;
            // 
            // chkItalic
            // 
            chkItalic.AutoSize = true;
            chkItalic.Location = new Point(27, 126);
            chkItalic.Name = "chkItalic";
            chkItalic.Size = new Size(63, 24);
            chkItalic.TabIndex = 2;
            chkItalic.Text = "Italic";
            chkItalic.UseVisualStyleBackColor = true;
            // 
            // chkBold
            // 
            chkBold.AutoSize = true;
            chkBold.Location = new Point(27, 96);
            chkBold.Name = "chkBold";
            chkBold.Size = new Size(62, 24);
            chkBold.TabIndex = 1;
            chkBold.Text = "Bold";
            chkBold.UseVisualStyleBackColor = true;
            // 
            // lblProba
            // 
            lblProba.AutoSize = true;
            lblProba.Location = new Point(16, 18);
            lblProba.Name = "lblProba";
            lblProba.Size = new Size(205, 20);
            lblProba.TabIndex = 0;
            lblProba.Text = "Text de probă MyCodeSchool";
            // 
            // tabPageInscriere
            // 
            tabPageInscriere.Controls.Add(btnInscrieMa);
            tabPageInscriere.Controls.Add(lblValoareLocuriDorite);
            tabPageInscriere.Controls.Add(lblLocuriOcupateText);
            tabPageInscriere.Controls.Add(lblLocuriOcupate);
            tabPageInscriere.Controls.Add(lblCurs);
            tabPageInscriere.Controls.Add(prgLocuriOcupate);
            tabPageInscriere.Controls.Add(lblLocuriDorite);
            tabPageInscriere.Controls.Add(trkLocuriDorite);
            tabPageInscriere.Controls.Add(lblDataInscrierii);
            tabPageInscriere.Controls.Add(dtpDataInscrierii);
            tabPageInscriere.Controls.Add(lblVarstaInscriere);
            tabPageInscriere.Controls.Add(nudVarsta);
            tabPageInscriere.Controls.Add(cmbCurs);
            tabPageInscriere.Location = new Point(4, 29);
            tabPageInscriere.Name = "tabPageInscriere";
            tabPageInscriere.Size = new Size(534, 280);
            tabPageInscriere.TabIndex = 3;
            tabPageInscriere.Text = "Înscriere";
            tabPageInscriere.UseVisualStyleBackColor = true;
            // 
            // btnInscrieMa
            // 
            btnInscrieMa.Location = new Point(77, 231);
            btnInscrieMa.Name = "btnInscrieMa";
            btnInscrieMa.Size = new Size(94, 29);
            btnInscrieMa.TabIndex = 11;
            btnInscrieMa.Text = "Înscrie-mă";
            btnInscrieMa.UseVisualStyleBackColor = true;
            btnInscrieMa.Click += btnInscrieMa_Click;
            // 
            // lblValoareLocuriDorite
            // 
            lblValoareLocuriDorite.AutoSize = true;
            lblValoareLocuriDorite.Location = new Point(285, 137);
            lblValoareLocuriDorite.Name = "lblValoareLocuriDorite";
            lblValoareLocuriDorite.Size = new Size(17, 20);
            lblValoareLocuriDorite.TabIndex = 12;
            lblValoareLocuriDorite.Text = "1";
            // 
            // lblLocuriOcupateText
            // 
            lblLocuriOcupateText.AutoSize = true;
            lblLocuriOcupateText.Location = new Point(7, 196);
            lblLocuriOcupateText.Name = "lblLocuriOcupateText";
            lblLocuriOcupateText.Size = new Size(107, 20);
            lblLocuriOcupateText.TabIndex = 10;
            lblLocuriOcupateText.Text = "Locuri ocupate";
            // 
            // lblLocuriOcupate
            // 
            lblLocuriOcupate.AutoSize = true;
            lblLocuriOcupate.Location = new Point(301, 205);
            lblLocuriOcupate.Name = "lblLocuriOcupate";
            lblLocuriOcupate.Size = new Size(31, 20);
            lblLocuriOcupate.TabIndex = 9;
            lblLocuriOcupate.Text = "0/0";
            // 
            // lblCurs
            // 
            lblCurs.AutoSize = true;
            lblCurs.Location = new Point(14, 6);
            lblCurs.Name = "lblCurs";
            lblCurs.Size = new Size(37, 20);
            lblCurs.TabIndex = 8;
            lblCurs.Text = "Curs";
            // 
            // prgLocuriOcupate
            // 
            prgLocuriOcupate.Location = new Point(115, 196);
            prgLocuriOcupate.Name = "prgLocuriOcupate";
            prgLocuriOcupate.Size = new Size(180, 29);
            prgLocuriOcupate.TabIndex = 7;
            // 
            // lblLocuriDorite
            // 
            lblLocuriDorite.AutoSize = true;
            lblLocuriDorite.Location = new Point(14, 134);
            lblLocuriDorite.Name = "lblLocuriDorite";
            lblLocuriDorite.Size = new Size(93, 20);
            lblLocuriDorite.TabIndex = 6;
            lblLocuriDorite.Text = "Locuri dorite";
            // 
            // trkLocuriDorite
            // 
            trkLocuriDorite.Location = new Point(125, 121);
            trkLocuriDorite.Maximum = 5;
            trkLocuriDorite.Minimum = 1;
            trkLocuriDorite.Name = "trkLocuriDorite";
            trkLocuriDorite.Size = new Size(130, 56);
            trkLocuriDorite.TabIndex = 5;
            trkLocuriDorite.Value = 1;
            trkLocuriDorite.Scroll += trkLocuriDorite_Scroll;
            // 
            // lblDataInscrierii
            // 
            lblDataInscrierii.AutoSize = true;
            lblDataInscrierii.Location = new Point(14, 88);
            lblDataInscrierii.Name = "lblDataInscrierii";
            lblDataInscrierii.Size = new Size(100, 20);
            lblDataInscrierii.TabIndex = 4;
            lblDataInscrierii.Text = "Data înscrierii";
            // 
            // dtpDataInscrierii
            // 
            dtpDataInscrierii.Format = DateTimePickerFormat.Short;
            dtpDataInscrierii.Location = new Point(120, 88);
            dtpDataInscrierii.Name = "dtpDataInscrierii";
            dtpDataInscrierii.Size = new Size(250, 27);
            dtpDataInscrierii.TabIndex = 3;
            dtpDataInscrierii.Value = new DateTime(2026, 12, 1, 14, 42, 17, 0);
            // 
            // lblVarstaInscriere
            // 
            lblVarstaInscriere.AutoSize = true;
            lblVarstaInscriere.Location = new Point(14, 47);
            lblVarstaInscriere.Name = "lblVarstaInscriere";
            lblVarstaInscriere.Size = new Size(49, 20);
            lblVarstaInscriere.TabIndex = 2;
            lblVarstaInscriere.Text = "Vârstă";
            // 
            // nudVarsta
            // 
            nudVarsta.Location = new Point(115, 47);
            nudVarsta.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudVarsta.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudVarsta.Name = "nudVarsta";
            nudVarsta.Size = new Size(150, 27);
            nudVarsta.TabIndex = 1;
            nudVarsta.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // cmbCurs
            // 
            cmbCurs.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurs.FormattingEnabled = true;
            cmbCurs.Location = new Point(115, 6);
            cmbCurs.Name = "cmbCurs";
            cmbCurs.Size = new Size(151, 28);
            cmbCurs.TabIndex = 0;
            // 
            // tabPagePozaSiCeas
            // 
            tabPagePozaSiCeas.Controls.Add(btnAlegePoza);
            tabPagePozaSiCeas.Controls.Add(chkCeasPornit);
            tabPagePozaSiCeas.Controls.Add(lblCeas);
            tabPagePozaSiCeas.Controls.Add(pictureBoxPoza);
            tabPagePozaSiCeas.Location = new Point(4, 29);
            tabPagePozaSiCeas.Name = "tabPagePozaSiCeas";
            tabPagePozaSiCeas.Size = new Size(534, 280);
            tabPagePozaSiCeas.TabIndex = 4;
            tabPagePozaSiCeas.Text = "Poză și ceas";
            tabPagePozaSiCeas.UseVisualStyleBackColor = true;
            // 
            // btnAlegePoza
            // 
            btnAlegePoza.Location = new Point(45, 220);
            btnAlegePoza.Name = "btnAlegePoza";
            btnAlegePoza.Size = new Size(143, 29);
            btnAlegePoza.TabIndex = 4;
            btnAlegePoza.Text = "Alege o poza";
            btnAlegePoza.UseVisualStyleBackColor = true;
            btnAlegePoza.Click += btnAlegePoza_Click_1;
            // 
            // chkCeasPornit
            // 
            chkCeasPornit.AutoSize = true;
            chkCeasPornit.Location = new Point(320, 101);
            chkCeasPornit.Name = "chkCeasPornit";
            chkCeasPornit.Size = new Size(106, 24);
            chkCeasPornit.TabIndex = 3;
            chkCeasPornit.Text = "Ceas pornit";
            chkCeasPornit.UseVisualStyleBackColor = true;
            chkCeasPornit.CheckedChanged += chkCeasPornit_CheckedChanged;
            // 
            // lblCeas
            // 
            lblCeas.AutoSize = true;
            lblCeas.Location = new Point(320, 42);
            lblCeas.Name = "lblCeas";
            lblCeas.Size = new Size(63, 20);
            lblCeas.TabIndex = 2;
            lblCeas.Text = "00:00:00";
            // 
            // pictureBoxPoza
            // 
            pictureBoxPoza.Location = new Point(24, 18);
            pictureBoxPoza.Name = "pictureBoxPoza";
            pictureBoxPoza.Size = new Size(210, 175);
            pictureBoxPoza.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPoza.TabIndex = 1;
            pictureBoxPoza.TabStop = false;
            // 
            // contToolStripMenuItem
            // 
            contToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ProfilToolStripMenuItem, IesireToolStripMenuItem, fisierToolStripMenuItem });
            contToolStripMenuItem.Name = "contToolStripMenuItem";
            contToolStripMenuItem.Size = new Size(57, 24);
            contToolStripMenuItem.Text = "Fișier";
            // 
            // ProfilToolStripMenuItem
            // 
            ProfilToolStripMenuItem.Name = "ProfilToolStripMenuItem";
            ProfilToolStripMenuItem.Size = new Size(224, 26);
            ProfilToolStripMenuItem.Text = "Profil";
            ProfilToolStripMenuItem.Click += ProfilToolStripMenuItem_Click;
            // 
            // IesireToolStripMenuItem
            // 
            IesireToolStripMenuItem.Name = "IesireToolStripMenuItem";
            IesireToolStripMenuItem.Size = new Size(224, 26);
            IesireToolStripMenuItem.Text = "Ieșire";
            IesireToolStripMenuItem.Click += ceMaiFaciToolStripMenuItem_Click;
            // 
            // fisierToolStripMenuItem
            // 
            fisierToolStripMenuItem.Name = "fisierToolStripMenuItem";
            fisierToolStripMenuItem.Size = new Size(224, 26);
            fisierToolStripMenuItem.Text = " ";
            // 
            // NavigareToolStripMenuItem
            // 
            NavigareToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { studentiToolStripMenuItem, cursuriToolStripMenuItem, optiuniToolStripMenuItem, inscriereToolStripMenuItem, pozaSiCeasToolStripMenuItem, exercitiiToolStripMenuItem });
            NavigareToolStripMenuItem.Name = "NavigareToolStripMenuItem";
            NavigareToolStripMenuItem.Size = new Size(83, 24);
            NavigareToolStripMenuItem.Text = "Navigare";
            // 
            // studentiToolStripMenuItem
            // 
            studentiToolStripMenuItem.Name = "studentiToolStripMenuItem";
            studentiToolStripMenuItem.Size = new Size(224, 26);
            studentiToolStripMenuItem.Text = "Studenți";
            studentiToolStripMenuItem.Click += studentiToolStripMenuItem_Click;
            // 
            // cursuriToolStripMenuItem
            // 
            cursuriToolStripMenuItem.Name = "cursuriToolStripMenuItem";
            cursuriToolStripMenuItem.Size = new Size(224, 26);
            cursuriToolStripMenuItem.Text = "Cursuri";
            cursuriToolStripMenuItem.Click += cursuriToolStripMenuItem_Click;
            // 
            // optiuniToolStripMenuItem
            // 
            optiuniToolStripMenuItem.Name = "optiuniToolStripMenuItem";
            optiuniToolStripMenuItem.Size = new Size(224, 26);
            optiuniToolStripMenuItem.Text = "Opțiuni";
            optiuniToolStripMenuItem.Click += optiuniToolStripMenuItem_Click;
            // 
            // inscriereToolStripMenuItem
            // 
            inscriereToolStripMenuItem.Name = "inscriereToolStripMenuItem";
            inscriereToolStripMenuItem.Size = new Size(224, 26);
            inscriereToolStripMenuItem.Text = "Înscriere ";
            inscriereToolStripMenuItem.Click += inscriereToolStripMenuItem_Click;
            // 
            // pozaSiCeasToolStripMenuItem
            // 
            pozaSiCeasToolStripMenuItem.Name = "pozaSiCeasToolStripMenuItem";
            pozaSiCeasToolStripMenuItem.Size = new Size(224, 26);
            pozaSiCeasToolStripMenuItem.Text = "Poză și ceas";
            pozaSiCeasToolStripMenuItem.Click += pozaSiCeasToolStripMenuItem_Click;
            // 
            // exercitiiToolStripMenuItem
            // 
            exercitiiToolStripMenuItem.Name = "exercitiiToolStripMenuItem";
            exercitiiToolStripMenuItem.Size = new Size(224, 26);
            exercitiiToolStripMenuItem.Text = "Exerciţii";
            exercitiiToolStripMenuItem.Click += exercitiiToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { contToolStripMenuItem, NavigareToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // ofdCoperta
            // 
            ofdCoperta.FileName = "openFileDialog1";
            ofdCoperta.Filter = "Imagini|*.jpg:*.png|Toate fișierele|*.*";
            ofdCoperta.Title = "Alege poza";
            // 
            // FormaPrincipala
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TabControlPrincipal);
            Controls.Add(btnAdauga);
            Controls.Add(txtPrenume);
            Controls.Add(btnSterge);
            Controls.Add(lblVarsta);
            Controls.Add(lblEmail);
            Controls.Add(lblNume);
            Controls.Add(lblSalut);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormaPrincipala";
            Text = " ";
            WindowState = FormWindowState.Maximized;
            FormClosed += FormaPrincipala_FormClosed;
            Load += FormaPrincipala_Load;
            TabControlPrincipal.ResumeLayout(false);
            tabPageStudenti.ResumeLayout(false);
            tabPageCursuri.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCursuri).EndInit();
            tabPageOptiuni.ResumeLayout(false);
            tabPageOptiuni.PerformLayout();
            grpFundal.ResumeLayout(false);
            grpFundal.PerformLayout();
            grpCuloare.ResumeLayout(false);
            grpCuloare.PerformLayout();
            tabPageInscriere.ResumeLayout(false);
            tabPageInscriere.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkLocuriDorite).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVarsta).EndInit();
            tabPagePozaSiCeas.ResumeLayout(false);
            tabPagePozaSiCeas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPoza).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSalut;
        private Label lblNume;
        private Label lblEmail;
        private Label lblVarsta;
        private Button btnSterge;
        private TextBox txtPrenume;
        private Button btnAdauga;
        private TabPage tabPage5;
        private TabPage tabPage4;
        private TabPage tabPage3;
        private TabPage tabPage2;
        private TabPage tabPage1;
        private ComboBox cmbFiltru;
        private ListBox lstStudenti;
        private TabControl TabControlPrincipal;
        private TabPage tabPageStudenti;
        private TabPage tabPageCursuri;
        private TabPage tabPageOptiuni;
        private TabPage tabPageInscriere;
        private TabPage tabPagePozaSiCeas;
        private DataGridView dgvCursuri;
        private ToolStripMenuItem contToolStripMenuItem;
        private ToolStripMenuItem ProfilToolStripMenuItem;
        private ToolStripMenuItem IesireToolStripMenuItem;
        private ToolStripMenuItem fisierToolStripMenuItem;
        private ToolStripMenuItem NavigareToolStripMenuItem;
        private ToolStripMenuItem studentiToolStripMenuItem;
        private ToolStripMenuItem cursuriToolStripMenuItem;
        private ToolStripMenuItem optiuniToolStripMenuItem;
        private ToolStripMenuItem inscriereToolStripMenuItem;
        private ToolStripMenuItem pozaSiCeasToolStripMenuItem;
        private MenuStrip menuStrip1;
        private CheckBox chkBold;
        private Label lblProba;
        private CheckBox chkItalic;
        private GroupBox grpCuloare;
        private RadioButton rbAlbastru;
        private RadioButton rbRosu;
        private RadioButton rbNegru;
        private GroupBox grpFundal;
        private RadioButton rbFundalGalben;
        private RadioButton rbFundalAlb;
        private ComboBox cmbCurs;
        private DateTimePicker dtpDataInscrierii;
        private Label lblVarstaInscriere;
        private NumericUpDown nudVarsta;
        private Label lblLocuriOcupate;
        private Label lblCurs;
        private ProgressBar prgLocuriOcupate;
        private Label lblLocuriDorite;
        private TrackBar trkLocuriDorite;
        private Label lblDataInscrierii;
        private Button btnInscrieMa;
        private Label lblLocuriOcupateText;
        private PictureBox pictureBoxPoza;
        private CheckBox chkCeasPornit;
        private Label lblCeas;
        private System.Windows.Forms.Timer timer1;
        private Label lblValoareLocuriDorite;
        private OpenFileDialog ofdCoperta;
        private Button btnAlegePoza;
        private ToolStripMenuItem exercitiiToolStripMenuItem;
    }
}