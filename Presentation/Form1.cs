using System;
using System.Windows.Forms;
using Presentation.controllers;
using Presentation.protocols;

namespace Presentation
{
    public partial class Form1 : Form
    {
        public ResponseGetPathFileController paths;

        public Form1()
        {
            InitializeComponent();
        }

        private void panel_1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            paths = GetPathFileController.handle();
            Console.WriteLine(paths);
        }
    }
}
