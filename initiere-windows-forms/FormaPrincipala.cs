using initiere_windows_forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
 


namespace initiere_windows_forms
{
    public partial class FormaPrincipala : Form
    {
        private List<Student> studenti = new List<Student>();

        private Student student;
        private BindingList<Course> cursuri;
        private Font fontInitiala;

        private readonly System.Windows.Forms.Timer ceasTimer = new System.Windows.Forms.Timer();

        public FormaPrincipala(Student student)
        {
            InitializeComponent();
            lblCeas.Text = "00:00:00";
            chkCeasPornit.Checked = false;
            pictureBoxPoza.SizeMode = PictureBoxSizeMode.Zoom;
            ceasTimer.Interval = 1000;

            tabPageStudenti.Controls.Add(lstStudenti);
            this.student = student;

        }
        private void ConfigureazaDgvCursuri()
        {
            dgvCursuri.AutoGenerateColumns = true;
            dgvCursuri.ReadOnly = true;
            dgvCursuri.AllowUserToAddRows = false;

            foreach (DataGridViewColumn coloana in dgvCursuri.Columns)
            {
                if (coloana.Name.Equals(
                    "Id", StringComparison.OrdinalIgnoreCase))
                {
                    coloana.Visible = false;
                }

                if (coloana.ValueType == typeof(DateTime))
                {
                    coloana.DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }

            if (!dgvCursuri.Columns.Contains("btnSterge"))
            {
                DataGridViewButtonColumn coloanaSterge =
                    new DataGridViewButtonColumn();

                coloanaSterge.Name = "btnSterge";
                coloanaSterge.HeaderText = "";
                coloanaSterge.Text = "Șterge";
                coloanaSterge.UseColumnTextForButtonValue = true;
                dgvCursuri.Columns.Add(coloanaSterge);
            }

            dgvCursuri.RowPrePaint -= dgvCursuri_RowPrePaint;
            dgvCursuri.RowPrePaint += dgvCursuri_RowPrePaint;
            dgvCursuri.CellContentClick += dgvCursuri_CellContentClick;

        }
        private void dgvCursuri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCursuri.Columns[e.ColumnIndex].Name != "btnSterge")
                return;

            Course curs = (Course)dgvCursuri.Rows[e.RowIndex].DataBoundItem;

            DialogResult raspuns = MessageBox.Show("Ștergi cursul " + curs.Name + "?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (raspuns == DialogResult.Yes)
            {
                cursuri.Remove(curs);
            }
        }


        private void dgvCursuri_RowPrePaint(
            object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow rand = dgvCursuri.Rows[e.RowIndex];

            if (rand.DataBoundItem is not Course curs)
                return;

            if (curs.Enrolled == curs.MaxStudents)
            {
                rand.DefaultCellStyle.BackColor =
                    System.Drawing.Color.MistyRose;
            }
            else if (curs.StartDate.Date < DateTime.Today)
            {
                rand.DefaultCellStyle.BackColor =
                    System.Drawing.Color.LightGray;
            }
            else
            {
                rand.DefaultCellStyle.BackColor =
                    dgvCursuri.DefaultCellStyle.BackColor;
            }
        }

        private void FormaPrincipala_Load(object sender, EventArgs e)
        {
            lblSalut.Text = "Salut, " + student.FirstName + "!";
            studenti = DateTest.Students();

            cmbFiltru.SelectedIndex = 0;
            cursuri = new BindingList<Course>(DateTest.Courses());
            dgvCursuri.DataSource = cursuri;

            ConfigureazaDgvCursuri();
            fontInitiala = lblProba.Font;

            chkBold.Checked = false;
            chkItalic.Checked = false;
            rbNegru.Checked = true;
            rbRosu.Checked = false;
            rbAlbastru.Checked = false;
            rbFundalAlb.Checked = true;
            rbFundalGalben.Checked = false;

            chkBold.CheckedChanged += ActualizeazaAspect;
            chkItalic.CheckedChanged += ActualizeazaAspect;
            rbNegru.CheckedChanged += ActualizeazaAspect;
            rbRosu.CheckedChanged += ActualizeazaAspect;
            rbAlbastru.CheckedChanged += ActualizeazaAspect;
            rbFundalAlb.CheckedChanged += ActualizeazaAspect;
            rbFundalGalben.CheckedChanged += ActualizeazaAspect;

            ActualizeazaAspect(this, EventArgs.Empty);


            cmbCurs.DisplayMember = "Name";
            cmbCurs.DataSource = cursuri;
            cmbCurs.SelectedIndexChanged += cmbCurs_SelectedIndexChanged;
            cmbCurs_SelectedIndexChanged(cmbCurs, EventArgs.Empty);




        }
        private void cmbCurs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCurs.SelectedItem is not Course curs)
                return;

