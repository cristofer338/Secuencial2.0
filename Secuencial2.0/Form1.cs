using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Secuencial2._0
{
    public partial class Form1 : Form
    {
        private string filePath;

        public Form1()
        {
            InitializeComponent();
            filePath = Path.Combine(Application.StartupPath, "datos.txt");

            // Registrar manejadores de eventos
            btnGuardar.Click += BtnGuardar_Click;
            btnCargar.Click += BtnCargar_Click;
            btnBuscar.Click += BtnBuscar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnGuardarArchivo.Click += BtnGuardarArchivo_Click;
            btnEliminar.Click += BtnEliminar_Click;

            // Cargar datos al iniciar
            LoadDataToGrid();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Ingrese el Id del registro a eliminar.");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("El campo Id debe ser numérico.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No existe el archivo de datos.");
                return;
            }

            var lines = File.ReadAllLines(filePath).ToList();
            int removedCount = lines.RemoveAll(l =>
            {
                var p = l.Split('|');
                return p.Length >= 1 && p[0] == id.ToString();
            });

            if (removedCount == 0)
            {
                MessageBox.Show("Id no encontrado. No se eliminó ningún registro.");
                return;
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
            MessageBox.Show($"Registro(s) eliminado(s): {removedCount}");
            LoadDataToGrid();
            ClearInputs();
        }

        private void BtnGuardarArchivo_Click(object sender, EventArgs e)
        {
            // Abrir un SaveFileDialog para que el usuario elija dónde guardar el archivo exportado
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                sfd.FileName = "datos_exportados.txt";
                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Crear el archivo con el contenido actual (si existe el archivo original, copiar su contenido)
                    if (File.Exists(filePath))
                    {
                        File.Copy(filePath, sfd.FileName, true);
                    }
                    else
                    {
                        // Si no existe el archivo original, crear uno nuevo vacío
                        File.WriteAllText(sfd.FileName, string.Empty, Encoding.UTF8);
                    }

                    MessageBox.Show("Archivo guardado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo: " + ex.Message);
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("El campo Id debe ser numérico.");
                return;
            }

            var lines = File.Exists(filePath) ? File.ReadAllLines(filePath).ToList() : new List<string>();
            if (lines.Any(l => l.Split('|')[0] == id.ToString()))
            {
                MessageBox.Show("Ya existe un registro con ese Id. Use Modificar para cambiarlo.");
                return;
            }

            string record = $"{id}|{txtNombre.Text}|{txtEdad.Text}";
            lines.Add(record);
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
            MessageBox.Show("Registro guardado.");
            LoadDataToGrid();
            ClearInputs();
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                // Permitir al usuario elegir un archivo para cargar y mostrar
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Archivo de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                    ofd.Title = "Abrir archivo de datos";
                    if (File.Exists(filePath))
                    {
                        ofd.InitialDirectory = Path.GetDirectoryName(filePath);
                        ofd.FileName = Path.GetFileName(filePath);
                    }
                    else
                    {
                        ofd.InitialDirectory = Application.StartupPath;
                    }

                    var result = ofd.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        // Usar el archivo seleccionado como archivo actual y mostrar su contenido
                        filePath = ofd.FileName;
                        LoadDataToGrid(filePath);
                    }
                    else if (File.Exists(filePath))
                    {
                        // Si el usuario cancela pero existe el archivo por defecto, cargarlo
                        LoadDataToGrid(filePath);
                    }
                    else
                    {
                        MessageBox.Show("Operación cancelada. No hay archivo por defecto para cargar.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el diálogo: " + ex.Message);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese el Id a buscar en el campo Buscar.");
                return;
            }

            if (!int.TryParse(txtBuscar.Text, out int id))
            {
                MessageBox.Show("El Id de búsqueda debe ser numérico.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No existe el archivo de datos.");
                return;
            }

            var found = File.ReadLines(filePath)
                .Select(l => l.Split('|'))
                .FirstOrDefault(p => p.Length >= 1 && p[0] == id.ToString());

            if (found != null && found.Length >= 3)
            {
                txtId.Text = found[0];
                txtNombre.Text = found[1];
                txtEdad.Text = found[2];
                MessageBox.Show("Registro encontrado.");
            }
            else
            {
                MessageBox.Show("Registro no encontrado.");
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Ingrese el Id del registro a modificar.");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("El campo Id debe ser numérico.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No existe el archivo de datos.");
                return;
            }

            var lines = File.ReadAllLines(filePath).ToList();
            bool modified = false;
            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 1 && parts[0] == id.ToString())
                {
                    lines[i] = $"{id}|{txtNombre.Text}|{txtEdad.Text}";
                    modified = true;
                    break;
                }
            }

            if (!modified)
            {
                MessageBox.Show("Id no encontrado. No se realizó ninguna modificación.");
                return;
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
            MessageBox.Show("Registro modificado.");
            LoadDataToGrid();
            ClearInputs();
        }

        private void LoadDataToGrid()
        {
            LoadDataToGrid(filePath);
        }

        private void LoadDataToGrid(string path)
        {
            var table = new DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Nombre");
            table.Columns.Add("Edad");
            try
            {
                if (File.Exists(path))
                {
                    foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var parts = line.Split('|');
                        if (parts.Length >= 3)
                            table.Rows.Add(parts[0].Trim(), parts[1].Trim(), parts[2].Trim());
                    }
                }

                // Asegurar regeneración de columnas y refresco
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = table;
                dataGridView1.Refresh();

                // Diagnóstico: si no se cargaron filas, mostrar información útil
                if (table.Rows.Count == 0)
                {
                    if (!File.Exists(path))
                    {
                        MessageBox.Show("Archivo no encontrado: " + path);
                    }
                    else
                    {
                        var raw = File.ReadAllLines(path, Encoding.UTF8);
                        string first = raw.Length > 0 ? raw[0] : "<vacío>";
                        MessageBox.Show($"Se leyeron {raw.Length} líneas del archivo. Primera línea:\n" + first);
                    }
                }
                dataGridView1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer el archivo: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtEdad.Clear();
            txtBuscar.Clear();
        }
    }
}
