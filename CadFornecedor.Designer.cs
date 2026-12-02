namespace MecanicaSistema_VTB
{
    partial class CadFornecedor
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
            maskedTextBox1 = new MaskedTextBox();
            mtxtCEP = new MaskedTextBox();
            mtxtTel = new MaskedTextBox();
            cbEstado = new ComboBox();
            txtPais = new TextBox();
            lblPais = new Label();
            lblfornecedor = new Label();
            pictureBox1 = new PictureBox();
            btnCancelar = new Button();
            btnCadastro = new Button();
            btnLimpar = new Button();
            lblEstado = new Label();
            txtCidade = new TextBox();
            lblCidade = new Label();
            txtBairro = new TextBox();
            lblBairro = new Label();
            txtNumero = new TextBox();
            lblnumero = new Label();
            txtRua = new TextBox();
            lblRua = new Label();
            lblCEP = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblTel = new Label();
            txtcod = new TextBox();
            lblCodigo = new Label();
            lblCNPJ = new Label();
            txtNome = new TextBox();
            lblNome = new Label();
            label11 = new Label();
            txtComplemento = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(182, 123);
            maskedTextBox1.Mask = "AA.AAA.AAA/AAAA-00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(200, 23);
            maskedTextBox1.TabIndex = 70;
            // 
            // mtxtCEP
            // 
            mtxtCEP.Location = new Point(507, 80);
            mtxtCEP.Mask = "99999-999";
            mtxtCEP.Name = "mtxtCEP";
            mtxtCEP.Size = new Size(127, 23);
            mtxtCEP.TabIndex = 69;
            // 
            // mtxtTel
            // 
            mtxtTel.Location = new Point(182, 190);
            mtxtTel.Mask = "+99 (00) 0000-0000";
            mtxtTel.Name = "mtxtTel";
            mtxtTel.Size = new Size(200, 23);
            mtxtTel.TabIndex = 68;
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Acre (AC)", "", "Alagoas (AL)", "", "Amapá (AP)", "", "Amazonas (AM)", "", "Bahia (BA)", "", "Ceará (CE)", "", "Espírito Santo (ES)", "", "Goiás (GO)", "", "Maranhão (MA)", "", "Mato Grosso (MT)", "", "Mato Grosso do Sul (MS)", "", "Minas Gerais (MG)", "", "Pará (PA)", "", "Paraíba (PB)", "", "Paraná (PR)", "", "Pernambuco (PE)", "", "Piauí (PI)", "", "Rio de Janeiro (RJ)", "", "Rio Grande do Norte (RN)", "", "Rio Grande do Sul (RS)", "", "Rondônia (RO)", "", "Roraima (RR)", "", "Santa Catarina (SC)", "", "São Paulo (SP)", "", "Sergipe (SE)", "", "Tocantins (TO)", "", "Distrito Federal (DF)" });
            cbEstado.Location = new Point(507, 259);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(127, 23);
            cbEstado.TabIndex = 67;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(507, 290);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(127, 23);
            txtPais.TabIndex = 66;
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.Font = new Font("Segoe UI", 12F);
            lblPais.Location = new Point(452, 292);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(37, 21);
            lblPais.TabIndex = 65;
            lblPais.Text = "Pais";
            // 
            // lblfornecedor
            // 
            lblfornecedor.Font = new Font("Segoe UI", 20F);
            lblfornecedor.Location = new Point(302, 25);
            lblfornecedor.Name = "lblfornecedor";
            lblfornecedor.Size = new Size(261, 49);
            lblfornecedor.TabIndex = 64;
            lblfornecedor.Text = "Cadastro fornecedor";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.nfsh_featured_image_generic_pattern_jpg_adapt_crop191x100_1200w;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(735, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(222, 107);
            pictureBox1.TabIndex = 63;
            pictureBox1.TabStop = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Font = new Font("Segoe UI", 20F);
            btnCancelar.Location = new Point(77, 359);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(209, 72);
            btnCancelar.TabIndex = 62;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnCadastro
            // 
            btnCadastro.BackColor = Color.YellowGreen;
            btnCadastro.Font = new Font("Segoe UI", 20F);
            btnCadastro.Location = new Point(363, 359);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(209, 72);
            btnCadastro.TabIndex = 61;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.UseVisualStyleBackColor = false;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.Coral;
            btnLimpar.Font = new Font("Segoe UI", 20F);
            btnLimpar.Location = new Point(663, 359);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(209, 72);
            btnLimpar.TabIndex = 60;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 12F);
            lblEstado.Location = new Point(445, 257);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(56, 21);
            lblEstado.TabIndex = 59;
            lblEstado.Text = "Estado";
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(507, 221);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(127, 23);
            txtCidade.TabIndex = 58;
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.Font = new Font("Segoe UI", 12F);
            lblCidade.Location = new Point(445, 221);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(58, 21);
            lblCidade.TabIndex = 57;
            lblCidade.Text = "Cidade";
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(507, 187);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(127, 23);
            txtBairro.TabIndex = 54;
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.Font = new Font("Segoe UI", 12F);
            lblBairro.Location = new Point(445, 187);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(52, 21);
            lblBairro.TabIndex = 53;
            lblBairro.Text = "Bairro";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(507, 148);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(127, 23);
            txtNumero.TabIndex = 52;
            // 
            // lblnumero
            // 
            lblnumero.AutoSize = true;
            lblnumero.Font = new Font("Segoe UI", 12F);
            lblnumero.Location = new Point(452, 150);
            lblnumero.Name = "lblnumero";
            lblnumero.Size = new Size(28, 21);
            lblnumero.TabIndex = 51;
            lblnumero.Text = "N°";
            // 
            // txtRua
            // 
            txtRua.Location = new Point(507, 117);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(127, 23);
            txtRua.TabIndex = 50;
            // 
            // lblRua
            // 
            lblRua.AutoSize = true;
            lblRua.Font = new Font("Segoe UI", 12F);
            lblRua.Location = new Point(450, 117);
            lblRua.Name = "lblRua";
            lblRua.Size = new Size(37, 21);
            lblRua.TabIndex = 49;
            lblRua.Text = "Rua";
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.Font = new Font("Segoe UI", 12F);
            lblCEP.Location = new Point(450, 82);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(37, 21);
            lblCEP.TabIndex = 48;
            lblCEP.Text = "CEP";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(182, 219);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 47;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F);
            lblEmail.Location = new Point(31, 227);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 21);
            lblEmail.TabIndex = 46;
            lblEmail.Text = "E-mail";
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F);
            lblTel.Location = new Point(29, 192);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(67, 21);
            lblTel.TabIndex = 43;
            lblTel.Text = "Telefone";
            // 
            // txtcod
            // 
            txtcod.Location = new Point(183, 154);
            txtcod.Name = "txtcod";
            txtcod.Size = new Size(200, 23);
            txtcod.TabIndex = 42;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 12F);
            lblCodigo.Location = new Point(24, 152);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(162, 21);
            lblCodigo.TabIndex = 41;
            lblCodigo.Text = "Codigo do fornecedor";
            // 
            // lblCNPJ
            // 
            lblCNPJ.AutoSize = true;
            lblCNPJ.Font = new Font("Segoe UI", 12F);
            lblCNPJ.Location = new Point(29, 115);
            lblCNPJ.Name = "lblCNPJ";
            lblCNPJ.Size = new Size(46, 21);
            lblCNPJ.TabIndex = 40;
            lblCNPJ.Text = "CNPJ";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(182, 87);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(200, 23);
            txtNome.TabIndex = 39;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F);
            lblNome.Location = new Point(29, 82);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(97, 21);
            lblNome.TabIndex = 38;
            lblNome.Text = "Razão Social";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F);
            label11.Location = new Point(687, 146);
            label11.Name = "label11";
            label11.Size = new Size(109, 21);
            label11.TabIndex = 55;
            label11.Text = "Complemento";
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(802, 144);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(126, 23);
            txtComplemento.TabIndex = 56;
            // 
            // CadFornecedor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(957, 450);
            Controls.Add(maskedTextBox1);
            Controls.Add(mtxtCEP);
            Controls.Add(mtxtTel);
            Controls.Add(cbEstado);
            Controls.Add(txtPais);
            Controls.Add(lblPais);
            Controls.Add(lblfornecedor);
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
            Controls.Add(lblTel);
            Controls.Add(txtcod);
            Controls.Add(lblCodigo);
            Controls.Add(lblCNPJ);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Name = "CadFornecedor";
            Text = "CadFornecedor";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox mtxtCEP;
        private MaskedTextBox mtxtTel;
        private ComboBox cbEstado;
        private TextBox txtPais;
        private Label lblPais;
        private Label lblfornecedor;
        private PictureBox pictureBox1;
        private Button btnCancelar;
        private Button btnCadastro;
        private Button btnLimpar;
        private Label lblEstado;
        private TextBox txtCidade;
        private Label lblCidade;
        private TextBox txtBairro;
        private Label lblBairro;
        private TextBox txtNumero;
        private Label lblnumero;
        private TextBox txtRua;
        private Label lblRua;
        private Label lblCEP;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblTel;
        private TextBox txtcod;
        private Label lblCodigo;
        private Label lblCNPJ;
        private TextBox txtNome;
        private Label lblNome;
        private Label label11;
        private TextBox txtComplemento;
    }
}