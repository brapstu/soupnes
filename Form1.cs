using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Logging;
using System.Diagnostics;
using System.Windows.Forms;

namespace soupnes
{

    public partial class Form1 : Form
    {

        string filePath = @"";
        string logFile = @"";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (filePath == "")
            {
                MessageBox.Show("Please choose .nes file o.o", "SOUP NES FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (logFile == "")
                {
                    logFile = "nul";
                    MessageBox.Show("Log file not set you can choose it by clicking on the mlg girl. emulator will still run tho", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Emulator emulator = new Emulator();
                emulator.filepath = filePath;
                emulator.logFileLocation = logFile;
                emulator.Reset();
                emulator.Run();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (logFile == "")
            {
                MessageBox.Show("Log file not set", "SOUP NES FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                Process.Start("notepad.exe", logFile);
            }

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // open rom
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select a File or die";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            // open log
            Process.Start("notepad.exe", logFile);
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            // Change log location
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Select log file or u gay";
            DialogResult result = saveFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                logFile = saveFileDialog.FileName;
            }
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string userName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            if (userName.Contains("minec"))
            {
                this.Text= "SOUP NES - DEV MODE";
                logFile = @"C:\Users\minec\OneDrive\Desktop\log.txt";
            }
        }
    }
}
