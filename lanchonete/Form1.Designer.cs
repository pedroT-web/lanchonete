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
            this.labelCadastro = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelProduto = new System.Windows.Forms.Label();
            this.labelPreco = new System.Windows.Forms.Label();
            this.labelRetirada = new System.Windows.Forms.Label();
            this.labelLista = new System.Windows.Forms.Label();
            this.labelValores = new System.Windows.Forms.Label();
            this.listBoxPedidos = new System.Windows.Forms.ListBox();
            this.listBoxValores = new System.Windows.Forms.ListBox();
            this.checkBoxRetirada = new System.Windows.Forms.CheckBox();
            this.checkBoxEntrega = new System.Windows.Forms.CheckBox();
            this.comboBoxProdutos = new System.Windows.Forms.ComboBox();
            this.botaoEnviar = new System.Windows.Forms.Button();
            this.botãoCancelar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelTotal = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labelCadastro
            // 
            this.labelCadastro.AutoSize = true;
            this.labelCadastro.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCadastro.Location = new System.Drawing.Point(13, 29);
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
            this.label2.Location = new System.Drawing.Point(526, 29);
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
            this.labelProduto.Location = new System.Drawing.Point(31, 75);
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
            this.labelPreco.Location = new System.Drawing.Point(58, 112);
            this.labelPreco.Name = "labelPreco";
            this.labelPreco.Size = new System.Drawing.Size(133, 24);
            this.labelPreco.TabIndex = 3;
            this.labelPreco.Text = "Preço Unitário:";
            // 
            // labelRetirada
            // 
            this.labelRetirada.AutoSize = true;
            this.labelRetirada.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRetirada.Location = new System.Drawing.Point(58, 271);
            this.labelRetirada.Name = "labelRetirada";
            this.labelRetirada.Size = new System.Drawing.Size(123, 16);
            this.labelRetirada.TabIndex = 4;
            this.labelRetirada.Text = "Forma de Retirada:";
            // 
            // labelLista
            // 
            this.labelLista.AutoSize = true;
            this.labelLista.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLista.Location = new System.Drawing.Point(721, 131);
            this.labelLista.Name = "labelLista";
            this.labelLista.Size = new System.Drawing.Size(126, 20);
            this.labelLista.TabIndex = 5;
            this.labelLista.Text = "Lista de Pedidos";
            // 
            // labelValores
            // 
            this.labelValores.AutoSize = true;
            this.labelValores.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelValores.Location = new System.Drawing.Point(954, 131);
            this.labelValores.Name = "labelValores";
            this.labelValores.Size = new System.Drawing.Size(63, 20);
            this.labelValores.TabIndex = 6;
            this.labelValores.Text = "Valores";
            // 
            // listBoxPedidos
            // 
            this.listBoxPedidos.FormattingEnabled = true;
            this.listBoxPedidos.Location = new System.Drawing.Point(646, 154);
            this.listBoxPedidos.Name = "listBoxPedidos";
            this.listBoxPedidos.Size = new System.Drawing.Size(292, 316);
            this.listBoxPedidos.TabIndex = 8;
            // 
            // listBoxValores
            // 
            this.listBoxValores.FormattingEnabled = true;
            this.listBoxValores.Location = new System.Drawing.Point(944, 154);
            this.listBoxValores.Name = "listBoxValores";
            this.listBoxValores.Size = new System.Drawing.Size(98, 316);
            this.listBoxValores.TabIndex = 9;
            // 
            // checkBoxRetirada
            // 
            this.checkBoxRetirada.AutoSize = true;
            this.checkBoxRetirada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxRetirada.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxRetirada.Location = new System.Drawing.Point(197, 270);
            this.checkBoxRetirada.Name = "checkBoxRetirada";
            this.checkBoxRetirada.Size = new System.Drawing.Size(78, 20);
            this.checkBoxRetirada.TabIndex = 10;
            this.checkBoxRetirada.Text = "Retirada";
            this.checkBoxRetirada.UseVisualStyleBackColor = true;
            // 
            // checkBoxEntrega
            // 
            this.checkBoxEntrega.AutoSize = true;
            this.checkBoxEntrega.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxEntrega.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxEntrega.Location = new System.Drawing.Point(288, 270);
            this.checkBoxEntrega.Name = "checkBoxEntrega";
            this.checkBoxEntrega.Size = new System.Drawing.Size(73, 20);
            this.checkBoxEntrega.TabIndex = 11;
            this.checkBoxEntrega.Text = "Entrega";
            this.checkBoxEntrega.UseVisualStyleBackColor = true;
            // 
            // comboBoxProdutos
            // 
            this.comboBoxProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxProdutos.FormattingEnabled = true;
            this.comboBoxProdutos.Location = new System.Drawing.Point(197, 72);
            this.comboBoxProdutos.Name = "comboBoxProdutos";
            this.comboBoxProdutos.Size = new System.Drawing.Size(222, 32);
            this.comboBoxProdutos.TabIndex = 12;
            // 
            // botaoEnviar
            // 
            this.botaoEnviar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoEnviar.Location = new System.Drawing.Point(17, 175);
            this.botaoEnviar.Name = "botaoEnviar";
            this.botaoEnviar.Size = new System.Drawing.Size(174, 36);
            this.botaoEnviar.TabIndex = 13;
            this.botaoEnviar.Text = "Adicionar ao Pedido";
            this.botaoEnviar.UseVisualStyleBackColor = true;
            // 
            // botãoCancelar
            // 
            this.botãoCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botãoCancelar.Location = new System.Drawing.Point(269, 175);
            this.botãoCancelar.Name = "botãoCancelar";
            this.botãoCancelar.Size = new System.Drawing.Size(174, 36);
            this.botãoCancelar.TabIndex = 14;
            this.botãoCancelar.Text = "Cancelar Pedidos";
            this.botãoCancelar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(853, 516);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 15;
            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotal.Location = new System.Drawing.Point(755, 516);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(92, 16);
            this.labelTotal.TabIndex = 16;
            this.labelTotal.Text = "Total a Pagar:";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(629, 563);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(186, 39);
            this.button1.TabIndex = 17;
            this.button1.Text = "Fazer Pedido";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(849, 563);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(186, 39);
            this.button2.TabIndex = 18;
            this.button2.Text = "Fechar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(59, 350);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 24);
            this.label3.TabIndex = 19;
            this.label3.Text = "Nome do Cliente:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 392);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(186, 24);
            this.label4.TabIndex = 20;
            this.label4.Text = "Endereço p/ Entrega";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(30, 431);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(180, 24);
            this.label5.TabIndex = 21;
            this.label5.Text = "Telefone p/  Contato";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(98, 476);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 24);
            this.label6.TabIndex = 22;
            this.label6.Text = "Observação";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(222, 428);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(275, 29);
            this.textBox1.TabIndex = 23;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(222, 347);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(275, 29);
            this.textBox2.TabIndex = 24;
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(222, 389);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(275, 29);
            this.textBox3.TabIndex = 25;
            // 
            // textBox4
            // 
            this.textBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.Location = new System.Drawing.Point(222, 473);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(275, 29);
            this.textBox4.TabIndex = 26;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 664);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.botãoCancelar);
            this.Controls.Add(this.botaoEnviar);
            this.Controls.Add(this.comboBoxProdutos);
            this.Controls.Add(this.checkBoxEntrega);
            this.Controls.Add(this.checkBoxRetirada);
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
        private System.Windows.Forms.CheckBox checkBoxRetirada;
        private System.Windows.Forms.CheckBox checkBoxEntrega;
        private System.Windows.Forms.ComboBox comboBoxProdutos;
        private System.Windows.Forms.Button botaoEnviar;
        private System.Windows.Forms.Button botãoCancelar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
    }
}