            prgLocuriOcupate.Maximum = curs.MaxStudents;
            prgLocuriOcupate.Value = curs.Enrolled;
            lblLocuriOcupate.Text = curs.Enrolled + " / " + curs.MaxStudents;
        }

        private void ActualizeazaAspect(object sender, EventArgs e)
        {
            FontStyle stil = FontStyle.Regular;

            if (chkBold.Checked)
                stil |= FontStyle.Bold;

            if (chkItalic.Checked)
                stil |= FontStyle.Italic;

            lblProba.Font = new Font(fontInitiala.FontFamily, fontInitiala.Size, stil);

            if (rbRosu.Checked)
                lblProba.ForeColor = Color.Red;
            else if (rbAlbastru.Checked)
                lblProba.ForeColor = Color.Blue;
            else
                lblProba.ForeColor = Color.Black;

            if (rbFundalGalben.Checked)
                lblProba.BackColor = Color.LightYellow;
            else
                lblProba.BackColor = Color.Transparent;
        }

        private void studentiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabControlPrincipal.SelectedIndex = 0;
        }

        private void cursuriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabControlPrincipal.SelectedIndex = 1;
        }

        private void optiuniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabControlPrincipal.SelectedIndex = 2;
        }

        private void inscriereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabControlPrincipal.SelectedIndex = 3;
        }

        private void pozaSiCeasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabControlPrincipal.SelectedIndex = 4;
        }

        private void ceMaiFaciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult raspuns = MessageBox.Show("Sigur vrei să ieși?",
                "Ieșire", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (raspuns == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void FormaPrincipala_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void cmbFiltru_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstStudenti.DataSource = null;
            lstStudenti.Items.Clear();

            foreach (Student student in studenti)
            {
                if (cmbFiltru.SelectedIndex == 0 ||
                    (cmbFiltru.SelectedIndex == 1 && student.Age < 18) ||
                    (cmbFiltru.SelectedIndex == 2 && student.Age >= 18))
                {
                    lstStudenti.Items.Add(student);
                }
            }

        }

        private void lstStudenti_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStudenti.SelectedItem == null)
            {
                lblNume.Text = "Nume: -";
                lblEmail.Text = "Email: -";
                lblVarsta.Text = "Vârstă: -";
                btnSterge.Enabled = false;

                return;
            }

            Student student = (Student)lstStudenti.SelectedItem;
            btnSterge.Enabled = true;

            lblNume.Text = "Nume: " + student.FirstName + " " + student.LastName;
            lblEmail.Text = "Email: " + student.Email;
            lblVarsta.Text = "Vârstă: " + student.Age;

        }

        private void btnSterge_Click(object sender, EventArgs e)
        {

            if (lstStudenti.SelectedItem == null)
            {
                return;
            }

            Student studentSelectat = (Student)lstStudenti.SelectedItem;
            studenti.Remove(studentSelectat);
            cmbFiltru_SelectedIndexChanged(sender, e);

        }

        private void txtPrenume_TextChanged(object sender, EventArgs e)
        {
            btnAdauga.Enabled = !string.IsNullOrWhiteSpace(txtPrenume.Text);

        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            string prenume = txtPrenume.Text.Trim();

            if (prenume == "")
            {
                return;
            }

            Student studentNou = new Student(
                prenume,
                "Nou",
                prenume.ToLower() + "@mail.ro",
                "parola123",
                18
            );

            studenti.Add(studentNou);
            txtPrenume.Clear();

            cmbFiltru_SelectedIndexChanged(cmbFiltru, EventArgs.Empty);


        }

        private void btnInscrieMa_Click(object sender, EventArgs e)
        {
            if (cmbCurs.SelectedItem is not Course curs)
            {
                MessageBox.Show("Alege un curs.", "Înscriere",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (curs.StartDate.Date < DateTime.Today)
            {
                MessageBox.Show("Cursul a început deja.", "Înscriere",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int locuriDorite = trkLocuriDorite.Value;

            if (curs.Enrolled + locuriDorite > curs.MaxStudents)
            {
                MessageBox.Show("Nu sunt suficiente locuri libere.", "Înscriere",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            curs.Enrolled += locuriDorite;

            cmbCurs_SelectedIndexChanged(cmbCurs, EventArgs.Empty);
            dgvCursuri.Refresh();

            MessageBox.Show(
                "Te-ai înscris la curs din data "
                + dtpDataInscrierii.Value.ToShortDateString()
                + ", vârsta " + nudVarsta.Value + ".",
                "Înscriere",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblCeas.Text = DateTime.Now.ToString("HH:mm:ss");

        }

        private void trkLocuriDorite_Scroll(object sender, EventArgs e)
        {
            lblValoareLocuriDorite.Text = trkLocuriDorite.Value.ToString();
        }

        private void chkCeasPornit_CheckedChanged(object sender, EventArgs e)
        {
            timer1.Enabled = chkCeasPornit.Checked;
        }



        private void btnAlegePoza_Click_1(object sender, EventArgs e)
        {
            if (ofdCoperta.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBoxPoza.Image = Image.FromFile(ofdCoperta.FileName);
                }
                catch (Exception)
                {
                    MessageBox.Show("Fişierul nu poate fi deschisca imagine.");
                }
            }
        }

        private void ProfilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FormProfil f = new FormProfil())
            {
                f.ShowDialog(this);
            }
        }

        private void exercitiiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormExercitii formular = new FormExercitii();
            formular.Show();
        }
    }
}

