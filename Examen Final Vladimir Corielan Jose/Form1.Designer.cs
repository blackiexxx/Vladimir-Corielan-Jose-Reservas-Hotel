namespace Examen_Final_Vladimir_Corielan_Jose
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblHuesped = new System.Windows.Forms.Label();
            this.txtHuesped = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblHabitacion = new System.Windows.Forms.Label();
            this.txtHabitacion = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.lblNoches = new System.Windows.Forms.Label();
            this.txtNoches = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblAcumulado = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnNuevaReserva = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(43, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(226, 15);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Hotel Brisas del Este-Reservas (frmReservas)";
            //
            // lblHuesped
            //
            this.lblHuesped.AutoSize = true;
            this.lblHuesped.Location = new System.Drawing.Point(43, 58);
            this.lblHuesped.Name = "lblHuesped";
            this.lblHuesped.Size = new System.Drawing.Size(55, 15);
            this.lblHuesped.TabIndex = 1;
            this.lblHuesped.Text = "Huesped:";
            //
            // txtHuesped
            //
            this.txtHuesped.Location = new System.Drawing.Point(134, 50);
            this.txtHuesped.Name = "txtHuesped";
            this.txtHuesped.Size = new System.Drawing.Size(350, 23);
            this.txtHuesped.TabIndex = 0;
            //
            // lblTelefono
            //
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(569, 58);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(58, 15);
            this.lblTelefono.TabIndex = 3;
            this.lblTelefono.Text = "Telefono:";
            //
            // txtTelefono
            //
            this.txtTelefono.Location = new System.Drawing.Point(653, 50);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(203, 23);
            this.txtTelefono.TabIndex = 1;
            //
            // lblHabitacion
            //
            this.lblHabitacion.AutoSize = true;
            this.lblHabitacion.Location = new System.Drawing.Point(43, 109);
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Size = new System.Drawing.Size(66, 15);
            this.lblHabitacion.TabIndex = 5;
            this.lblHabitacion.Text = "Habitacion:";
            //
            // txtHabitacion
            //
            this.txtHabitacion.Location = new System.Drawing.Point(134, 104);
            this.txtHabitacion.Name = "txtHabitacion";
            this.txtHabitacion.Size = new System.Drawing.Size(107, 23);
            this.txtHabitacion.TabIndex = 2;
            //
            // lblTipo
            //
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(326, 109);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(32, 15);
            this.lblTipo.TabIndex = 7;
            this.lblTipo.Text = "Tipo:";
            //
            // cboTipo
            //
            this.cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipo.FormattingEnabled = true;
            this.cboTipo.Location = new System.Drawing.Point(379, 104);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(201, 23);
            this.cboTipo.TabIndex = 3;
            //
            // lblNoches
            //
            this.lblNoches.AutoSize = true;
            this.lblNoches.Location = new System.Drawing.Point(643, 117);
            this.lblNoches.Name = "lblNoches";
            this.lblNoches.Size = new System.Drawing.Size(47, 15);
            this.lblNoches.TabIndex = 9;
            this.lblNoches.Text = "Noches:";
            //
            // txtNoches
            //
            this.txtNoches.Location = new System.Drawing.Point(715, 109);
            this.txtNoches.Name = "txtNoches";
            this.txtNoches.Size = new System.Drawing.Size(80, 23);
            this.txtNoches.TabIndex = 4;
            //
            // lblResultado
            //
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(43, 178);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 15);
            this.lblResultado.TabIndex = 11;
            //
            // lblAcumulado
            //
            this.lblAcumulado.AutoSize = true;
            this.lblAcumulado.Location = new System.Drawing.Point(43, 237);
            this.lblAcumulado.Name = "lblAcumulado";
            this.lblAcumulado.Size = new System.Drawing.Size(158, 15);
            this.lblAcumulado.TabIndex = 12;
            this.lblAcumulado.Text = "Reservas: 0 ingresos: RD$0.00";
            //
            // btnRegistrar
            //
            this.btnRegistrar.Location = new System.Drawing.Point(40, 356);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(159, 26);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            //
            // btnNuevaReserva
            //
            this.btnNuevaReserva.Location = new System.Drawing.Point(241, 356);
            this.btnNuevaReserva.Name = "btnNuevaReserva";
            this.btnNuevaReserva.Size = new System.Drawing.Size(162, 26);
            this.btnNuevaReserva.TabIndex = 6;
            this.btnNuevaReserva.Text = "Nueva reserva";
            this.btnNuevaReserva.UseVisualStyleBackColor = true;
            this.btnNuevaReserva.Click += new System.EventHandler(this.btnNuevaReserva_Click);
            //
            // btnSalir
            //
            this.btnSalir.Location = new System.Drawing.Point(781, 356);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(139, 26);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            //
            // errorProvider1
            //
            this.errorProvider1.ContainerControl = this;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(957, 412);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnNuevaReserva);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.lblAcumulado);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.txtNoches);
            this.Controls.Add(this.lblNoches);
            this.Controls.Add(this.cboTipo);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.txtHabitacion);
            this.Controls.Add(this.lblHabitacion);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtHuesped);
            this.Controls.Add(this.lblHuesped);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Brisas del Este - Reservas";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblHuesped;
        private System.Windows.Forms.TextBox txtHuesped;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblHabitacion;
        private System.Windows.Forms.TextBox txtHabitacion;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblNoches;
        private System.Windows.Forms.TextBox txtNoches;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblAcumulado;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnNuevaReserva;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}