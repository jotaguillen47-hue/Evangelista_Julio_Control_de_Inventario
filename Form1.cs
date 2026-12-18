using Microsoft.VisualBasic;

namespace Control_de_Inventario
{
    public partial class frmInventario : Form
    {
        // Variables para guardar los datos del producto
        string codigo = "";
        string producto = "";
        double costo = 0;
        int existenciaActual = 0;
        int minimo = 0;

        public frmInventario()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void lblValordelInventario_Click(object sender, EventArgs e) { }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Registrar producto
            string errores = "";

            // Convertimos los textos a numero 
            double costoNum = 0;
            double existenciaNum = -1;
            double minimoNum = 0;

            if (Information.IsNumeric(txtCosto.Text)) { costoNum = Convert.ToDouble(txtCosto.Text); }
            if (Information.IsNumeric(txtExistencia.Text)) { existenciaNum = Convert.ToDouble(txtExistencia.Text); }
            if (Information.IsNumeric(txtMinimo.Text)) { minimoNum = Convert.ToDouble(txtMinimo.Text); }

            // Validar codigo
            if (txtCodigo.Text.Length == 3 && Information.IsNumeric(txtCodigo.Text))
            {
            }
            else
            { errores = errores + "- Codigo: debe tener exactamente 3 digitos\n"; }

            // Validar producto
            if (txtProducto.Text != "")
            {
            }
            else
            { errores = errores + "- Producto: no puede estar vacio\n"; }

            // Validar costo
            if (costoNum > 0)
            {
            }
            else
            { errores = errores + "- Costo: debe ser un decimal mayor que 0\n"; }

            // Validar existencia
            if (existenciaNum >= 0 && existenciaNum == Convert.ToInt32(existenciaNum))
            {
            }
            else
            { errores = errores + "- Existencia: debe ser un entero de 0 en adelante\n"; }

            // Validar minimo
            if (minimoNum > 0 && minimoNum == Convert.ToInt32(minimoNum))
            {
            }
            else
            { errores = errores + "- Minimo: debe ser un entero mayor que 0\n"; }

            // Si hay errores, los mostramos
            if (errores != "")
            {
                MessageBox.Show("Error: hay campos invalidos\n\n" + errores, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Guardar los datos
                codigo = txtCodigo.Text;
                producto = txtProducto.Text;
                costo = costoNum;
                existenciaActual = Convert.ToInt32(existenciaNum);
                minimo = Convert.ToInt32(minimoNum);

                // Mostrar existencia y valor del inventario
                lblExistenciaActual.Text = "Existencia actual: " + existenciaActual.ToString();
                lblValordelInventario.Text = "Valor del Inventario: RD$ " + (existenciaActual * costo).ToString();

                // Bloquear los campos
                txtCodigo.Enabled = false;
                txtProducto.Enabled = false;
                txtCosto.Enabled = false;
                txtExistencia.Enabled = false;
                txtMinimo.Enabled = false;
                btnRegistrar.Enabled = false;

                MessageBox.Show("Producto registrado correctamente", "Informacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Avisar si hay que reponer
                if (existenciaActual <= minimo)
                {
                    MessageBox.Show("El producto esta por reponer", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            // Aplicar movimiento

            // Convertimos el movimiento a numero 
            double movimientoNum = 0;
            if (Information.IsNumeric(txtMovimiento.Text)) { movimientoNum = Convert.ToDouble(txtMovimiento.Text); }

            // Si Registrar sigue activo, no hay producto registrado
            if (btnRegistrar.Enabled == true)
            {
                MessageBox.Show("Primero debes registrar un producto", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            // Validar movimiento
            else if (movimientoNum <= 0 || movimientoNum != Convert.ToInt32(movimientoNum))
            {
                MessageBox.Show("Error: hay campos invalidos\n\n- Movimiento: debe ser un entero mayor que 0",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Validar que marque Entrada o Salida
            else if (rdbEntrada.Checked == false && rdbSalida.Checked == false)
            {
                MessageBox.Show("Error: hay campos invalidos\n\n- Selecciona Entrada o Salida",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // La salida no puede superar la existencia
            else if (rdbSalida.Checked && movimientoNum > existenciaActual)
            {
                MessageBox.Show("Error: la salida supera la existencia (" + existenciaActual.ToString() + ")",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                int movimiento = Convert.ToInt32(movimientoNum);

                
                DialogResult respuesta = DialogResult.Yes;

                // Confirmar salida 
                if (rdbSalida.Checked && movimiento < existenciaActual)
                {
                    respuesta = MessageBox.Show("Seguro que quieres sacar " + movimiento.ToString()
                        + " unidades?\nQuedaran " + (existenciaActual - movimiento).ToString()
                        + " unidades en existencia.", "Confirmar salida",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                }
                else if (rdbSalida.Checked)
                {
                    respuesta = MessageBox.Show("Seguro que quieres sacar " + movimiento.ToString()
                        + " unidades?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                }

                if (respuesta == DialogResult.Yes)
                {
                    // Sumar si es entrada, restar si es salida
                    if (rdbEntrada.Checked) { existenciaActual = existenciaActual + movimiento; }
                    else { existenciaActual = existenciaActual - movimiento; }

                    // Actualizar existencia y valor del inventario
                    lblExistenciaActual.Text = "Existencia actual: " + existenciaActual.ToString();
                    lblValordelInventario.Text = "Valor del Inventario: RD$ " + (existenciaActual * costo).ToString();

                    MessageBox.Show("Movimiento aplicado correctamente", "Informacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Avisar si hay que reponer
                    if (existenciaActual <= minimo)
                    {
                        MessageBox.Show("El producto esta por reponer", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btnNuevoProducto_Click(object sender, EventArgs e)
        {
            // Limpiar campos
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rdbEntrada.Checked = false;
            rdbSalida.Checked = false;
            lblExistenciaActual.Text = "Existencia actual:";
            lblValordelInventario.Text = "Valor del Inventario:";

            // Desbloquear los campos
            txtCodigo.Enabled = true;
            txtProducto.Enabled = true;
            txtCosto.Enabled = true;
            txtExistencia.Enabled = true;
            txtMinimo.Enabled = true;
            btnRegistrar.Enabled = true;

            // Reiniciar las variables
            codigo = "";
            producto = "";
            costo = 0;
            existenciaActual = 0;
            minimo = 0;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Salir del programa
            DialogResult result = MessageBox.Show("Quieres salir del programa?", "Confirmar salida", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}