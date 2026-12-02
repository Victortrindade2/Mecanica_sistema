namespace MecanicaSistema_VTB
{
    partial class cadCliente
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
            lblNome = new Label();
            txtNome = new TextBox();
            lblCPF = new Label();
            txtcod = new TextBox();
            lblCodigo = new Label();
            lblTel = new Label();
            dtnasc = new DateTimePicker();
            lblNasc = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblCEP = new Label();
            txtRua = new TextBox();
            lblRua = new Label();
            txtNumero = new TextBox();
            lblnumero = new Label();
            txtBairro = new TextBox();
            lblBairro = new Label();
            txtComplemento = new TextBox();
            label11 = new Label();
            txtCidade = new TextBox();
            lblCidade = new Label();
            lblEstado = new Label();
            btnLimpar = new Button();
            btnCadastro = new Button();
            btnCancelar = new Button();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            txtPais = new TextBox();
            lblPais = new Label();
            cbEstado = new ComboBox();
            mtxtCEP = new MaskedTextBox();
            maskedTextBox1 = new MaskedTextBox();
            mtxtTel = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F);
            lblNome.Location = new Point(10, 66);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(122, 21);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome completo";
            lblNome.Click += label1_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(163, 71);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(200, 23);
            txtNome.TabIndex = 1;
            txtNome.TextChanged += textBox1_TextChanged;
            // 
            // lblCPF
            // 
            lblCPF.AutoSize = true;
            lblCPF.Font = new Font("Segoe UI", 12F);
            lblCPF.Location = new Point(10, 99);
            lblCPF.Name = "lblCPF";
            lblCPF.Size = new Size(37, 21);
            lblCPF.TabIndex = 2;
            lblCPF.Text = "CPF";
            // 
            // txtcod
            // 
            txtcod.Location = new Point(163, 136);
            txtcod.Name = "txtcod";
            txtcod.Size = new Size(200, 23);
            txtcod.TabIndex = 5;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 12F);
            lblCodigo.Location = new Point(10, 134);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(131, 21);
            lblCodigo.TabIndex = 4;
            lblCodigo.Text = "Codigo do cliente";
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F);
            lblTel.Location = new Point(10, 202);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(67, 21);
            lblTel.TabIndex = 6;
            lblTel.Text = "Telefone";
            // 
            // dtnasc
            // 
            dtnasc.Location = new Point(163, 171);
            dtnasc.Name = "dtnasc";
            dtnasc.Size = new Size(200, 23);
            dtnasc.TabIndex = 8;
            // 
            // lblNasc
            // 
            lblNasc.AutoSize = true;
            lblNasc.Font = new Font("Segoe UI", 12F);
            lblNasc.Location = new Point(10, 171);
            lblNasc.Name = "lblNasc";
            lblNasc.Size = new Size(147, 21);
            lblNasc.TabIndex = 9;
            lblNasc.Text = "Data de nascimento";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(163, 229);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 12;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F);
            lblEmail.Location = new Point(12, 237);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 21);
            lblEmail.TabIndex = 11;
            lblEmail.Text = "E-mail";
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.Font = new Font("Segoe UI", 12F);
            lblCEP.Location = new Point(431, 66);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(37, 21);
            lblCEP.TabIndex = 13;
            lblCEP.Text = "CEP";
            // 
            // txtRua
            // 
            txtRua.Location = new Point(488, 101);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(127, 23);
            txtRua.TabIndex = 16;
            // 
            // lblRua
            // 
            lblRua.AutoSize = true;
            lblRua.Font = new Font("Segoe UI", 12F);
            lblRua.Location = new Point(431, 101);
            lblRua.Name = "lblRua";
            lblRua.Size = new Size(37, 21);
            lblRua.TabIndex = 15;
            lblRua.Text = "Rua";
            lblRua.Click += lblRua_Click;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(488, 132);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(127, 23);
            txtNumero.TabIndex = 18;
            // 
            // lblnumero
            // 
            lblnumero.AutoSize = true;
            lblnumero.Font = new Font("Segoe UI", 12F);
            lblnumero.Location = new Point(433, 134);
            lblnumero.Name = "lblnumero";
            lblnumero.Size = new Size(28, 21);
            lblnumero.TabIndex = 17;
            lblnumero.Text = "N°";
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(488, 171);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(127, 23);
            txtBairro.TabIndex = 20;
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.Font = new Font("Segoe UI", 12F);
            lblBairro.Location = new Point(426, 171);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(52, 21);
            lblBairro.TabIndex = 19;
            lblBairro.Text = "Bairro";
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(783, 128);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(126, 23);
            txtComplemento.TabIndex = 22;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F);
            label11.Location = new Point(668, 130);
            label11.Name = "label11";
            label11.Size = new Size(109, 21);
            label11.TabIndex = 21;
            label11.Text = "Complemento";
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(488, 205);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(127, 23);
            txtCidade.TabIndex = 24;
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.Font = new Font("Segoe UI", 12F);
            lblCidade.Location = new Point(426, 205);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(58, 21);
            lblCidade.TabIndex = 23;
            lblCidade.Text = "Cidade";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 12F);
            lblEstado.Location = new Point(426, 241);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(56, 21);
            lblEstado.TabIndex = 25;
            lblEstado.Text = "Estado";
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.Coral;
            btnLimpar.Font = new Font("Segoe UI", 20F);
            btnLimpar.Location = new Point(644, 343);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(209, 72);
            btnLimpar.TabIndex = 27;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // btnCadastro
            // 
            btnCadastro.BackColor = Color.YellowGreen;
            btnCadastro.Font = new Font("Segoe UI", 20F);
            btnCadastro.Location = new Point(344, 343);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(209, 72);
            btnCadastro.TabIndex = 28;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Font = new Font("Segoe UI", 20F);
            btnCancelar.Location = new Point(58, 343);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(209, 72);
            btnCancelar.TabIndex = 29;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.nfsh_featured_image_generic_pattern_jpg_adapt_crop191x100_1200w;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(754, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 100);
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.Font = new Font("Segoe UI", 20F);
            label14.Location = new Point(283, 9);
            label14.Name = "label14";
            label14.Size = new Size(261, 49);
            label14.TabIndex = 31;
            label14.Text = "Cadastro de cliente";
            // 
            // txtPais
            // 
            txtPais.Location = new Point(488, 274);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(127, 23);
            txtPais.TabIndex = 33;
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.Font = new Font("Segoe UI", 12F);
            lblPais.Location = new Point(433, 276);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(37, 21);
            lblPais.TabIndex = 32;
            lblPais.Text = "Pais";
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Acre (AC)", "", "Alagoas (AL)", "", "Amapá (AP)", "", "Amazonas (AM)", "", "Bahia (BA)", "", "Ceará (CE)", "", "Espírito Santo (ES)", "", "Goiás (GO)", "", "Maranhão (MA)", "", "Mato Grosso (MT)", "", "Mato Grosso do Sul (MS)", "", "Minas Gerais (MG)", "", "Pará (PA)", "", "Paraíba (PB)", "", "Paraná (PR)", "", "Pernambuco (PE)", "", "Piauí (PI)", "", "Rio de Janeiro (RJ)", "", "Rio Grande do Norte (RN)", "", "Rio Grande do Sul (RS)", "", "Rondônia (RO)", "", "Roraima (RR)", "", "Santa Catarina (SC)", "", "São Paulo (SP)", "", "Sergipe (SE)", "", "Tocantins (TO)", "", "Distrito Federal (DF)" });
            cbEstado.Location = new Point(488, 243);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(127, 23);
            cbEstado.TabIndex = 34;
            cbEstado.SelectedIndexChanged += cbEstado_SelectedIndexChanged;
            // 
            // mtxtCEP
            // 
            mtxtCEP.Location = new Point(488, 64);
            mtxtCEP.Mask = "99999-999";
            mtxtCEP.Name = "mtxtCEP";
            mtxtCEP.Size = new Size(127, 23);
            mtxtCEP.TabIndex = 36;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(163, 107);
            maskedTextBox1.Mask = "000.000.000-00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(200, 23);
            maskedTextBox1.TabIndex = 37;
            // 
            // mtxtTel
            // 
            mtxtTel.Location = new Point(163, 202);
            mtxtTel.Mask = "+99 (00) 0000-0000";
            mtxtTel.Name = "mtxtTel";
            mtxtTel.Size = new Size(200, 23);
            mtxtTel.TabIndex = 69;
            // 
            // cadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 450);
            Controls.Add(mtxtTel);
            Controls.Add(maskedTextBox1);
            Controls.Add(mtxtCEP);
            Controls.Add(cbEstado);
            Controls.Add(txtPais);
            Controls.Add(lblPais);
            Controls.Add(label14);
            Controls.Add(pictureBox1);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastro);
            Controls.Add(btnLimpar);
            Controls.Add(lblEstado);
            Controls.Add(txtCidade);
            Controls.Add(lblCidade);
            Controls.Add(txtComplemento);
            Controls.Add(label11);
            Controls.Add(txtBairro);
            Controls.Add(lblBairro);
            Controls.Add(txtNumero);
            Controls.Add(lblnumero);
            Controls.Add(txtRua);
            Controls.Add(lblRua);
            Controls.Add(lblCEP);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(lblNasc);
            Controls.Add(dtnasc);
            Controls.Add(lblTel);
            Controls.Add(txtcod);
            Controls.Add(lblCodigo);
            Controls.Add(lblCPF);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Name = "cadCliente";
            Text = "cadCliente";
            Load += cadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private TextBox txtNome;
        private Label lblCPF;
        private TextBox txtcod;
        private Label lblCodigo;
        private Label lblTel;
        private DateTimePicker dtnasc;
        private Label lblNasc;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblCEP;
        private TextBox txtRua;
        private Label lblRua;
        private TextBox txtNumero;
        private Label lblnumero;
        private TextBox txtBairro;
        private Label lblBairro;
        private TextBox txtComplemento;
        private Label label11;
        private TextBox txtCidade;
        private Label lblCidade;
        private Label lblEstado;
        private Button btnLimpar;
        private Button btnCadastro;
        private Button btnCancelar;
        private PictureBox pictureBox1;
        private Label label14;
        private TextBox txtPais;
        private Label lblPais;
        private ComboBox cbEstado;
        private MaskedTextBox mtxtCEP;
        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox mtxtTel;
    }
}