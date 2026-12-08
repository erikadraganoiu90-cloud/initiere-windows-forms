using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
 
namespace initiere_windows_forms
{
    public partial class FormExercitii : Form
    {
        public FormExercitii()
        {
            InitializeComponent();

            allCourses = DateTest.Courses();
            studenti = DateTest.Students();
            cursuri = DateTest.Courses();
            lstCourses.DisplayMember = "Name";

            cmbDepartment.Items.Add("Toate");
            cmbDepartment.Items.Add("Programare");
            cmbDepartment.Items.Add("Baze de date");
            cmbDepartment.Items.Add("Matematică");
            cmbDepartment.Items.Add("Web");
            cmbDepartment.Items.Add("Informatică");

            cmbDepartment.SelectedIndex = 0;
            lblDetails.Text = "Preț: – · Începe: –";
            studenti = DateTest.Students();

            foreach (Student student in studenti)
            {
                comboStudent.Items.Add(student.FirstName + " " + student.LastName);
            }

            rbMedie.Checked = true;
            rbFara.Checked = true;
            lblCard.AutoSize = true;

            comboStudent.SelectedIndexChanged += ActualizeazaCartonas;
            chkMajuscule.CheckedChanged += ActualizeazaCartonas;
            chkEmail.CheckedChanged += ActualizeazaCartonas;
            rbMica.CheckedChanged += ActualizeazaCartonas;
            rbMedie.CheckedChanged += ActualizeazaCartonas;
            rbMare.CheckedChanged += ActualizeazaCartonas;
            rbFara.CheckedChanged += ActualizeazaCartonas;
            rbSimplu.CheckedChanged += ActualizeazaCartonas;

            if (cmbStudent.Items.Count > 0)
            {
                cmbStudent.SelectedIndex = 0;
            }
            cursuriReducere = DateTest.Courses();

            numericReducere.Minimum = 0;
            numericReducere.Maximum = 50;
            numericReducere.Value = 10;

            comboCursuri.DisplayMember = "Name";
            comboCursuri.DataSource = cursuriReducere;

            comboCursuri.SelectedIndexChanged += ActualizeazaPretul;
            numericReducere.ValueChanged += ActualizeazaPretul;

            ActualizeazaPretul(this, EventArgs.Empty);
            cmbStudent7.DataSource = studenti;
            cmbCourse7.DataSource = cursuri;

            cmbStudent7.SelectedIndexChanged += cmbCourse7_SelectedIndexChanged;
            cmbCourse7.SelectedIndexChanged += cmbCourse7_SelectedIndexChanged;
            btnEnroll7.Click += btnEnroll7_Click;

            ActualizeazaLocurile7();
            studentiTabel = new BindingList<Student>(studenti);

            dgvStudents8.AutoGenerateColumns = true;
            dgvStudents8.AllowUserToAddRows = false;
            dgvStudents8.ReadOnly = true;
            dgvStudents8.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents8.MultiSelect = false;
            dgvStudents8.DataSource = studentiTabel;

            dgvStudents8.CellFormatting += dgvStudents8_CellFormatting;
            dgvStudents8.CellContentClick += dgvStudents8_CellContentClick;

            ActualizeazaRezumat8();
            if (dgvStudents8.Columns["Id"] != null)
                dgvStudents8.Columns["Id"].Visible = false;

            if (dgvStudents8.Columns["Password"] != null)
                dgvStudents8.Columns["Password"].Visible = false;

            DataGridViewButtonColumn coloanaSterge = new DataGridViewButtonColumn();
            coloanaSterge.Name = "DeleteButton";
            coloanaSterge.HeaderText = "";
            coloanaSterge.Text = "Șterge";
            coloanaSterge.UseColumnTextForButtonValue = true;

            dgvStudents8.Columns.Add(coloanaSterge);
            lstCourses9.DataSource = cursuri;
            lstCourses9.DisplayMember = "Name";

            cmbDepartment9.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment9.Items.Add("Programare");
            cmbDepartment9.Items.Add("Baze de date");
            cmbDepartment9.Items.Add("Matematică");
            cmbDepartment9.Items.Add("Web");
            cmbDepartment9.Items.Add("Informatică");
            cmbDepartment9.SelectedIndex = -1;

            numPrice9.Minimum = 100;
            numPrice9.Maximum = 1000;
            numPrice9.Increment = 10;
            numPrice9.Value = 400;

            numPlaces9.Minimum = 5;
            numPlaces9.Maximum = 30;
            numPlaces9.Value = 15;

            dtpStartDate9.Value = DateTime.Today;

            btnAddCourse9.Click += btnAddCourse9_Click;
            cmbPaymentCourse10.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentCourse10.DataSource = cursuri;
            cmbPaymentCourse10.DisplayMember = "Name";

            numInstallments10.Minimum = 1;
            numInstallments10.Maximum = 6;
            numInstallments10.Value = 1;

            dtpFirstPayment10.Value = DateTime.Today;

            cmbPaymentCourse10.SelectedIndexChanged += ActualizeazaPlata10;
            numInstallments10.ValueChanged += ActualizeazaPlata10;
            dtpFirstPayment10.ValueChanged += ActualizeazaPlata10;

            ActualizeazaPlata10(this, EventArgs.Empty);
            dgvCursuri11.CellContentClick += dgvCursuri11_CellContentClick;
            AfiseazaCursuri11();

            lstDisponibile12.SelectedIndexChanged +=
    ListaSelectata12_SelectedIndexChanged;

            lstAlese12.SelectedIndexChanged +=
                ListaSelectata12_SelectedIndexChanged;
            btnDreapta12.Click += btnDreapta12_Click;
            btnStanga12.Click += btnStanga12_Click;

            InitializeazaListele12();
            lstInscrieri13.SelectedIndexChanged +=
    lstInscrieri13_SelectedIndexChanged;
            btnAnuleaza13.Enabled =
    lstInscrieri13.SelectedItem != null;

            trkPretMinim14.Minimum = 0;
            trkPretMinim14.Maximum = 12;
            trkPretMinim14.Value = 0;

            trkPretMinim14.ValueChanged +=
                trkPretMinim14_ValueChanged;

            CalculeazaStatistici14();

            btnOrdoneaza16.Click += btnOrdoneaza16_Click;
            ReafiseazaCursurile16();

        }
        private void btnOrdoneaza16_Click(object sender, EventArgs e)
        {
            if (cursuri == null || cursuri.Count < 2)
            {
                ReafiseazaCursurile16();
                return;
            }

            bool crescator = rbCrescator16.Checked;

            for (int i = 0; i < cursuri.Count - 1; i++)
            {
                for (int j = 0; j < cursuri.Count - 1 - i; j++)
                {
                    bool trebuieSchimbate = false;

                    if (crescator
                        && cursuri[j].Price > cursuri[j + 1].Price)
                    {
                        trebuieSchimbate = true;
                    }
                    else if (!crescator
                        && cursuri[j].Price < cursuri[j + 1].Price)
                    {
                        trebuieSchimbate = true;
                    }

                    if (trebuieSchimbate)
                    {
                        Course temporar = cursuri[j];
                        cursuri[j] = cursuri[j + 1];
                        cursuri[j + 1] = temporar;
                    }
                }
            }

            ReafiseazaCursurile16();
        }
        private void ReafiseazaCursurile16()
        {
            lstCursuri16.Items.Clear();

            if (cursuri == null)
                return;

            foreach (Course curs in cursuri)
            {
                lstCursuri16.Items.Add(
                    curs.Name + " — "
                    + curs.Price.ToString("0.##") + " lei");
            }
        }
        private void CalculeazaStatistici14()
        {
            Course celMaiScump = null;

            int numarCursuriPline = 0;
            decimal incasari = 0;
            int numarInscrisi = 0;
            int numarLocuri = 0;

            foreach (Course curs in cursuri)
            {
                if (celMaiScump == null
                    || curs.Price > celMaiScump.Price)
                {
                    celMaiScump = curs;
                }

                if (curs.Enrolled >= curs.MaxStudents)
                {
                    numarCursuriPline++;
                }

                incasari += curs.Price * curs.Enrolled;
                numarInscrisi += curs.Enrolled;
                numarLocuri += curs.MaxStudents;
            }

            if (celMaiScump == null)
            {
                lblCelMaiScump14.Text = "Cel mai scump: —";
            }
            else
            {
                lblCelMaiScump14.Text =
                    "Cel mai scump: " + celMaiScump.Name
                    + " (" + celMaiScump.Price.ToString("0.##")
                    + " lei)";
            }

            lblPline14.Text =
                "Cursuri pline: " + numarCursuriPline;

            lblIncasari14.Text =
                "Încasat: " + incasari.ToString("0.##") + " lei";

            int procentOcupare = 0;

            if (numarLocuri > 0)
            {
                procentOcupare =
                    numarInscrisi * 100 / numarLocuri;
            }

            lblOcupare14.Text =
                "Ocupare totală: " + procentOcupare + "%";

            progressOcupare14.Minimum = 0;
            progressOcupare14.Maximum = 100;
            progressOcupare14.Value = procentOcupare;

            ActualizeazaFiltru14();
        }
        private void ActualizeazaFiltru14()
        {
            int pretMinim = trkPretMinim14.Value * 50;

            lstCursuriFiltrate14.Items.Clear();

            foreach (Course curs in cursuri)
            {
                if (curs.Price >= pretMinim)
                {
                    lstCursuriFiltrate14.Items.Add(
                        curs.Name + " — "
                        + curs.Price.ToString("0.##") + " lei");
                }
            }

            lblFiltru14.Text =
                lstCursuriFiltrate14.Items.Count
                + " cursuri de la " + pretMinim + " lei";
        }

