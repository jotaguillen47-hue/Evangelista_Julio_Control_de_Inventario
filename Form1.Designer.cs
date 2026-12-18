namespace Control_de_Inventario
{
    partial class frmInventario
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCodigo = new Label();
            lblCosto = new Label();
            label3 = new Label();
            lblValordelInventario = new Label();
            lblProducto = new Label();
            label6 = new Label();
            lblMinimo = new Label();
            txtCodigo = new TextBox();
            txtCosto = new TextBox();
            txtMovimiento = new TextBox();
            txtProducto = new TextBox();
            txtExistencia = new TextBox();
            txtMinimo = new TextBox();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevoProducto = new Button();
            btnSalir = new Button();
            rdbEntrada = new RadioButton();
            rdbSalida = new RadioButton();
            lblExistenciaActual = new Label();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.ForeColor = Color.White;
            lblCodigo.Location = new Point(41, 47);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(62, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCosto.ForeColor = Color.White;
            lblCosto.Location = new Point(41, 99);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(51, 20);
            lblCosto.TabIndex = 1;
            lblCosto.Text = "Costo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(41, 156);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 2;
            label3.Text = "Movimiento:";
            // 
            // lblValordelInventario
            // 
            lblValordelInventario.AutoSize = true;
            lblValordelInventario.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValordelInventario.ForeColor = Color.White;
            lblValordelInventario.Location = new Point(225, 226);
            lblValordelInventario.Name = "lblValordelInventario";
            lblValordelInventario.Size = new Size(150, 20);
            lblValordelInventario.TabIndex = 3;
            lblValordelInventario.Text = "Valor del Inventario:";
            lblValordelInventario.Click += lblValordelInventario_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.ForeColor = Color.White;
            lblProducto.Location = new Point(398, 47);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(76, 20);
            lblProducto.TabIndex = 4;
            lblProducto.Text = "Producto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(398, 99);
            label6.Name = "label6";
            label6.Size = new Size(80, 20);
            label6.TabIndex = 5;
            label6.Text = "Existencia:";
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMinimo.ForeColor = Color.White;
            lblMinimo.Location = new Point(631, 99);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(66, 20);
            lblMinimo.TabIndex = 6;
            lblMinimo.Text = "Minimo:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(131, 47);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(140, 27);
            txtCodigo.TabIndex = 7;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(131, 96);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(140, 27);
            txtCosto.TabIndex = 8;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(156, 153);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(93, 27);
            txtMovimiento.TabIndex = 9;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(476, 44);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(304, 27);
            txtProducto.TabIndex = 10;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(476, 99);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(104, 27);
            txtExistencia.TabIndex = 11;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(700, 96);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(80, 27);
            txtMinimo.TabIndex = 12;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(41, 297);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(165, 46);
            btnRegistrar.TabIndex = 13;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAplicar.Location = new Point(225, 297);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(165, 46);
            btnAplicar.TabIndex = 14;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevoProducto.Location = new Point(415, 297);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(165, 46);
            btnNuevoProducto.TabIndex = 15;
            btnNuevoProducto.Text = "Nuevo Producto";
            btnNuevoProducto.UseVisualStyleBackColor = true;
            btnNuevoProducto.Click += btnNuevoProducto_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(739, 297);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(165, 46);
            btnSalir.TabIndex = 16;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // rdbEntrada
            // 
            rdbEntrada.AutoSize = true;
            rdbEntrada.ForeColor = Color.White;
            rdbEntrada.Location = new Point(398, 154);
            rdbEntrada.Name = "rdbEntrada";
            rdbEntrada.Size = new Size(81, 24);
            rdbEntrada.TabIndex = 17;
            rdbEntrada.TabStop = true;
            rdbEntrada.Text = "Entrada";
            rdbEntrada.UseVisualStyleBackColor = true;
            // 
            // rdbSalida
            // 
            rdbSalida.AutoSize = true;
            rdbSalida.ForeColor = Color.White;
            rdbSalida.Location = new Point(521, 156);
            rdbSalida.Name = "rdbSalida";
            rdbSalida.Size = new Size(71, 24);
            rdbSalida.TabIndex = 18;
            rdbSalida.TabStop = true;
            rdbSalida.Text = "Salida";
            rdbSalida.UseVisualStyleBackColor = true;
            // 
            // lblExistenciaActual
            // 
            lblExistenciaActual.AutoSize = true;
            lblExistenciaActual.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExistenciaActual.ForeColor = Color.White;
            lblExistenciaActual.Location = new Point(41, 226);
            lblExistenciaActual.Name = "lblExistenciaActual";
            lblExistenciaActual.Size = new Size(128, 20);
            lblExistenciaActual.TabIndex = 19;
            lblExistenciaActual.Text = "Existencia actual:";
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(938, 461);
            Controls.Add(lblExistenciaActual);
            Controls.Add(rdbSalida);
            Controls.Add(rdbEntrada);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevoProducto);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtMinimo);
            Controls.Add(txtExistencia);
            Controls.Add(txtProducto);
            Controls.Add(txtMovimiento);
            Controls.Add(txtCosto);
            Controls.Add(txtCodigo);
            Controls.Add(lblMinimo);
            Controls.Add(label6);
            Controls.Add(lblProducto);
            Controls.Add(lblValordelInventario);
            Controls.Add(label3);
            Controls.Add(lblCosto);
            Controls.Add(lblCodigo);
            Name = "frmInventario";
            Text = "Almacen La Economia - Inventario";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblCosto;
        private Label label3;
        private Label lblValordelInventario;
        private Label lblProducto;
        private Label label6;
        private Label lblMinimo;
        private TextBox txtCodigo;
        private TextBox txtCosto;
        private TextBox txtMovimiento;
        private TextBox txtProducto;
        private TextBox txtExistencia;
        private TextBox txtMinimo;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevoProducto;
        private Button btnSalir;
        private RadioButton rdbEntrada;
        private RadioButton rdbSalida;
        private Label lblExistenciaActual;
    }
}
