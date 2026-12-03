using System;
using System.Globalization;
using System.Windows.Forms;

namespace FitZona
{
    public partial class Form1 : Form
    {
        #region Constantes (precios y porcentajes)

        private const decimal PRECIO_BASICO = 1200m;
        private const decimal PRECIO_ESTANDAR = 1800m;
        private const decimal PRECIO_PREMIUM = 2500m;

        private const decimal PRECIO_ENTRENADOR = 1000m;
        private const decimal PRECIO_CASILLERO = 300m;
        private const decimal PRECIO_SPINNING = 500m;

        private const decimal DESCUENTO_EFECTIVO = 0.05m;   // 5 %
        private const decimal RECARGO_TARJETA = 0.03m;      // 3 %

        private const int EDAD_INICIAL = 14;

        #endregion

        #region Constructor y carga

        public Form1()
        {
            InitializeComponent();
            RestablecerFormulario();
        }

        #endregion

        #region Eventos

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            // Los servicios se habilitan solo cuando hay un plan elegido
            grpServicios.Enabled = HayPlanSeleccionado();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            decimal subtotal = CalcularSubtotal();
            decimal descuento = CalcularDescuento(subtotal);
            decimal recargo = CalcularRecargo(subtotal);
            decimal total = subtotal - descuento + recargo;

            MostrarResumen(subtotal, descuento, recargo, total);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RestablecerFormulario();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        #endregion

        #region Validación

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarAdvertencia("Debe escribir el nombre completo del cliente.", txtNombre);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MostrarAdvertencia("Debe escribir el teléfono del cliente.", txtTelefono);
                return false;
            }

            if (!HayPlanSeleccionado())
            {
                MostrarAdvertencia("Debe seleccionar un plan.", null);
                return false;
            }

            if (!HayFormaPagoSeleccionada())
            {
                MostrarAdvertencia("Debe seleccionar una forma de pago.", null);
                return false;
            }

            return true;
        }

        private bool HayPlanSeleccionado()
        {
            return rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        private bool HayFormaPagoSeleccionada()
        {
            return rbEfectivo.Checked || rbTarjeta.Checked || rbTransferencia.Checked;
        }

        private void MostrarAdvertencia(string mensaje, Control controlAEnfocar)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            if (controlAEnfocar != null)
                controlAEnfocar.Focus();
        }

        #endregion

        #region Cálculos

        private decimal ObtenerPrecioPlan()
        {
            if (rbBasico.Checked) return PRECIO_BASICO;
            if (rbEstandar.Checked) return PRECIO_ESTANDAR;
            if (rbPremium.Checked) return PRECIO_PREMIUM;
            return 0m;
        }

        private decimal ObtenerPrecioServicios()
        {
            decimal suma = 0m;

            if (chkEntrenador.Checked) suma += PRECIO_ENTRENADOR;
            if (chkCasillero.Checked) suma += PRECIO_CASILLERO;
            if (chkSpinning.Checked) suma += PRECIO_SPINNING;

            return suma;
        }

        private decimal CalcularSubtotal()
        {
            return ObtenerPrecioPlan() + ObtenerPrecioServicios();
        }

        private decimal CalcularDescuento(decimal subtotal)
        {
            return rbEfectivo.Checked ? subtotal * DESCUENTO_EFECTIVO : 0m;
        }

        private decimal CalcularRecargo(decimal subtotal)
        {
            return rbTarjeta.Checked ? subtotal * RECARGO_TARJETA : 0m;
        }

        #endregion

        #region Salida y estado del formulario

        private void MostrarResumen(decimal subtotal, decimal descuento, decimal recargo, decimal total)
        {
            lblSubtotal.Text = FormatearMoneda(subtotal);
            lblDescuento.Text = FormatearMoneda(descuento);
            lblRecargo.Text = FormatearMoneda(recargo);
            lblTotal.Text = "TOTAL A PAGAR: " + FormatearMoneda(total);

            pnlResumen.Visible = true;
        }

        private void RestablecerFormulario()
        {
            // Datos del cliente
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = EDAD_INICIAL;

            // Plan
            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            // Servicios
            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            // Forma de pago
            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            // Resumen
            lblSubtotal.Text = FormatearMoneda(0m);
            lblDescuento.Text = FormatearMoneda(0m);
            lblRecargo.Text = FormatearMoneda(0m);
            lblTotal.Text = "TOTAL A PAGAR: " + FormatearMoneda(0m);

            // Estado inicial de los contenedores
            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private static string FormatearMoneda(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        #endregion

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblTextoDescuento_Click(object sender, EventArgs e)
        {

        }
    }
}