namespace Buscador_de_Pastas_ou_Arquivos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtBoxCaminhoPasta = new TextBox();
            txtBoxArquivo = new TextBox();
            lblCaminhoPasta = new Label();
            lblArquivo = new Label();
            bttBuscar = new Button();
            btnSelecionar = new Button();
            SuspendLayout();
            // 
            // txtBoxCaminhoPasta
            // 
            txtBoxCaminhoPasta.Location = new Point(12, 45);
            txtBoxCaminhoPasta.Name = "txtBoxCaminhoPasta";
            txtBoxCaminhoPasta.Size = new Size(398, 23);
            txtBoxCaminhoPasta.TabIndex = 0;
            txtBoxCaminhoPasta.TextChanged += txtBoxCaminhoPasta_TextChanged;
            // 
            // txtBoxArquivo
            // 
            txtBoxArquivo.Location = new Point(12, 117);
            txtBoxArquivo.Name = "txtBoxArquivo";
            txtBoxArquivo.Size = new Size(468, 23);
            txtBoxArquivo.TabIndex = 1;
            // 
            // lblCaminhoPasta
            // 
            lblCaminhoPasta.AutoSize = true;
            lblCaminhoPasta.Location = new Point(17, 18);
            lblCaminhoPasta.Name = "lblCaminhoPasta";
            lblCaminhoPasta.Size = new Size(184, 15);
            lblCaminhoPasta.TabIndex = 2;
            lblCaminhoPasta.Text = "Caminho da Pasta (Onde buscar):";
            // 
            // lblArquivo
            // 
            lblArquivo.AutoSize = true;
            lblArquivo.Location = new Point(17, 90);
            lblArquivo.Name = "lblArquivo";
            lblArquivo.Size = new Size(463, 15);
            lblArquivo.TabIndex = 3;
            lblArquivo.Text = "Nome do Arquivo/Pasta que deseja buscar (Para pasta: \"\\Nome da Pasta\\\" sem aspas):";
            // 
            // bttBuscar
            // 
            bttBuscar.Location = new Point(12, 173);
            bttBuscar.Name = "bttBuscar";
            bttBuscar.Size = new Size(158, 48);
            bttBuscar.TabIndex = 4;
            bttBuscar.Text = "Buscar";
            bttBuscar.UseVisualStyleBackColor = true;
            bttBuscar.Click += bttBuscar_Click;
            // 
            // btnSelecionar
            // 
            btnSelecionar.Location = new Point(428, 45);
            btnSelecionar.Name = "btnSelecionar";
            btnSelecionar.Size = new Size(104, 23);
            btnSelecionar.TabIndex = 5;
            btnSelecionar.Text = "Selecionar Pasta";
            btnSelecionar.UseVisualStyleBackColor = true;
            btnSelecionar.Click += btnSelecionar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 253);
            Controls.Add(btnSelecionar);
            Controls.Add(bttBuscar);
            Controls.Add(lblArquivo);
            Controls.Add(lblCaminhoPasta);
            Controls.Add(txtBoxArquivo);
            Controls.Add(txtBoxCaminhoPasta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Buscador de Arquivos";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBoxCaminhoPasta;
        private TextBox txtBoxArquivo;
        private Label lblCaminhoPasta;
        private Label lblArquivo;
        private Button bttBuscar;
        private Button btnSelecionar;
    }
}
