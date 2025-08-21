using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lanchonete
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void comboBoxProdutos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int produto = comboBoxProdutos.SelectedIndex;
            switch (produto)
            {
                case 0:
                    respostaUnitaria.Text = "15,00";
                    break;
                case 1:
                    respostaUnitaria.Text = "19,00";
                    break;
                case 2:
                    respostaUnitaria.Text = "28,00";
                    break;
                case 3:
                    respostaUnitaria.Text = "22,00";
                    break;
                case 4:
                    respostaUnitaria.Text = "24,00";
                    break;
                case 5:
                    respostaUnitaria.Text = "37,00";
                    break;
                default:
                    MessageBox.Show("Escolha um item por favor", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void botãoCancelar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Deseja Realmente Cancelar este pedido?", "Alerta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                listBoxPedidos.Items.Clear();
                listBoxValores.Items.Clear();
                radioButtonEntrega.Checked = false;
                radioButtonRetirada.Checked = false;
                labelPagamento.Text = "";
                textBoxNomeCliente.Visible = false;
                textBoxEndereco.Visible = false;
                textBoxTelefone.Visible = false;
                textBoxObservacao.Visible = false;

                labelNomeCliente.Visible = false;
                labelEndereco.Visible = false;
                labelTelefone.Visible = false;
                labelObservacao.Visible = false;
            }           
        }

        private void botaoEnviar_Click(object sender, EventArgs e)
        {
            if (comboBoxProdutos.Items.Count != 0)
            {
                listBoxPedidos.Items.Add(comboBoxProdutos.SelectedItem);
                listBoxValores.Items.Add(respostaUnitaria.Text);  
            }
            else
            {
                MessageBox.Show("Selecione um Item para adicionar na lista", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            total_valores();
        }

        private void radioButtonEntrega_CheckedChanged(object sender, EventArgs e)
        {
            textBoxNomeCliente.Visible = true;
            textBoxEndereco.Visible = true;
            textBoxTelefone.Visible = true;
            textBoxObservacao.Visible = true;

            labelNomeCliente.Visible = true;
            labelEndereco.Visible = true;
            labelTelefone.Visible = true;
            labelObservacao.Visible = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonRetirada_CheckedChanged(object sender, EventArgs e)
        {
            textBoxNomeCliente.Visible = false;
            textBoxEndereco.Visible = false;
            textBoxTelefone.Visible = false;
            textBoxObservacao.Visible = false;

            labelNomeCliente.Visible = false;
            labelEndereco.Visible = false;
            labelTelefone.Visible = false;
            labelObservacao.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButtonEntrega.Checked){ 
                if (textBoxNomeCliente.Text.Length == 0 || textBoxEndereco.Text.Length == 0 || textBoxTelefone.Text.Length == 0 || textBoxObservacao.Text.Length == 0)
                {
                    MessageBox.Show("Preencha os campos de endereço", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if(listBoxPedidos.Items.Count != 0){

                        MessageBox.Show("Pedido Realizado Com Sucesso!!", "Aviso", MessageBoxButtons.OK);
                    }
                    else
                    {
                        MessageBox.Show("Adicione um item para continuar o pedido", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            if (radioButtonRetirada.Checked)
            {
                if(listBoxPedidos.Items.Count != 0)
                {
                    DialogResult resultado = MessageBox.Show("Pedido Realizado Com Sucesso!!", "Aviso", MessageBoxButtons.OK);

                    if(resultado == DialogResult.OK)
                    {
                        comboBoxProdutos.SelectedIndex = -1;
                        labelPagamento.Text = null;
                        respostaUnitaria.Text = null;
                        listBoxValores.Items.Clear();
                        listBoxPedidos.Items.Clear();
                        radioButtonEntrega.Checked = false;
                        radioButtonRetirada.Checked = false;
                        textBoxNomeCliente.Visible = false;
                        textBoxEndereco.Visible = false;
                        textBoxTelefone.Visible = false;
                        textBoxObservacao.Visible = false;

                        labelNomeCliente.Visible = false;
                        labelEndereco.Visible = false;
                        labelTelefone.Visible = false;
                        labelObservacao.Visible = false;
                    }         
                }
                else
                {
                    MessageBox.Show("Adicione um item para continuar o pedido", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            if (!radioButtonEntrega.Checked  && !radioButtonRetirada.Checked)
            {
                MessageBox.Show("Escolha o tipo de entrega", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (listBoxPedidos.Items.Count == 0)
            {
                MessageBox.Show("Adicione um item para continuar o pedido", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void listBoxValores_SelectedIndexChanged(object sender, EventArgs e)
        {
         
        }

        private void labelTotal_Click(object sender, EventArgs e)
        {

        }

        private void total_valores()
        {
            decimal soma = 0;
            for (int i = 0; i < listBoxValores.Items.Count; i++)
            {
                decimal preco = Convert.ToDecimal(listBoxValores.Items[i]);
                soma += preco;

            }

            labelPagamento.Text = soma.ToString();
        }
    }
}
