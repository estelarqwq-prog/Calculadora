namespace Calculadora
{
    public partial class Form1 : Form
    {
        private bool iniciarNuevaEntrada = true;
        private string? operacionPendiente; //El sigo ? permite valores nulos
        private decimal acumulador;
        public Form1()
        {
            InitializeComponent();
        }
        public void botonDigito_Clikc(object sender, EventArgs args)
        {
            if (sender is not Button boton)
            {
                return;
            }
            AgregarAPantalla(boton.Text);
        }
        private void AgregarAPantalla(string valor)
        {
            if (iniciarNuevaEntrada)
            {
                txt_pantalla.Text = valor == "." ? "0." : valor;
                iniciarNuevaEntrada = false;
                return;
            }
            if (valor == "." && txt_pantalla.Text.Contains(".", StringComparison.Ordinal))
            {
                return;
            }
            if ((txt_pantalla.Text == "0" || txt_pantalla.Text == "-0") && valor != ".")
            {
                txt_pantalla.Text = txt_pantalla.Text.StartsWith("-", StringComparison.Ordinal) ? $"-{valor}" : valor;
                return;
            }
            txt_pantalla.Text += valor;
        }
        private void BotonOperador_Clikc(object sender, EventArgs args)
        {
            if (sender is not Button boton || boton.Tag is not string operadorSeleccionado)
            {
                return;
            }
            if (!ObtenerValorPantalla(out var valorActual))
            {
                return;
            }
            if (operacionPendiente is not null && !iniciarNuevaEntrada)
            {
                if (!AplicarOperacionPendiente(valorActual, out var resultadoIntermedio))
                {
                    return;
                }
                acumulador = resultadoIntermedio;
                txt_pantalla.Text = $"(acumulador.ToString(0.############)) {operadorSeleccionado}";
            }
            else
            {
                acumulador = valorActual;
            }
            operacionPendiente = operadorSeleccionado;
            iniciarNuevaEntrada = true;
            lblOperacion.Text = $"{acumulador.ToString("0.############")}{operadorSeleccionado}";
        }

        private bool AplicarOperacionPendiente(decimal valorActual, out decimal resultadoIntermedio)
        {
            resultadoIntermedio = acumulador;
            switch (operacionPendiente)
            {
                case "+":
                    resultadoIntermedio = acumulador + valorActual;
                    return true;
                case "-":
                    resultadoIntermedio = acumulador - valorActual;
                    return true;
                case "*":
                    resultadoIntermedio = acumulador * valorActual;
                    return true;
                case "/":
                    if (valorActual == 0)
                    {
                        MessageBox.Show("No se puede dividir entre 0", "Operacion no valida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //TODO: Limpiar pantalla
                        return false;
                    }
                    resultadoIntermedio = acumulador / valorActual;
                    return true;
                default: return false;
            }
        }

        private bool ObtenerValorPantalla(out decimal valor)
        {
            return decimal.TryParse(txt_pantalla.Text, out valor);
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (operacionPendiente is null || !ObtenerValorPantalla(out var valor))
            {
                return;
            }
            if (iniciarNuevaEntrada)
            {
                valor = acumulador;
            }
            var valorAnterior = acumulador;
            if (!AplicarOperacionPendiente(valor, out var resultado))
            {
                return;
            }
            txt_pantalla.Text = FormatearValor(resultado);
            lblOperacion.Text = $"{FormatearValor(valorAnterior)} {operacionPendiente} {FormatearValor(valor)}";
            acumulador = resultado;
            operacionPendiente = null;
            iniciarNuevaEntrada = true;
        }
        private static string FormatearValor(decimal valor)
        {
            return valor.ToString("0.############");
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (iniciarNuevaEntrada)
            {
                return;
            }
            if (txt_pantalla.Text.Length == 1 || (txt_pantalla.Text.Length == 2 && txt_pantalla.Text.StartsWith("-")))
            {
                txt_pantalla.Text = "0";
                iniciarNuevaEntrada = true;
                return;
            }
            txt_pantalla.Text = txt_pantalla.Text[..^1];//Quita el valor de la der
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            acumulador = 0;
            operacionPendiente = null;
            txt_pantalla.Text = "0";
            lblOperacion.Text = "Lista para calcular";
        }

        private void btnCambiarSigno_Click(object sender, EventArgs e)
        {
            if (!ObtenerValorPantalla(out var valorActual))
            {
                return;
            }
            if (iniciarNuevaEntrada)
            {
                return;
            }

        }

        // Hacer la funcion del boton de +/-, cambia de signo (multiplicar por -1)
    }
}