        private void trkPretMinim14_ValueChanged(
            object sender, EventArgs e)
        {
            ActualizeazaFiltru14();
        }
        private class Inscriere13
        {
            public Student Student;
            public Course Curs;

            public override string ToString()
            {
                return Student.FirstName + " " + Student.LastName
                    + " → " + Curs.Name;
            }
        }
        private void InregistreazaInscriere13(
    Student studentSelectat, Course cursSelectat)
        {
            if (studentSelectat == null || cursSelectat == null)
                return;

            foreach (Inscriere13 inscriere in inscrieri13)
            {
                if (inscriere.Student == studentSelectat
                    && inscriere.Curs == cursSelectat)
                {
                    MessageBox.Show(
                        studentSelectat.FirstName + " "
                        + studentSelectat.LastName
                        + " are deja o înscriere la "
                        + cursSelectat.Name + ".",
                        "Înscriere",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            if (cursSelectat.Enrolled >= cursSelectat.MaxStudents)
            {
                MessageBox.Show("Cursul este plin.", "Înscriere");
                return;
            }

            Inscriere13 nouaInscriere = new Inscriere13();
            nouaInscriere.Student = studentSelectat;
            nouaInscriere.Curs = cursSelectat;

            inscrieri13.Add(nouaInscriere);
            cursSelectat.Enrolled++;

            ActualizeazaListaInscrieri13();
            ActualizeazaLocurile7();
        }

        private void ActualizeazaListaInscrieri13()
        {
            lstInscrieri13.Items.Clear();

            foreach (Inscriere13 inscriere in inscrieri13)
            {
                lstInscrieri13.Items.Add(inscriere);
            }

            lstInscrieri13.ClearSelected();
            btnAnuleaza13.Enabled = false;
        }
        private void lstInscrieri13_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            btnAnuleaza13.Enabled =
                lstInscrieri13.SelectedItem != null;
        }
        private void btnAnuleaza13_Click(object sender, EventArgs e)
        {
            Inscriere13 inscriere =
                lstInscrieri13.SelectedItem as Inscriere13;

            if (inscriere == null)
                return;

            Course curs = inscriere.Curs;

            inscrieri13.Remove(inscriere);
            curs.Enrolled--;

            ActualizeazaListaInscrieri13();
            ActualizeazaLocurile7();
        }

        private List<Inscriere13> inscrieri13 =
            new List<Inscriere13>();
        private void ListaSelectata12_SelectedIndexChanged(
   object sender, EventArgs e)
        {
            ActualizeazaButoane12();
        }
        private void InitializeazaListele12()
        {
            lstDisponibile12.Items.Clear();
            lstAlese12.Items.Clear();

            lstDisponibile12.DisplayMember = "Name";
            lstAlese12.DisplayMember = "Name";

            foreach (Course curs in cursuri)
            {
                lstDisponibile12.Items.Add(curs);
            }

            ActualizeazaTotal12();
            ActualizeazaButoane12();
        }

        private void ActualizeazaTotal12()
        {
            decimal total = 0;

            foreach (Course curs in lstAlese12.Items)
            {
                total += curs.Price;
            }

            lblTotal12.Text = "Total: " + total.ToString("0.##") + " lei";
        }

        private void ActualizeazaButoane12()
        {
            btnDreapta12.Enabled =
                lstDisponibile12.SelectedItem != null;

            btnStanga12.Enabled =
                lstAlese12.SelectedItem != null;
        }

        private void btnDreapta12_Click(object sender, EventArgs e)
        {
            Course curs = lstDisponibile12.SelectedItem as Course;

            if (curs == null)
                return;

            if (lstAlese12.Items.Count >= 3)
            {
                MessageBox.Show(
                    "Poți alege cel mult 3 cursuri.",
                    "Alegere",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            lstDisponibile12.Items.Remove(curs);
            lstAlese12.Items.Add(curs);

            lstDisponibile12.ClearSelected();
            lstAlese12.ClearSelected();

            ActualizeazaTotal12();
            ActualizeazaButoane12();
        }

        private void btnStanga12_Click(object sender, EventArgs e)
        {
            Course curs = lstAlese12.SelectedItem as Course;

            if (curs == null)
                return;

            lstAlese12.Items.Remove(curs);
            lstDisponibile12.Items.Add(curs);

            lstDisponibile12.ClearSelected();
            lstAlese12.ClearSelected();

            ActualizeazaTotal12();
            ActualizeazaButoane12();
        }


        private void AfiseazaCursuri11()
        {
            dgvCursuri11.Columns.Clear();
            dgvCursuri11.Rows.Clear();

            dgvCursuri11.AllowUserToAddRows = false;
            dgvCursuri11.ReadOnly = true;

            dgvCursuri11.Columns.Add("Nume", "Curs");
            dgvCursuri11.Columns.Add("Pret", "Preț (lei)");

            DataGridViewButtonColumn coloanaReducere =
                new DataGridViewButtonColumn();

            coloanaReducere.Name = "Reducere";
            coloanaReducere.HeaderText = "";
            coloanaReducere.Text = "−10%";
            coloanaReducere.UseColumnTextForButtonValue = true;
            dgvCursuri11.Columns.Add(coloanaReducere);

            foreach (Course curs in cursuri)
            {
                int index = dgvCursuri11.Rows.Add(
                    curs.Name,
                    curs.Price.ToString("0.##"));

                dgvCursuri11.Rows[index].Tag = curs;

                if (curs.Department == "Programare")
                {
                    dgvCursuri11.Rows[index].DefaultCellStyle.BackColor =
                        Color.LightBlue;
                }
                else if (curs.Department == "Matematică")
                {
                    dgvCursuri11.Rows[index].DefaultCellStyle.BackColor =
                        Color.Honeydew;
                }
            }

            ActualizeazaTotalPreturi11();
        }

        private void ActualizeazaTotalPreturi11()
        {
            decimal total = 0;

            foreach (Course curs in cursuri)
            {
                total += curs.Price;
            }

            lblTotalPreturi11.Text =
                "Total prețuri: " + total.ToString("0.##") + " lei";
        }

        private void dgvCursuri11_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCursuri11.Columns[e.ColumnIndex].Name != "Reducere")
                return;

            Course curs = dgvCursuri11.Rows[e.RowIndex].Tag as Course;

            if (curs == null)
                return;

            decimal pretVechi = curs.Price;
            decimal pretNou = Math.Round(pretVechi * 0.90m, 0);

            DialogResult raspuns = MessageBox.Show(
                "Reduc prețul cursului " + curs.Name
                + " de la " + pretVechi.ToString("0.##")
                + " lei la " + pretNou.ToString("0.##") + " lei?",
                "Reducere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns != DialogResult.Yes)
                return;

            curs.Price = pretNou;

            dgvCursuri11.Rows[e.RowIndex].Cells["Pret"].Value =
                pretNou.ToString("0.##");

            ActualizeazaTotalPreturi11();
        }



        private void ActualizeazaPlata10(object sender, EventArgs e)
        {
            Course curs = cmbPaymentCourse10.SelectedItem as Course;

            if (curs == null)
            {
                lblAmount10.Text = "Rată: — lei";
                lblLastPayment10.Text = "Ultima rată: —";
                return;
            }

            int numarRate = (int)numInstallments10.Value;
            decimal valoareRata = curs.Price / numarRate;

            DateTime dataUltimeiRate =
                dtpFirstPayment10.Value.Date.AddMonths(numarRate - 1);

            lblAmount10.Text =
                "Rată: " + valoareRata.ToString("0.##") + " lei";

            lblLastPayment10.Text =
                "Ultima rată: " + dataUltimeiRate.ToString("dd.MM.yyyy");
        }
        private void btnAddCourse9_Click(object sender, EventArgs e)
        {
            string nume = txtCourseName9.Text.Trim();

            if (string.IsNullOrWhiteSpace(nume))
            {
                MessageBox.Show(
                    "Scrie numele cursului.",
                    "Curs nou",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbDepartment9.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Alege departamentul.",
                    "Curs nou",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpStartDate9.Value.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "Data de început nu poate fi în trecut.",
                    "Curs nou",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            foreach (Course cursExistent in cursuri)
            {
                bool acelasiNume = string.Equals(
                    cursExistent.Name.Trim(),
                    nume,
                    StringComparison.OrdinalIgnoreCase);

                if (acelasiNume)
                {
                    MessageBox.Show(
                        "Cursul " + cursExistent.Name + " există deja.",
                        "Curs nou",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            string departament = cmbDepartment9.SelectedItem.ToString();

            Course cursNou = new Course(
                nume,
                departament,
                numPrice9.Value,
                (int)numPlaces9.Value,
                dtpStartDate9.Value.Date, 0);

            cursuri.Add(cursNou);

            lstCourses9.DataSource = null;
            lstCourses9.DataSource = cursuri;
            lstCourses9.DisplayMember = "Name";

            MessageBox.Show(
                "Am adăugat cursul " + nume + " ("
                + departament + ", " + numPrice9.Value + " lei, "
                + numPlaces9.Value + " locuri, începe pe "
                + dtpStartDate9.Value.ToString("dd.MM.yyyy") + ").",
                "Curs nou",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtCourseName9.Clear();
            cmbDepartment9.SelectedIndex = -1;
            numPrice9.Value = 400;
            numPlaces9.Value = 15;
            dtpStartDate9.Value = DateTime.Today;
        }
        private void dgvStudents8_CellFormatting(
    object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvStudents8.Rows.Count)
                return;

            Student student =
                dgvStudents8.Rows[e.RowIndex].DataBoundItem as Student;

            if (student == null)
                return;

            if (student.Age < 18)
            {
                dgvStudents8.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    Color.LightYellow;
            }
        }
        private void ActualizeazaRezumat8()
        {
            int minori = 0;

            foreach (Student student in studentiTabel)
            {
                if (student.Age < 18)
                    minori++;
            }

            lblSummary8.Text =
                studentiTabel.Count + " studenți · " + minori + " minori";
        }
        private void dgvStudents8_CellContentClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvStudents8.Columns[e.ColumnIndex].Name != "DeleteButton")
                return;

            Student student =
                dgvStudents8.Rows[e.RowIndex].DataBoundItem as Student;

            if (student == null)
                return;

            DialogResult raspuns = MessageBox.Show(
                "Ștergi studentul " + student.FirstName + " "
                + student.LastName + "?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns == DialogResult.Yes)
            {
                studentiTabel.Remove(student);
                ActualizeazaRezumat8();
            }
        }
        private void cmbCourse7_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizeazaLocurile7();
        }

        private void ActualizeazaLocurile7()
        {
            Course curs = cmbCourse7.SelectedItem as Course;

            if (curs == null)
            {
                lblPlaces7.Text = "Locuri: —";
                return;
            }

            lblPlaces7.Text = curs.Enrolled + " / " + curs.MaxStudents;

        }
        private void btnEnroll7_Click(object sender, EventArgs e)
        {
            Student student = cmbStudent7.SelectedItem as Student;
            Course curs = cmbCourse7.SelectedItem as Course;

            if (student == null || curs == null)
            {
                MessageBox.Show(
                    "Alege un student și un curs.",
                    "Înscriere",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            if (student.Age < 16)
            {
                MessageBox.Show(
                    student.FirstName + " " + student.LastName
                    + " are " + student.Age
                    + " ani. Vârsta minimă este 16.",
                    "Înscriere",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            if (curs.StartDate.Date <= DateTime.Today)
            {
                MessageBox.Show(
                    "Cursul " + curs.Name + " a început pe "
                    + curs.StartDate.ToString("dd.MM.yyyy") + ".",
                    "Înscriere",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            if (curs.Enrolled >= curs.MaxStudents)
            {
                MessageBox.Show(
                    "Cursul " + curs.Name + " nu mai are locuri ("
                    + curs.Enrolled + " / " + curs.MaxStudents + ").",
                    "Înscriere",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            curs.Enrolled++;
            ActualizeazaLocurile7();

            MessageBox.Show(
                student.FirstName + " " + student.LastName
                + " s-a înscris la " + curs.Name
                + ". Locuri ocupate: " + curs.Enrolled
                + " / " + curs.MaxStudents + ".",
                "Înscriere",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);


            InregistreazaInscriere13(student, curs);
        }
        private void ActualizeazaCartonas(object sender, EventArgs e)
        {
            int index = cmbStudent.SelectedIndex;

            if (index < 0)
                return;

            Student student = studenti[index];
            string numeComplet = student.FirstName + " " + student.LastName;

            if (chkMajuscule.Checked)
            {
                numeComplet = numeComplet.ToUpper();
            }

            if (chkEmail.Checked)
            {
                lblCard.Text = numeComplet
                    + Environment.NewLine
                    + student.Email;
            }
            else
            {
                lblCard.Text = numeComplet;
            }

            float marime = 12;

            if (rbMica.Checked)
            {
                marime = 9;
            }
            else if (rbMare.Checked)
            {
                marime = 16;
            }

            lblCard.Font = new Font(
                lblCard.Font.FontFamily,
                marime,
                lblCard.Font.Style
            );

            if (rbSimplu.Checked)
            {
                lblCard.BorderStyle = BorderStyle.FixedSingle;
            }
            else
            {
                lblCard.BorderStyle = BorderStyle.None;
            }
        }
        private void ActualizeazaPretul(object sender, EventArgs e)
        {
            Course curs = comboCursuri.SelectedItem as Course;

            if (curs == null)
            {
                lblPretNou.Text = "Preț nou: – lei";
                return;
            }

            decimal reducere = numericReducere.Value;
            decimal pretNou = curs.Price * (100m - reducere) / 100m;

            lblPretNou.Text = "Preț nou: " + pretNou.ToString("0.##") + " lei";
        }
        private List<Course> cursuriReducere;
        private List<Course> allCourses;
        private List<Course> cursuri;
        private List<Student> studenti;
        private BindingList<Student> studentiTabel;
        private void FormExercitii_Load(object sender, EventArgs e)
        {
            lblRezultat.Text = "Rezultat: –";
            cmbStudent.DataSource = DateTest.Students();
            cmbStudent.DisplayMember = "Email";
            lblRezultat.Text = "–";
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string emailCautat = txtEmail.Text.Trim();

            if (emailCautat == "")
            {
                MessageBox.Show("Scrie un email.", "Căutare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student studentGasit = null;

            foreach (Student student in DateTest.Students())
            {
                if (student.Email.Trim().ToLower() == emailCautat.ToLower())
                {
                    studentGasit = student;
                    break;
                }
            }

            if (studentGasit == null)
            {
                MessageBox.Show(
                    "Nu există niciun student cu emailul " + emailCautat + ".",
                    "Căutare", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                lblRezultat.Text = "Rezultat: –";
            }
            else
            {
                lblRezultat.Text = "Rezultat: " + studentGasit.FirstName
    + " " + studentGasit.LastName
    + ", " + studentGasit.Age + " ani";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Student student = cmbStudent.SelectedItem as Student;

            if (student == null)
                return;

            if (txtParola.Text == "")
            {
                MessageBox.Show("Scrie parola.", "Verificare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParola.Focus();
                return;
            }

            string numeComplet = student.FirstName + " " + student.LastName;

            if (txtParola.Text == student.Password)
            {
                lblRezultat.Text = "Parolă corectă pentru " + numeComplet + ".";
                MessageBox.Show(lblRezultat.Text, "Verificare",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblRezultat.Text = "–";
                MessageBox.Show("Parolă greșită pentru " + numeComplet + ".",
                    "Verificare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParola.Clear();
                txtParola.Focus();
            }

        }

        private void cmbStudent_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtParola.Clear();
            lblRezultat.Text = "–";
        }

        private void primaFilăToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabExercitii.SelectedIndex = 0;
        }

        private void ultimaFilăToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabExercitii.SelectedIndex = tabExercitii.TabCount - 1;
        }

        private void filaAnterioarăToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabExercitii.SelectedIndex > 0)
            {
                tabExercitii.SelectedIndex--;
            }
        }

        private void filaUrmatoareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabExercitii.SelectedIndex < tabExercitii.TabCount - 1)
            {
                tabExercitii.SelectedIndex++;
            }
        }

        private void tabExercitii_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Text = "Exerciții – " + (tabExercitii.SelectedIndex + 1)
    + " / " + tabExercitii.TabCount;
        }

        private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstCourses.Items.Clear();
            lblDetails.Text = "Preț: – · Începe: –";

            string departamentAles = cmbDepartment.SelectedItem.ToString();
            int numarCursuri = 0;

            foreach (Course curs in allCourses)
            {
                if (departamentAles == "Toate" ||
                    curs.Department == departamentAles)
                {
                    lstCourses.Items.Add(curs);
                    numarCursuri++;
                }
            }

            lblCount.Text = numarCursuri + " cursuri";
        }

        private void lstCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCourses.SelectedItem == null)
            {
                lblDetails.Text = "Preț: – · Începe: –";
                return;
            }

            Course cursAles = (Course)lstCourses.SelectedItem;

            lblDetails.Text = "Preț: " + cursAles.Price
                + " lei · Începe: " + cursAles.StartDate.ToString("dd.MM.yyyy");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }

}
