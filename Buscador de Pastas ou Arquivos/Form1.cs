using Microsoft.VisualBasic;
using System.Diagnostics;

namespace Buscador_de_Pastas_ou_Arquivos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bttBuscar_Click(object sender, EventArgs e)
        {
            var naoencontrouArquivo = false;
            var diretorios = Directory.GetDirectories(txtBoxCaminhoPasta.Text);
            foreach (var dir in diretorios)
            {
                try
                {
                    if (dir.Contains(txtBoxArquivo.Text))
                    {
                        DialogResult resultado = MessageBox.Show(dir + "\nDeseja abrir a pasta desse caminho?", "Encontrado!", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (resultado == DialogResult.Yes)
                            Process.Start("explorer.exe", dir);
                        if (resultado == DialogResult.Cancel)
                            return;
                    }
                    else
                    {

                        var subdiretorios = Directory.GetDirectories(dir);
                        foreach (var subdir in subdiretorios)
                        {


                            if (subdir.Contains(txtBoxArquivo.Text))
                            {

                                DialogResult resultado2 = MessageBox.Show(subdir + "\nDeseja abrir a pasta desse caminho?", "Encontrado!", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                                if (resultado2 == DialogResult.Yes)
                                    Process.Start("explorer.exe", subdir);
                                if (resultado2 == DialogResult.Cancel)
                                    return;


                            }
                            else
                            {
                                var subarq = Directory.GetFiles(subdir);
                                foreach (var arqs in subarq)
                                {
                                    if (arqs.Contains(txtBoxArquivo.Text))
                                    {
                                        DialogResult resultado3 = MessageBox.Show(arqs + "\nDeseja abrir a pasta desse caminho?", "Encontrado!", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                                        if (resultado3 == DialogResult.Yes)
                                            Process.Start("explorer.exe", arqs);
                                        if (resultado3 == DialogResult.Cancel)
                                            return;
                                    }
                                }
                                naoencontrouArquivo = true;
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocorreu um erro: " + ex.Message);
                    continue;
                }

            }
            if (naoencontrouArquivo == true)
                MessageBox.Show("Nenhum arquivo encontrado");



        }

        private void txtBoxCaminhoPasta_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string path = dialog.SelectedPath;
                    txtBoxCaminhoPasta.Text = path;
                }
            }
        }
    }
}
