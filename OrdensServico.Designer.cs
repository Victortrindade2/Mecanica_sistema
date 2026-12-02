namespace MecanicaSistema_VTB
{
    partial class OrdensServico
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
            this.mtxtValor = new MaskedTextBox();
            txtPais = new TextBox();
            lblPrazo = new Label();
            lblOrdens = new Label();
            pictureBox1 = new PictureBox();
            btnCancelar = new Button();
            btnCadastro = new Button();
            btnLimpar = new Button();
            lblResponsavel = new Label();
            txtBairro = new TextBox();
            lblStatus = new Label();
            txtNumero = new TextBox();
            lblmateriais = new Label();
            txtdescricao = new TextBox();
            lblRua = new Label();
            this.lblValor = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblAbertura = new Label();
            lblTel = new Label();
            txtcod = new TextBox();
            lblCodigo = new Label();
            lblNomeCliente = new Label();
            txtOS = new TextBox();
            lblOS = new Label();
            txtdataAbertura = new TextBox();
            mtxtTel = new MaskedTextBox();
            txtResponsavel = new TextBox();
            textBox1 = new TextBox();
            lblItem = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(151, 138);
            maskedTextBox1.Mask = "000.000.000-00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(200, 23);
            maskedTextBox1.TabIndex = 70;
            // 
            // mtxtValor
            // 
            this.mtxtValor.Location = new Point(502, 95);
            this.mtxtValor.Mask = "000.000.00";
            this.mtxtValor.Name = "mtxtValor";
            this.mtxtValor.Size = new Size(127, 23);
            this.mtxtValor.TabIndex = 69;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(502, 270);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(127, 23);
            txtPais.TabIndex = 66;
            // 
            // lblPrazo
            // 
            lblPrazo.AutoSize = true;
            lblPrazo.Font = new Font("Segoe UI", 12F);
            lblPrazo.Location = new Point(431, 272);
            lblPrazo.Name = "lblPrazo";
            lblPrazo.Size = new Size(49, 21);
            lblPrazo.TabIndex = 65;
            lblPrazo.Text = "Prazo";
            // 
            // lblOrdens
            // 
            lblOrdens.Font = new Font("Segoe UI", 20F);
            lblOrdens.Location = new Point(266, 23);
            lblOrdens.Name = "lblOrdens";
            lblOrdens.Size = new Size(261, 49);
            lblOrdens.TabIndex = 64;
            lblOrdens.Text = "Ordens de serviço";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.nfsh_featured_image_generic_pattern_jpg_adapt_crop191x100_1200w;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(742, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 100);
            pictureBox1.TabIndex = 63;
            pictureBox1.TabStop = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Font = new Font("Segoe UI", 20F);
            btnCancelar.Location = new Point(46, 374);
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
            btnCadastro.Location = new Point(332, 374);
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
            btnLimpar.Location = new Point(632, 374);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(209, 72);
            btnLimpar.TabIndex = 60;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // lblResponsavel
            // 
            lblResponsavel.AutoSize = true;
            lblResponsavel.Font = new Font("Segoe UI", 12F);
            lblResponsavel.Location = new Point(414, 233);
            lblResponsavel.Name = "lblResponsavel";
            lblResponsavel.Size = new Size(90, 21);
            lblResponsavel.TabIndex = 59;
            lblResponsavel.Text = "Reponsavel";
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(502, 202);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(127, 23);
            txtBairro.TabIndex = 54;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.Location = new Point(414, 202);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 21);
            lblStatus.TabIndex = 53;
            lblStatus.Text = "Status";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(502, 163);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(127, 23);
            txtNumero.TabIndex = 52;
            // 
            // lblmateriais
            // 
            lblmateriais.AutoSize = true;
            lblmateriais.Font = new Font("Segoe UI", 12F);
            lblmateriais.Location = new Point(421, 167);
            lblmateriais.Name = "lblmateriais";
            lblmateriais.Size = new Size(74, 21);
            lblmateriais.TabIndex = 51;
            lblmateriais.Text = "Materiais";
            // 
            // txtdescricao
            // 
            txtdescricao.Location = new Point(502, 130);
            txtdescricao.Name = "txtdescricao";
            txtdescricao.Size = new Size(127, 23);
            txtdescricao.TabIndex = 50;
            // 
            // lblRua
            // 
            lblRua.AutoSize = true;
            lblRua.Font = new Font("Segoe UI", 12F);
            lblRua.Location = new Point(419, 132);
            lblRua.Name = "lblRua";
            lblRua.Size = new Size(77, 21);
            lblRua.TabIndex = 49;
            lblRua.Text = "Descrição";
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Font = new Font("Segoe UI", 12F);
            this.lblValor.Location = new Point(419, 97);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new Size(46, 21);
            this.lblValor.TabIndex = 48;
            this.lblValor.Text = "Valor";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(151, 260);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 47;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F);
            lblEmail.Location = new Point(0, 268);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 21);
            lblEmail.TabIndex = 46;
            lblEmail.Text = "E-mail";
            // 
            // lblAbertura
            // 
            lblAbertura.AutoSize = true;
            lblAbertura.Font = new Font("Segoe UI", 12F);
            lblAbertura.Location = new Point(-2, 202);
            lblAbertura.Name = "lblAbertura";
            lblAbertura.Size = new Size(126, 21);
            lblAbertura.TabIndex = 45;
            lblAbertura.Text = "Data de abertura";
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F);
            lblTel.Location = new Point(-2, 233);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(67, 21);
            lblTel.TabIndex = 43;
            lblTel.Text = "Telefone";
            // 
            // txtcod
            // 
            txtcod.Location = new Point(151, 167);
            txtcod.Name = "txtcod";
            txtcod.Size = new Size(200, 23);
            txtcod.TabIndex = 42;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 12F);
            lblCodigo.Location = new Point(-2, 165);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(131, 21);
            lblCodigo.TabIndex = 41;
            lblCodigo.Text = "Codigo do cliente";
            // 
            // lblNomeCliente
            // 
            lblNomeCliente.AutoSize = true;
            lblNomeCliente.Font = new Font("Segoe UI", 12F);
            lblNomeCliente.Location = new Point(-2, 130);
            lblNomeCliente.Name = "lblNomeCliente";
            lblNomeCliente.Size = new Size(53, 21);
            lblNomeCliente.TabIndex = 40;
            lblNomeCliente.Text = "Nome";
            // 
            // txtOS
            // 
            txtOS.Location = new Point(151, 102);
            txtOS.Name = "txtOS";
            txtOS.Size = new Size(200, 23);
            txtOS.TabIndex = 39;
            // 
            // lblOS
            // 
            lblOS.AutoSize = true;
            lblOS.Font = new Font("Segoe UI", 12F);
            lblOS.Location = new Point(-2, 97);
            lblOS.Name = "lblOS";
            lblOS.Size = new Size(114, 21);
            lblOS.TabIndex = 38;
            lblOS.Text = "Número da OS";
            // 
            // txtdataAbertura
            // 
            txtdataAbertura.Location = new Point(151, 202);
            txtdataAbertura.Name = "txtdataAbertura";
            txtdataAbertura.Size = new Size(200, 23);
            txtdataAbertura.TabIndex = 71;
            // 
            // mtxtTel
            // 
            mtxtTel.Location = new Point(151, 231);
            mtxtTel.Mask = "+99 (00) 0000-0000";
            mtxtTel.Name = "mtxtTel";
            mtxtTel.Size = new Size(200, 23);
            mtxtTel.TabIndex = 72;
            // 
            // txtResponsavel
            // 
            txtResponsavel.Location = new Point(502, 235);
            txtResponsavel.Name = "txtResponsavel";
            txtResponsavel.Size = new Size(127, 23);
            txtResponsavel.TabIndex = 73;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(502, 308);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(127, 23);
            textBox1.TabIndex = 74;
            // 
            // lblItem
            // 
            lblItem.AutoSize = true;
            lblItem.Font = new Font("Segoe UI", 12F);
            lblItem.Location = new Point(431, 306);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(41, 21);
            lblItem.TabIndex = 75;
            lblItem.Text = "Item";
            // 
            // OrdensServico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(894, 480);
            Controls.Add(lblItem);
            Controls.Add(textBox1);
            Controls.Add(txtResponsavel);
            Controls.Add(mtxtTel);
            Controls.Add(txtdataAbertura);
            Controls.Add(maskedTextBox1);
            Controls.Add(this.mtxtValor);
            Controls.Add(txtPais);
            Controls.Add(lblPrazo);
            Controls.Add(lblOrdens);
            Controls.Add(pictureBox1);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastro);
            Controls.Add(btnLimpar);
            Controls.Add(lblResponsavel);
            Controls.Add(txtBairro);
            Controls.Add(lblStatus);
            Controls.Add(txtNumero);
            Controls.Add(lblmateriais);
            Controls.Add(txtdescricao);
            Controls.Add(lblRua);
            Controls.Add(this.lblValor);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(lblAbertura);
            Controls.Add(lblTel);
            Controls.Add(txtcod);
            Controls.Add(lblCodigo);
            Controls.Add(lblNomeCliente);
            Controls.Add(txtOS);
            Controls.Add(lblOS);
            Name = "OrdensServico";
            Text = "OrdensServico";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox mtxtCEP;
        private TextBox txtPais;
        private Label lblPrazo;
        private Label lblOrdens;
        private PictureBox pictureBox1;
        private Button btnCancelar;
        private Button btnCadastro;
        private Button btnLimpar;
        private Label lblResponsavel;
        private TextBox txtBairro;
        private Label lblStatus;
        private TextBox txtNumero;
        private Label lblmateriais;
        private TextBox txtdescricao;
        private Label lblRua;
        private Label lblCEP;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblAbertura;
        private Label lblTel;
        private TextBox txtcod;
        private Label lblCodigo;
        private Label lblNomeCliente;
        private TextBox txtOS;
        private Label lblOS;
        private TextBox txtdataAbertura;
        private MaskedTextBox mtxtTel;
        private TextBox txtResponsavel;
        private TextBox textBox1;
        private Label lblItem;
    }
}