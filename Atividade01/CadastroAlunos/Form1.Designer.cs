namespace CadastroAlunos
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
            lblCadastro = new Label();
            lblNome = new Label();
            lblEmail = new Label();
            btnCadastrar = new Button();
            txtNome = new TextBox();
            txtEmail = new TextBox();
            dtgCadastro = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dtgCadastro).BeginInit();
            SuspendLayout();
            // 
            // lblCadastro
            // 
            lblCadastro.AutoSize = true;
            lblCadastro.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCadastro.Location = new Point(73, 34);
            lblCadastro.Name = "lblCadastro";
            lblCadastro.Size = new Size(223, 27);
            lblCadastro.TabIndex = 0;
            lblCadastro.Text = "Cadastro de Alunos";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(70, 77);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(43, 15);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(70, 117);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(44, 15);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "E-mail:";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(129, 143);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(135, 23);
            btnCadastrar.TabIndex = 3;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(119, 74);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(191, 23);
            txtNome.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 114);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(190, 23);
            txtEmail.TabIndex = 5;
            // 
            // dtgCadastro
            // 
            dtgCadastro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgCadastro.Location = new Point(70, 182);
            dtgCadastro.Name = "dtgCadastro";
            dtgCadastro.Size = new Size(240, 150);
            dtgCadastro.TabIndex = 6;
            dtgCadastro.CellContentClick += dtgCadastro_CellContentClick;
            dtgCadastro.Click += Form1_Load;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 377);
            Controls.Add(dtgCadastro);
            Controls.Add(txtEmail);
            Controls.Add(txtNome);
            Controls.Add(btnCadastrar);
            Controls.Add(lblEmail);
            Controls.Add(lblNome);
            Controls.Add(lblCadastro);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            Click += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dtgCadastro).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCadastro;
        private Label lblNome;
        private Label lblEmail;
        private Button btnCadastrar;
        private TextBox txtNome;
        private TextBox txtEmail;
        private DataGridView dtgCadastro;
    }
}
