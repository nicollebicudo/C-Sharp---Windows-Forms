/* *******************************************************************
* Colegio Técnico Antônio Teixeira Fernandes (Univap)
* Curso Técnico em Informática - Data de Entrega: 26/08/2025
* Autores do Projeto: Nicolle Fernandes Bicudo
*                     Murilo de Faria da Rosa
* Turma: 2F
* Atividade Projeto
*
* ************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtBox_FC.Visible = false;
            txtBox_Nota.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_Nota.AppendText("LANCHONETE" + Environment.NewLine);
            txtBox_Nota.AppendText(Environment.NewLine);
            txtBox_Nota.AppendText("Data: " + DateTime.Now.ToString("dddd") + ", " + data.ToString("dd/MM/yyyy") + Environment.NewLine);
            txtBox_Nota.AppendText("Hora: " + data.ToString("HH:mm:ss") + Environment.NewLine);
            txtBox_Nota.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_Nota.AppendText("PRODUTOS:" + Environment.NewLine);

            txtBox_FC.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_FC.AppendText("VENDA" + Environment.NewLine);
            txtBox_FC.AppendText(Environment.NewLine);
            txtBox_FC.AppendText("Data: " + DateTime.Now.ToString("dddd") + ", " + data.ToString("dd/MM/yyyy") + Environment.NewLine);
            txtBox_FC.AppendText("Hora: " + data.ToString("HH:mm:ss") + Environment.NewLine);
       
        }

        DateTime data = DateTime.Now;
        double subtotal = 0.0;
        double troco = 0.0;
        double vInicial = 0.0;
        double valor = 0.0;
        int centavos = 0;
        double preco = 0.0;
        int contador = 1;
        int contador2 = 1;
    
        

//******************************************BOTÕES CALCULADORA*******************************************************


        private void btn0_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 0;  
            double valor = centavos / 100.0;  
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 1;  
            double valor = centavos / 100.0;  
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 2;  
            double valor = centavos / 100.0;  
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 3;  
            double valor = centavos / 100.0;  
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 4; 
            double valor = centavos / 100.0;  
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 5;
            double valor = centavos / 100.0;
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 6;
            double valor = centavos / 100.0;
            lbl_P.Text = String.Format("{0:C2}", valor);
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 7;
            double valor = centavos / 100.0;
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 8;
            double valor = centavos / 100.0;
            lbl_P.Text = String.Format("{0:C2}", valor);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            centavos = centavos * 10 + 9;
            double valor = centavos / 100.0;
            lbl_P.Text = String.Format("{0:C2}", valor);
        }


        //**************************************ADICIONANDO PRODUTO***********************************************

        private void btnAP_Click(object sender, EventArgs e)
        {
            if (contador == 1)
            {
                vInicial = double.Parse(txtBox_ViP.Text);
                txtBox_ViP.Enabled = false;
            }
            contador = 2;
            string nomeProduto = txtBox_NP.Text;
            preco = centavos / 100.0;
            subtotal += preco;
            string precoFormatado = $"R$ {preco:F2}";
            txtBox_Nota.AppendText(String.Format("{0,-30}{1,30}", nomeProduto.ToString(), precoFormatado.ToString() + Environment.NewLine));
            txtBox_NP.Text = "";
            lbl_P.Text = "";
            centavos = 0;
        }


        //**************************************FINALIZANDO COMPRA************************************************

        private void btnFC_Click(object sender, EventArgs e)
        {
            txtBox_VePc.Enabled = true;
            button_CP.Enabled = true;
            txtBox_Nota.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_Nota.AppendText(Environment.NewLine);
            txtBox_Nota.AppendText("SUBTOTAL: " + subtotal.ToString() + Environment.NewLine);
        }

        //***************************************CONFIRMANDO PAGAMENTO********************************************
        private void button_CP_Click(object sender, EventArgs e)
        {
            double pagamento = double.Parse(txtBox_VePc.Text);
            troco = pagamento - subtotal;
            vInicial += pagamento;
            vInicial -= troco;

            if (troco < 0)
            {
                MessageBox.Show("PAGAMENTO INSUFICIENTE! COMPRA RECUSADA");
                return;
            }


            txtBox_Nota.AppendText("VALOR PAGO: " + pagamento.ToString() + Environment.NewLine);
            txtBox_Nota.AppendText(String.Format("TROCO: {0:0.00}", troco) + Environment.NewLine);
            txtBox_Nota.AppendText(Environment.NewLine);
            txtBox_Nota.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_Nota.AppendText("OBRIGADO PELA PREFERÊNCIA!!" + Environment.NewLine);
        }

        //***********************************************NOVA VENDA**********************************************************
        private void btnLnV_Click(object sender, EventArgs e)
        {
            if (contador2==2)
            {

                txtBox_FC.AppendText("---------------------------------------------------" + Environment.NewLine);
                txtBox_FC.AppendText("VENDA" + Environment.NewLine);
                txtBox_FC.AppendText(Environment.NewLine);
                txtBox_FC.AppendText("Data: " + DateTime.Now.ToString("dddd") + ", " + data.ToString("dd/MM/yyyy") + Environment.NewLine);
                txtBox_FC.AppendText("Hora: " + data.ToString("HH:mm:ss") + Environment.NewLine);

            }
            contador2 = 2;
            txtBox_FC.AppendText("VALOR:" + $" R$ {preco:F2}" +Environment.NewLine);
            txtBox_FC.AppendText(Environment.NewLine);

            subtotal = 0.0;
            troco = 0.0;
            valor = 0.0;
            centavos = 0;
            txtBox_ViP.Text = "";
            txtBox_VePc.Text = "";
            txtBox_NP.Text = "";
            txtBox_VePc.Enabled = false;
            button_CP.Enabled = false;
            txtBox_ViP.Enabled = false;
            txtBox_Nota.Text = "";
            txtBox_Nota.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_Nota.AppendText("LANCHONETE" + Environment.NewLine);
            txtBox_Nota.AppendText(Environment.NewLine);
            txtBox_Nota.AppendText("Data: " + DateTime.Now.ToString("dddd") + ", " + data.ToString("dd/MM/yyyy") + Environment.NewLine);
            txtBox_Nota.AppendText("Hora: " + data.ToString("HH:mm:ss") + Environment.NewLine);
            txtBox_Nota.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_Nota.AppendText("PRODUTOS:" + Environment.NewLine);

        }

        //*********************************************FECHANDO O CAIXA*************************************************************
        private void button16_Click(object sender, EventArgs e)
        {
            txtBox_FC.AppendText("---------------------------------------------------" + Environment.NewLine);
            txtBox_FC.AppendText("VALOR FINAL DO CAIXA:" + $" R$ {vInicial:F2}");
            MessageBox.Show("VALOR FINAL DO CAIXA:" + $" R$ {vInicial:F2}");
        }
    }
}
