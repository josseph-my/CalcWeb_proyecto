using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CalculadoraWeb
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        private string operacion
        {
            get { return ViewState["operacion"] as string ?? string.Empty; }
            set { ViewState["operacion"] = value; }
        }

        //Primera fila
        protected void Bc_Click(object sender, EventArgs e)
        {
            litResultado.Text = "";
        }

        protected void Bpow_Click(object sender, EventArgs e)
        {
            operacion = "potencia";
            float valor1;
            float.TryParse(litResultado.Text, out valor1);
            ClsOperaciones.valor1 = valor1;
            litResultado.Text = string.Empty;
        }

        protected void Braiz_Click(object sender, EventArgs e)
        {
            float valor1;
            float.TryParse(litResultado.Text, out valor1);
            ClsOperaciones.valor1 = valor1;
            litResultado.Text = ClsOperaciones.metodo_raiz(ClsOperaciones.valor1).ToString();
        }

        protected void Bdiv_Click(object sender, EventArgs e)
        {
            operacion = "division";
            float valor1;
            float.TryParse(litResultado.Text, out valor1);
            ClsOperaciones.valor1 = valor1;
            litResultado.Text = string.Empty;
        }
        //Segunda fila
        protected void B7_Click(object sender, EventArgs e)
        {
            litResultado.Text += "7";
        }

        protected void B8_Click(object sender, EventArgs e)
        {
            litResultado.Text += "8";
        }

        protected void B9_Click(object sender, EventArgs e)
        {
            litResultado.Text += "9";
        }

        protected void Bx_Click(object sender, EventArgs e)
        {
            operacion = "multiplicacion";
            float valor1;
            float.TryParse(litResultado.Text, out valor1);
            ClsOperaciones.valor1 = valor1;
            litResultado.Text = string.Empty;
        }
        //Tercera fila
        protected void B4_Click(object sender, EventArgs e)
        {
            litResultado.Text += "4";
        }

        protected void B5_Click(object sender, EventArgs e)
        {
            litResultado.Text += "5";
        }

        protected void B6_Click(object sender, EventArgs e)
        {
            litResultado.Text += "6";
        }

        protected void Bmenos_Click(object sender, EventArgs e)
        {
            operacion = "resta";
            float valor1;
            float.TryParse(litResultado.Text, out valor1);
            ClsOperaciones.valor1 = valor1; 
            litResultado.Text = string.Empty;
        }
        //Cuarta fila
        protected void B1_Click(object sender, EventArgs e)
        {
            litResultado.Text += "1";
        }

        protected void B2_Click(object sender, EventArgs e)
        {
            litResultado.Text += "2";
        }

        protected void B3_Click(object sender, EventArgs e)
        {
            litResultado.Text += "3";
        }

        protected void Bsuma_Click(object sender, EventArgs e)
        {
            operacion = "suma";
            float valor1;
            float.TryParse(litResultado.Text, out valor1);
            ClsOperaciones.valor1 = valor1;
            litResultado.Text = string.Empty;
        }
        //Quinta fila
        protected void BFa_Click(object sender, EventArgs e)
        {
            int valorInt;
            int.TryParse(litResultado.Text, out valorInt);
            ClsOperaciones.valorInt = valorInt;
            long fac = ClsOperaciones.metodo_factorial(ClsOperaciones.valorInt);
            if (fac < 0)
                litResultado.Text = "Error";
            else
                litResultado.Text = fac.ToString();
        }

        protected void B0_Click(object sender, EventArgs e)
        {
            litResultado.Text += "0";
        }

        protected void BFi_Click(object sender, EventArgs e)
        {
            operacion = "fibbonaci";
            int valorInt;
            int.TryParse(litResultado.Text, out valorInt);
            ClsOperaciones.valorInt = valorInt;
            long fib = ClsOperaciones.metodo_fibbonaci(ClsOperaciones.valorInt);
            if (fib < 0)
                litResultado.Text = "Error";
            else
                litResultado.Text = fib.ToString();
        }

        protected void Bigual_Click(object sender, EventArgs e)
        {
            try
            {
                float valor2;
                float.TryParse(litResultado.Text, out valor2);
                ClsOperaciones.valor2 = valor2;
                switch (operacion)
                {
                    case "suma":
                        litResultado.Text = ClsOperaciones.metodo_sumar(ClsOperaciones.valor1, ClsOperaciones.valor2).ToString();
                        break;
                    case "resta":
                        litResultado.Text = ClsOperaciones.metodo_restar(ClsOperaciones.valor1, ClsOperaciones.valor2).ToString();
                        break;
                    case "multiplicacion":
                        litResultado.Text = ClsOperaciones.metodo_multiplicar(ClsOperaciones.valor1, ClsOperaciones.valor2).ToString();
                        break;
                    case "division":
                        if (ClsOperaciones.valor2 == 0)
                            litResultado.Text = "Error";
                        else
                            litResultado.Text = ClsOperaciones.metodo_dividir(ClsOperaciones.valor1, ClsOperaciones.valor2).ToString();
                        break;

                    case "potencia":
                        litResultado.Text = ClsOperaciones.metodo_exponente(ClsOperaciones.valor1, ClsOperaciones.valor2).ToString();
                        break;
                    
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {

                litResultado.Text = "Error: " + ex.Message;
            }
        }
    }
}