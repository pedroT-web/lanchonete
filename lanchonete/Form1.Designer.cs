namespace lanchonete
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelCadastro = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelProduto = new System.Windows.Forms.Label();
            this.labelPreco = new System.Windows.Forms.Label();
            this.labelRetirada = new System.Windows.Forms.Label();
            this.labelLista = new System.Windows.Forms.Label();
            this.labelValores = new System.Windows.Forms.Label();
            this.listBoxPedidos = new System.Windows.Forms.ListBox();
            this.listBoxValores = new System.Windows.Forms.ListBox();
            this.comboBoxProdutos = new System.Windows.Forms.ComboBox();
            this.botaoEnviar = new System.Windows.Forms.Button();
            this.botãoCancelar = new System.Windows.Forms.Button();
            this.respostaTotal = new System.Windows.Forms.Label();
            this.labelTotal = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.labelNomeCliente = new System.Windows.Forms.Label();
            this.labelEndereco = new System.Windows.Forms.Label();
            this.labelTelefone = new System.Windows.Forms.Label();
            this.labelObservacao = new System.Windows.Forms.Label();
            this.textBoxTelefone = new System.Windows.Forms.TextBox();
            this.textBoxNomeCliente = new System.Windows.Forms.TextBox();
            this.textBoxEndereco = new System.Windows.Forms.TextBox();
            this.textBoxObservacao = new System.Windows.Forms.TextBox();
            this.respostaUnitaria = new System.Windows.Forms.Label();
            this.radioButtonRetirada = new System.Windows.Forms.RadioButton();
            this.radioButtonEntrega = new System.Windows.Forms.RadioButton();
            this.labelPagamento = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelCadastro
            // 
            this.labelCadastro.AutoSize = true;
            this.labelCadastro.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCadastro.Location = new System.Drawing.Point(46, 29);
            this.labelCadastro.Name = "labelCadastro";
            this.labelCadastro.Size = new System.Drawing.Size(185, 24);
            this.labelCadastro.TabIndex = 0;
            this.labelCadastro.Text = "Cadastro de Pedidos";
            this.labelCadastro.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Showcard Gothic", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(753, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(253, 30);
            this.label2.TabIndex = 1;
            this.label2.Text = "Lanchão do Chico";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelProduto
            // 
            this.labelProduto.AutoSize = true;
            this.labelProduto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProduto.Location = new System.Drawing.Point(174, 133);
            this.labelProduto.Name = "labelProduto";
            this.labelProduto.Size = new System.Drawing.Size(160, 24);
            this.labelProduto.TabIndex = 2;
            this.labelProduto.Text = "Nome do Produto";
            this.labelProduto.Click += new System.EventHandler(this.label3_Click);
            // 
            // labelPreco
            // 
            this.labelPreco.AutoSize = true;
            this.labelPreco.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPreco.Location = new System.Drawing.Point(201, 178);
            this.labelPreco.Name = "labelPreco";
            this.labelPreco.Size = new System.Drawing.Size(133, 24);
            this.labelPreco.TabIndex = 3;
            this.labelPreco.Text = "Preço Unitário:";
            // 
            // labelRetirada
            // 
            this.labelRetirada.AutoSize = true;
            this.labelRetirada.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRetirada.Location = new System.Drawing.Point(160, 334);
            this.labelRetirada.Name = "labelRetirada";
            this.labelRetirada.Size = new System.Drawing.Size(135, 18);
            this.labelRetirada.TabIndex = 4;
            this.labelRetirada.Text = "Forma de Retirada:";
            // 
            // labelLista
            // 
            this.labelLista.AutoSize = true;
            this.labelLista.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLista.Location = new System.Drawing.Point(1079, 124);
            this.labelLista.Name = "labelLista";
            this.labelLista.Size = new System.Drawing.Size(126, 20);
            this.labelLista.TabIndex = 5;
            this.labelLista.Text = "Lista de Pedidos";
            // 
            // labelValores
            // 
            this.labelValores.AutoSize = true;
            this.labelValores.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelValores.Location = new System.Drawing.Point(1318, 124);
            this.labelValores.Name = "labelValores";
            this.labelValores.Size = new System.Drawing.Size(63, 20);
            this.labelValores.TabIndex = 6;
            this.labelValores.Text = "Valores";
            // 
            // listBoxPedidos
            // 
            this.listBoxPedidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxPedidos.FormattingEnabled = true;
            this.listBoxPedidos.ItemHeight = 20;
            this.listBoxPedidos.Location = new System.Drawing.Point(1005, 147);
            this.listBoxPedidos.Name = "listBoxPedidos";
            this.listBoxPedidos.Size = new System.Drawing.Size(291, 404);
            this.listBoxPedidos.TabIndex = 8;
            // 
            // listBoxValores
            // 
            this.listBoxValores.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxValores.FormattingEnabled = true;
            this.listBoxValores.ItemHeight = 20;
            this.listBoxValores.Location = new System.Drawing.Point(1303, 147);
            this.listBoxValores.Name = "listBoxValores";
            this.listBoxValores.Size = new System.Drawing.Size(97, 404);
            this.listBoxValores.TabIndex = 9;
            this.listBoxValores.SelectedIndexChanged += new System.EventHandler(this.listBoxValores_SelectedIndexChanged);
            // 
            // comboBoxProdutos
            // 
            this.comboBoxProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxProdutos.FormattingEnabled = true;
            this.comboBoxProdutos.Items.AddRange(new object[] {
            "x - Hamburguer",
            "x - Salada",
            "x - Bacon",
            "x - Costela",
            "x - Califórnia",
            "x - Completão"});
            this.comboBoxProdutos.Location = new System.Drawing.Point(344, 133);
            this.comboBoxProdutos.Name = "comboBoxProdutos";
            this.comboBoxProdutos.Size = new System.Drawing.Size(222, 32);
            this.comboBoxProdutos.TabIndex = 12;
            this.comboBoxProdutos.SelectedIndexChanged += new System.EventHandler(this.comboBoxProdutos_SelectedIndexChanged);
            // 
            // botaoEnviar
            // 
            this.botaoEnviar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoEnviar.Location = new System.Drawing.Point(160, 247);
            this.botaoEnviar.Name = "botaoEnviar";
            this.botaoEnviar.Size = new System.Drawing.Size(174, 36);
            this.botaoEnviar.TabIndex = 13;
            this.botaoEnviar.Text = "Adicionar ao Pedido";
            this.botaoEnviar.UseVisualStyleBackColor = true;
            this.botaoEnviar.Click += new System.EventHandler(this.botaoEnviar_Click);
            // 
            // botãoCancelar
            // 
            this.botãoCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botãoCancelar.Location = new System.Drawing.Point(388, 247);
            this.botãoCancelar.Name = "botãoCancelar";
            this.botãoCancelar.Size = new System.Drawing.Size(174, 36);
            this.botãoCancelar.TabIndex = 14;
            this.botãoCancelar.Text = "Cancelar Pedidos";
            this.botãoCancelar.UseVisualStyleBackColor = true;
            this.botãoCancelar.Click += new System.EventHandler(this.botãoCancelar_Click);
            // 
            // respostaTotal
            // 
            this.respostaTotal.AutoSize = true;
            this.respostaTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.respostaTotal.Location = new System.Drawing.Point(853, 516);
            this.respostaTotal.Name = "respostaTotal";
            this.respostaTotal.Size = new System.Drawing.Size(0, 16);
            this.respostaTotal.TabIndex = 15;
            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotal.Location = new System.Drawing.Point(1002, 600);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(92, 16);
            this.labelTotal.TabIndex = 16;
            this.labelTotal.Text = "Total a Pagar:";
            this.labelTotal.Click += new System.EventHandler(this.labelTotal_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(994, 670);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(186, 39);
            this.button1.TabIndex = 17;
            this.button1.Text = "Fazer Pedido";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(1214, 670);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(186, 39);
            this.button2.TabIndex = 18;
            this.button2.Text = "Fechar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // labelNomeCliente
            // 
            this.labelNomeCliente.AutoSize = true;
            this.labelNomeCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNomeCliente.Location = new System.Drawing.Point(177, 395);
            this.labelNomeCliente.Name = "labelNomeCliente";
            this.labelNomeCliente.Size = new System.Drawing.Size(157, 24);
            this.labelNomeCliente.TabIndex = 19;
            this.labelNomeCliente.Text = "Nome do Cliente:";
            this.labelNomeCliente.Visible = false;
            // 
            // labelEndereco
            // 
            this.labelEndereco.AutoSize = true;
            this.labelEndereco.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEndereco.Location = new System.Drawing.Point(148, 437);
            this.labelEndereco.Name = "labelEndereco";
            this.labelEndereco.Size = new System.Drawing.Size(186, 24);
            this.labelEndereco.TabIndex = 20;
            this.labelEndereco.Text = "Endereço p/ Entrega";
            this.labelEndereco.Visible = false;
            // 
            // labelTelefone
            // 
            this.labelTelefone.AutoSize = true;
            this.labelTelefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTelefone.Location = new System.Drawing.Point(148, 476);
            this.labelTelefone.Name = "labelTelefone";
            this.labelTelefone.Size = new System.Drawing.Size(180, 24);
            this.labelTelefone.TabIndex = 21;
            this.labelTelefone.Text = "Telefone p/  Contato";
            this.labelTelefone.Visible = false;
            this.labelTelefone.Click += new System.EventHandler(this.label5_Click);
            // 
            // labelObservacao
            // 
            this.labelObservacao.AutoSize = true;
            this.labelObservacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelObservacao.Location = new System.Drawing.Point(216, 521);
            this.labelObservacao.Name = "labelObservacao";
            this.labelObservacao.Size = new System.Drawing.Size(112, 24);
            this.labelObservacao.TabIndex = 22;
            this.labelObservacao.Text = "Observação";
            this.labelObservacao.Visible = false;
            // 
            // textBoxTelefone
            // 
            this.textBoxTelefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxTelefone.Location = new System.Drawing.Point(340, 473);
            this.textBoxTelefone.Name = "textBoxTelefone";
            this.textBoxTelefone.Size = new System.Drawing.Size(275, 29);
            this.textBoxTelefone.TabIndex = 23;
            this.textBoxTelefone.Visible = false;
            this.textBoxTelefone.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBoxNomeCliente
            // 
            this.textBoxNomeCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNomeCliente.Location = new System.Drawing.Point(340, 392);
            this.textBoxNomeCliente.Name = "textBoxNomeCliente";
            this.textBoxNomeCliente.Size = new System.Drawing.Size(275, 29);
            this.textBoxNomeCliente.TabIndex = 24;
            this.textBoxNomeCliente.Visible = false;
            // 
            // textBoxEndereco
            // 
            this.textBoxEndereco.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEndereco.Location = new System.Drawing.Point(340, 434);
            this.textBoxEndereco.Name = "textBoxEndereco";
            this.textBoxEndereco.Size = new System.Drawing.Size(275, 29);
            this.textBoxEndereco.TabIndex = 25;
            this.textBoxEndereco.Visible = false;
            // 
            // textBoxObservacao
            // 
            this.textBoxObservacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxObservacao.Location = new System.Drawing.Point(340, 518);
            this.textBoxObservacao.Name = "textBoxObservacao";
            this.textBoxObservacao.Size = new System.Drawing.Size(275, 29);
            this.textBoxObservacao.TabIndex = 26;
            this.textBoxObservacao.Visible = false;
            // 
            // respostaUnitaria
            // 
            this.respostaUnitaria.AutoSize = true;
            this.respostaUnitaria.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.respostaUnitaria.Location = new System.Drawing.Point(340, 178);
            this.respostaUnitaria.Name = "respostaUnitaria";
            this.respostaUnitaria.Size = new System.Drawing.Size(0, 24);
            this.respostaUnitaria.TabIndex = 27;
            // 
            // radioButtonRetirada
            // 
            this.radioButtonRetirada.AutoSize = true;
            this.radioButtonRetirada.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonRetirada.Location = new System.Drawing.Point(319, 332);
            this.radioButtonRetirada.Name = "radioButtonRetirada";
            this.radioButtonRetirada.Size = new System.Drawing.Size(81, 22);
            this.radioButtonRetirada.TabIndex = 28;
            this.radioButtonRetirada.TabStop = true;
            this.radioButtonRetirada.Text = "Retirada";
            this.radioButtonRetirada.UseVisualStyleBackColor = true;
            this.radioButtonRetirada.CheckedChanged += new System.EventHandler(this.radioButtonRetirada_CheckedChanged);
            // 
            // radioButtonEntrega
            // 
            this.radioButtonEntrega.AutoSize = true;
            this.radioButtonEntrega.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonEntrega.Location = new System.Drawing.Point(412, 332);
            this.radioButtonEntrega.Name = "radioButtonEntrega";
            this.radioButtonEntrega.Size = new System.Drawing.Size(77, 22);
            this.radioButtonEntrega.TabIndex = 29;
            this.radioButtonEntrega.TabStop = true;
            this.radioButtonEntrega.Text = "Entrega";
            this.radioButtonEntrega.UseVisualStyleBackColor = true;
            this.radioButtonEntrega.CheckedChanged += new System.EventHandler(this.radioButtonEntrega_CheckedChanged);
            // 
            // labelPagamento
            // 
            this.labelPagamento.AutoSize = true;
            this.labelPagamento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPagamento.Location = new System.Drawing.Point(1100, 596);
            this.labelPagamento.Name = "labelPagamento";
            this.labelPagamento.Size = new System.Drawing.Size(0, 20);
            this.labelPagamento.TabIndex = 30;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1535, 771);
            this.Controls.Add(this.labelPagamento);
            this.Controls.Add(this.radioButtonEntrega);
            this.Controls.Add(this.radioButtonRetirada);
            this.Controls.Add(this.respostaUnitaria);
            this.Controls.Add(this.textBoxObservacao);
            this.Controls.Add(this.textBoxEndereco);
            this.Controls.Add(this.textBoxNomeCliente);
            this.Controls.Add(this.textBoxTelefone);
            this.Controls.Add(this.labelObservacao);
            this.Controls.Add(this.labelTelefone);
            this.Controls.Add(this.labelEndereco);
            this.Controls.Add(this.labelNomeCliente);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.respostaTotal);
            this.Controls.Add(this.botãoCancelar);
            this.Controls.Add(this.botaoEnviar);
            this.Controls.Add(this.comboBoxProdutos);
            this.Controls.Add(this.listBoxValores);
            this.Controls.Add(this.listBoxPedidos);
            this.Controls.Add(this.labelValores);
            this.Controls.Add(this.labelLista);
            this.Controls.Add(this.labelRetirada);
            this.Controls.Add(this.labelPreco);
            this.Controls.Add(this.labelProduto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelCadastro);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCadastro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelProduto;
        private System.Windows.Forms.Label labelPreco;
        private System.Windows.Forms.Label labelRetirada;
        private System.Windows.Forms.Label labelLista;
        private System.Windows.Forms.Label labelValores;
        private System.Windows.Forms.ListBox listBoxPedidos;
        private System.Windows.Forms.ListBox listBoxValores;
        private System.Windows.Forms.ComboBox comboBoxProdutos;
        private System.Windows.Forms.Button botaoEnviar;
        private System.Windows.Forms.Button botãoCancelar;
        private System.Windows.Forms.Label respostaTotal;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label labelNomeCliente;
        private System.Windows.Forms.Label labelEndereco;
        private System.Windows.Forms.Label labelTelefone;
        private System.Windows.Forms.Label labelObservacao;
        private System.Windows.Forms.TextBox textBoxTelefone;
        private System.Windows.Forms.TextBox textBoxNomeCliente;
        private System.Windows.Forms.TextBox textBoxEndereco;
        private System.Windows.Forms.TextBox textBoxObservacao;
        private System.Windows.Forms.Label respostaUnitaria;
        private System.Windows.Forms.RadioButton radioButtonRetirada;
        private System.Windows.Forms.RadioButton radioButtonEntrega;
        private System.Windows.Forms.Label labelPagamento;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

