using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace initiere_windows_forms
{
    public partial class FormProfil : Form
    {
        public FormProfil()
        {
            InitializeComponent();
        }

        private void chkArataParola_CheckedChanged(object sender, EventArgs e)
        {
            txtParolaNoua.UseSystemPasswordChar = !chkArataParola.Checked;
            txtConfirmaParola.UseSystemPasswordChar = !chkArataParola.Checked;
        }
        public FormProfil(Student student)
        {
            txtNume.Text = student.FirstName + " " + student.LastName;
        }

        private void FormProfil_Load(object sender, EventArgs e)
        {

        }
    }
}
