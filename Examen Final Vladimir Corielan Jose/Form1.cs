using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Examen_Final_Vladimir_Corielan_Jose
{
    public partial class Form1 : Form
    {
        // Tarifas por noche (RD$)
        private const decimal TARIFA_SENCILLA = 2000m;
        private const decimal TARIFA_DOBLE = 3200m;
        private const decimal TARIFA_SUITE = 5500m;

        // Reglas del negocio
        private const decimal DESCUENTO = 0.10m;   // 10% desde 5 noches
        private const decimal ITBIS = 0.18m;       // 18% del importe
        private const int NOCHES_DESCUENTO = 5;
        private const int NOCHES_GERENCIA = 15;

        // Contador y acumulador (no se borran con "Nueva reserva")
        private int contadorReservas = 0;
        private decimal acumuladoIngresos = 0m;

        // Para que los montos siempre salgan como 16,992.00
        private readonly CultureInfo cultura = CultureInfo.InvariantCulture;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            cboTipo.Items.Clear();
            cboTipo.Items.Add("Sencilla");
            cboTipo.Items.Add("Doble");
            cboTipo.Items.Add("Suite");

            lblResultado.Text = "";
            ActualizarAcumulados();
        }

        
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Validar todo; si algo falla, avisamos y nos vamos
            if (!ValidarCampos())
            {
                MessageBox.Show("Hay campos inválidos. Revise los íconos de error.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int habitacion = int.Parse(txtHabitacion.Text.Trim());
            int noches = int.Parse(txtNoches.Text.Trim());

            // 2. Estadía larga: pide confirmación de gerencia
            if (noches > NOCHES_GERENCIA)
            {
                DialogResult resp = MessageBox.Show(
                    "Estadía de más de 15 noches, requiere confirmación de gerencia.\n¿Gerencia la aprobó?",
                    "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resp == DialogResult.No)
                    return;
            }

            // 3. Cálculos
            decimal tarifa = ObtenerTarifa(cboTipo.SelectedItem.ToString());
            decimal importe = tarifa * noches;

            if (noches >= NOCHES_DESCUENTO)
                importe -= importe * DESCUENTO;   // 10% de descuento

            decimal itbis = importe * ITBIS;
            decimal total = importe + itbis;

            // 4. Mostrar resultado
            lblResultado.Text = "Importe :RD$" + importe.ToString("N2", cultura) +
                                " ITBIS:RD$ " + itbis.ToString("N2", cultura) +
                                " Total: RD$ " + total.ToString("N2", cultura);

            // 5. Contador y acumulador
            contadorReservas++;
            acumuladoIngresos += total;
            ActualizarAcumulados();

            // 6. Ya registrada, bloqueamos el botón hasta la próxima reserva
            btnRegistrar.Enabled = false;

            MessageBox.Show("Reserva registrada.\nHabitación: " + habitacion +
                            "\nTotal: RD$ " + total.ToString("N2", cultura),
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------------- NUEVA RESERVA ----------------
        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            // Limpiamos campos pero NO los acumulados
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            cboTipo.SelectedIndex = -1;
            lblResultado.Text = "";

            errorProvider1.Clear();
            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        // ---------------- SALIR ----------------
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("¿Desea confirmar y salir de la aplicación?",
                "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
                this.Close();
        }

        // ---------------- VALIDACIONES ----------------
        private bool ValidarCampos()
        {
            bool ok = true;
            errorProvider1.Clear();

            // Huésped: no vacío, solo letras y espacios
            string huesped = txtHuesped.Text.Trim();
            if (huesped == "" || !Regex.IsMatch(huesped, @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$"))
            {
                errorProvider1.SetError(txtHuesped, "Escriba el nombre sin números ni símbolos");
                ok = false;
            }

            // Teléfono: 10 dígitos (se permiten guiones)
            string tel = txtTelefono.Text.Trim().Replace("-", "");
            if (tel.Length != 10 || !Regex.IsMatch(tel, @"^\d+$"))
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos");
                ok = false;
            }

            // Habitación: entre 101 y 120
            int hab;
            if (!int.TryParse(txtHabitacion.Text.Trim(), out hab) || hab < 101 || hab > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120");
                ok = false;
            }

            // Tipo: debe haber algo seleccionado
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación");
                ok = false;
            }

            // Noches: entero entre 1 y 30
            int noches;
            if (!int.TryParse(txtNoches.Text.Trim(), out noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un entero entre 1 y 30");
                ok = false;
            }

            return ok;
        }

        // ---------------- AUXILIARES ----------------
        private decimal ObtenerTarifa(string tipo)
        {
            switch (tipo)
            {
                case "Sencilla": return TARIFA_SENCILLA;
                case "Doble": return TARIFA_DOBLE;
                default: return TARIFA_SUITE;   // Suite
            }
        }

        private void ActualizarAcumulados()
        {
            lblAcumulado.Text = "Reservas: " + contadorReservas +
                                " ingresos: RD$" + acumuladoIngresos.ToString("N2", cultura);
        }
    }
}