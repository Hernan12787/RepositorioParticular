using RegistroMascotas;
using System;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private readonly GestorMascotas _gestor = new GestorMascotas();


    public Form1()
    {
        InitializeComponent();
        listBox1.DataSource = _gestor.Lista;
    }

    private Mascota LeerFormulario() => new Mascota
    {
        Id = int.TryParse(txtId.Text, out var id) ? id : 0,
        Nombre = txtNombre.Text.Trim(),
        Edad = int.TryParse(txtEdad.Text, out var e) ? e : 0,
        Tipo = txtTipo.Text.Trim(),
        Dueno = txtDueno.Text.Trim(),
        Raza = txtRaza.Text.Trim()
    };

    private void btnAlta_Click(object sender, EventArgs e)
    {
        _gestor.Agregar(LeerFormulario());
        LimpiarCampos();
    }

    private void btnBaja_Click(object sender, EventArgs e)
    {
        if (listBox1.SelectedItem is Mascota seleccionada)
        {
            _gestor.Eliminar(seleccionada);
            LimpiarCampos();
        }
    }

    private void btnModificacion_Click(object sender, EventArgs e)
    {
        if (listBox1.SelectedItem is Mascota seleccionada)
        {
            var datosEditados = LeerFormulario();
            datosEditados.Id = seleccionada.Id; // Preserva el ID de la mascota a modificar
            _gestor.Modificar(datosEditados);
            LimpiarCampos();
        }
    }

    private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (listBox1.SelectedItem is Mascota m)
        {
            txtId.Text = m.Id.ToString();
            txtNombre.Text = m.Nombre;
            txtEdad.Text = m.Edad.ToString();
            txtTipo.Text = m.Tipo;
            txtDueno.Text = m.Dueno;
            txtRaza.Text = m.Raza;
        }
    }

    private void LimpiarCampos()
    {
        txtId.Clear();
        txtNombre.Clear();
        txtEdad.Clear();
        txtTipo.Clear();
        txtDueno.Clear();
        txtRaza.Clear();
        listBox1.ClearSelected();
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }
}