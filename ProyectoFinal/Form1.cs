using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace ProyectoFinal
{
    public partial class Form1 : Form
    {
        double litrosObjetivo = 0;
        Servicio gasolinera;
        string tipo1 = "";
        string tipo2 = "";
        List<Class1> personas = new List<Class1>();
        double gastado1 = 0;
        double gastado2 = 0;
        double litros1 = 0;
        double litros2 = 0;
        Class1 persona;
        Class1 persona2;
        SerialPort puerto = new SerialPort();
        bool activador = true;
        double precioporlitro = 10;
        double litros = 10;
        bool activador2 = true;
        Bomba b1;
        Bomba b2;
        public Form1()
        {
            puerto.PortName = "COM3"; // CAMBIAR
            puerto.BaudRate = 9600;
            puerto.DataReceived += Puerto_DataReceived;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {//b1
            if (activador)//ver si la bomba esta activa o apagada
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    //prepagolimitado
                    activador = false;
                    prepagolimitado(textBox1, label2, progressBar1, 1);
                    tipo1 = "1";

                }
                else
                {
                    //llenar tanque lleno
                    tipo1 = "2";
                }
            } else
            {
                MessageBox.Show("LA BOMBA ESTA EN USO NO PUEDE USARSE");
            }

        }

        private void GuardarAbastecimientos()
        {
            //guardar abastecimientos en el Json
            string json =
                JsonSerializer.Serialize(
                    gasolinera.Abastecimientos,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

            File.WriteAllText(
                "abastecimientos.json",
                json);
        }
        private void CargarAbastecimientos()
        {
            //cargar los abastecimientos del json a la lista de la gasolinera
            if (File.Exists("abastecimientos.json"))
            {
                string json = File.ReadAllText("abastecimientos.json");

                gasolinera.Abastecimientos =
                    JsonSerializer.Deserialize<List<Abastecimiento>>(json);

                if (gasolinera.Abastecimientos == null)
                {
                    gasolinera.Abastecimientos = new List<Abastecimiento>();
                }
            }
            else
            {
                gasolinera.Abastecimientos = new List<Abastecimiento>();
            }

        }




        private void prepagolimitado(TextBox txt, Label labelEstado, ProgressBar barra, int n)
        {
            //metodo para el prepago limitado , calcular cantidad de litros
            //y mandar el dato al puerto 
            try
            {
                if (puerto.IsOpen)
                {
                    double monto = Convert.ToDouble(txt.Text);
                    double litrosObjetivo = monto / precioporlitro;

                    barra.Minimum = 0;
                    barra.Maximum = (int)(litrosObjetivo * 1000);
                    barra.Value = 0;
                    if (n == 1)
                    {
                        puerto.WriteLine(litrosObjetivo.ToString());

                    }
                    else
                    {
                        puerto.WriteLine("B2:" + litrosObjetivo);

                    }

                    labelEstado.Text = "Dispensando...";

                }
                else
                {
                    MessageBox.Show("Puerto cerrado");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void button2_Click(object sender, EventArgs e)
        {
            //activar o descartivar los controles , ya sea prepago limitado
            //o tanque lleno
            if (comboBox1.SelectedIndex == 0)
            {
                label1.Visible = true;
                label3.Visible = true;
                textBox1.Visible = true;
                comboBox4.Visible = true;
                button1.Visible = true;
                button6.Visible = false;
                button7.Visible = false;

            } else
            {
                label3.Visible = true;
                comboBox4.Visible = true;
                button1.Visible = true;
                button6.Visible = true;
                button7.Visible = true;
                label1.Visible = false;
                textBox1.Visible = false;
            }

        }
        private void button5_Click(object sender, EventArgs e)
        {
            //Informes
            label22.Visible = false;
            dateTimePicker1.Visible = false;
            switch (comboBox3.SelectedIndex)
            {
                case 0://Abastecimiento pordia

                    dateTimePicker1.Visible = true;
                    DateTime fechaBuscar = dateTimePicker1.Value.Date;

                    List<Abastecimiento> resultado =
                        gasolinera.Abastecimientos
                        .Where(a => a.Fecha.Date == fechaBuscar)
                        .ToList();

                    MostrarAbastecimientos(resultado);




                    break;

                case 1://prepagos
                    List<Abastecimiento> resultado2 =
                    gasolinera.Abastecimientos
                        .Where(a => a.Tipo == "1")
                        .ToList();

                    MostrarAbastecimientos(resultado2);
                    break;

                case 2://tanque lleno

                    List<Abastecimiento> resultado3 =
                    gasolinera.Abastecimientos
                    .Where(a => a.Tipo == "2")
                    .ToList();

                    MostrarAbastecimientos(resultado3);
                    break;
                case 3://bomba mas usada
                    label22.Visible = true;
                    int b1 = 0;
                    int b2 = 0;

                    foreach (Abastecimiento a in gasolinera.Abastecimientos)
                    {
                        if (a.Bomba == 1)
                            b1++;
                        else if (a.Bomba == 2)
                            b2++;
                    }

                    if (b1 > b2)
                    {
                        label22.Text = "Bomba más usada: Bomba 1";

                        MostrarAbastecimientos(
                            gasolinera.Abastecimientos
                            .Where(x => x.Bomba == 1)
                            .ToList());
                    }
                    else if (b2 > b1)
                    {
                        label22.Text = "Bomba más usada: Bomba 2";

                        MostrarAbastecimientos(
                            gasolinera.Abastecimientos
                            .Where(x => x.Bomba == 2)
                            .ToList());
                    }
                    else
                    {
                        label22.Text = "Ambas bombas tienen el mismo uso";
                    }

                    break;
                case 4://bomba menos usada

                    int b11 = 0;
                    int b22 = 0;
                    label22.Visible = true;
                    foreach (Abastecimiento a in gasolinera.Abastecimientos)
                    {
                        if (a.Bomba == 1)
                            b11++;
                        else if (a.Bomba == 2)
                            b22++;
                    }

                    if (b11 < b22)
                    {
                        label22.Text = "Bomba menos usada: Bomba 1";

                        MostrarAbastecimientos(
                            gasolinera.Abastecimientos
                            .Where(x => x.Bomba == 1)
                            .ToList());
                    }
                    else if (b22 < b11)
                    {
                        label22.Text = "Bomba menos usada: Bomba 2";

                        MostrarAbastecimientos(
                            gasolinera.Abastecimientos
                            .Where(x => x.Bomba == 2)
                            .ToList());
                    }
                    else
                    {
                        label22.Text = "Ambas bombas tienen el mismo uso";
                    }
                    break;
            }
        }

        private void MostrarAbastecimientos(List<Abastecimiento> lista)
        {
            //metodo para mostrar los abastecimientos en base a la lista recibida
            dataGridView1.DataSource = null;
            dataGridView1.DataSource =
                lista.Select(a => new
                {
                    Cliente = a.Persona != null //si cliente es null
                        ? a.Persona.Nombre
                        : "Sin cliente",

                    a.Fecha,
                    a.Gastado,
                    a.Litros,
                    a.Preciolitro,
                    a.Tipo,
                    a.Bomba
                }).ToList();
        }


        private void button4_Click(object sender, EventArgs e)
        {

            if (activador2)
            {
                if (comboBox2.SelectedIndex == 0)
                {
                    activador2 = false;
                    prepagolimitado(textBox4, label7, progressBar2, 2);
                    tipo2 = "1";
                }
                else
                {
                    //llenar tanque lleno
                    tipo2 = "2";
                }

            }
            else
            {
                MessageBox.Show("LA BOMBA ESTA EN USO NO PUEDE USARSE");
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                label6.Visible = true;
                label8.Visible = true;
                comboBox5.Visible = true;
                textBox4.Visible = true;
                button4.Visible = true;
                button9.Visible = false;
                button8.Visible = false;

            }
            else
            {
                label6.Visible = true;
                comboBox5.Visible = true;
                button4.Visible = true;
                button9.Visible = true;
                button8.Visible = true;
                label8.Visible = false;
                textBox4.Visible = false;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            /*try

            {
                if (!puerto.IsOpen)
                {
                    puerto.Open();

                    label21.Text = "Conectado";

                    MessageBox.Show("Conexion correcta");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }*/





            label5.Text = "0";
            label4.Text = "0";
            gasolinera = new Servicio("Gasolinera", 10);

            CargarConfiguracion();
            textBox5.Text = gasolinera.Nombregasolinera;
            textBox6.Text = gasolinera.Preciolitro.ToString();
            //cargardatogasolinera
            //por defecto

            b1 = new Bomba(1, "b1");
            b2 = new Bomba(2, "b2");

            gasolinera.agregarboma(b1);
            gasolinera.agregarboma(b2);
            CargarAbastecimientos();
            //cargarabastecimientos



            //cargarclientes
            CargarPersonas();
            LlenarComboPersonas();
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void tabPage4_Click(object sender, EventArgs e)
        {

        }
        private void button13_Click(object sender, EventArgs e)
        {//conectarse al puerto 
            
        }
        private void Puerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            
            string dato = puerto.ReadLine();
            if(activador==false)
            {//si la bomba 1 esta activa
                litros1 = Convert.ToDouble(label4.Text);//convierte los litros
                gastado1 = litros1 * precioporlitro;//calcula cuanto se va gastando
                if (litros1 > b1.Porcentajedellenado)//si los litros son mayores a los que se tienen
                {
                    MessageBox.Show("No se pudo despachar por insuficiencia de litros");
                    return;

                }
            }
            if(activador2==false)
            {
                litros2 = Convert.ToDouble(label5.Text);
                gastado2 = litros2 * precioporlitro;
                if (litros2 > b2.Porcentajedellenado)
                {
                    MessageBox.Show("No se pudo despachar por insuficiencia de litros");
                    return;

                }
            }

            this.Invoke(new MethodInvoker(delegate
            {
                //Bomba 1

                if (dato.StartsWith("LITROS:"))
                {
                    string valor = dato.Replace("LITROS:", "").Trim();

                    double litrosActuales;

                    if (double.TryParse(valor, out litrosActuales))
                    {//actualizar valor de litros y progreso de la barra
                        label4.Text =
                            litrosActuales.ToString("0.000") ;
                      
                        int progreso = (int)(litrosActuales * 1000);

                        if (progreso >= progressBar1.Minimum &&
                            progreso <= progressBar1.Maximum)
                        {
                            progressBar1.Value = progreso;
                        }
                    }
                }

                if (dato.StartsWith("TOTAL:"))
                {//dar total
                    string valor =
                        dato.Replace("TOTAL:", "").Trim();

                    label4.Text = valor ;
                }

                if (dato.Contains("INICIANDO"))
                {//comando iniciar
                    label2.Text = "Dispensando";
                }

                if (dato.Contains("COMPLETADO"))
                {
                    //si se completo la orden
                    label2.Text = "Finalizado";

                    activador = true;

                    MessageBox.Show(
                        "Dispensado completado Bomba 1");
                    if(tipo1=="1")
                    {
                        Abastecimiento abastecimiento1 = new Abastecimiento(persona, gastado1, litros1, precioporlitro, tipo1, b1.Numero);
                        gasolinera.agregarabastecimiento(abastecimiento1);
                        b1.actualizarporcentajellenado(litros1);
                        GuardarAbastecimientos();
                        LimpiarTextBox(textBox1);
                    }

                    ReiniciarBomba1();//reiniciar valores al defecto

                }

                if (dato.Contains("DETENIDO"))
                {
                    //si se detiene
                    label2.Text = "Detenido";
                    activador = true;
                    MessageBox.Show("Dispensado detenido");
                    ReiniciarBomba1();
                }

                if (dato.Contains("TANQUE_LLENO"))
                {
                    //parar y guardar con lo que se tiene
                    label2.Text = "Tanque lleno";
                    activador = true;
                    MessageBox.Show("Tanque lleno");
                                        
                        Abastecimiento abastecimiento1 = new Abastecimiento(persona, gastado1, litros1, precioporlitro, tipo1, b1.Numero);
                        gasolinera.agregarabastecimiento(abastecimiento1);
                        b1.actualizarporcentajellenado (litros1);
                        GuardarAbastecimientos();
                        LimpiarTextBox(textBox1);
                        MessageBox.Show("gUARDAR");
                    ReiniciarBomba1();

                }

                //Bomba 2

                if (dato.StartsWith("LITROS2:"))
                {
                    string valor = dato.Replace("LITROS2:", "").Trim();

                    double litrosActuales;

                    if (double.TryParse(valor, out litrosActuales))
                    {
                        label5.Text =
                            litrosActuales.ToString("0.000");
                        
                        int progreso = (int)(litrosActuales * 1000);

                        if (progreso >= progressBar2.Minimum &&
                            progreso <= progressBar2.Maximum)
                        {
                            progressBar2.Value = progreso;
                        }
                    }
                }

                if (dato.StartsWith("TOTAL2:"))
                {
                    string valor =
                        dato.Replace("TOTAL2:", "").Trim();
                    label5.Text = valor ;
                }

                if (dato.Contains("INICIANDO2"))
                {
                    label7.Text = "Dispensando";
                }

                if (dato.Contains("COMPLETADO2"))
                {
                    label7.Text = "Finalizado";

                    activador2 = true;

                    MessageBox.Show(
                        "Dispensado completado Bomba 2");
                    if(tipo2=="1")
                    {

                        Abastecimiento nuevo = new Abastecimiento(persona2, gastado2, litros2, precioporlitro, tipo2, b2.Numero);
                        gasolinera.agregarabastecimiento(nuevo);
                        b2.actualizarporcentajellenado(litros2);
                        GuardarAbastecimientos();
                        LimpiarTextBox(textBox4);
                    }

                    ReiniciarBomba2();
                }

                if (dato.Contains("DETENIDO2"))
                {
                    label7.Text = "Detenido";
                    activador2 = true;
                    MessageBox.Show("Dispensado detenido");
                    ReiniciarBomba2();
                }

                if (dato.Contains("TANQUE_LLENO2"))
                {
                    label7.Text = "Tanque lleno";
                    activador2 = true;
                    MessageBox.Show("Tanque lleno");
                    Abastecimiento abastecimiento1 = new Abastecimiento(persona2, gastado2, litros2, precioporlitro, tipo2, b2.Numero);

                    gasolinera.agregarabastecimiento(abastecimiento1);

                    b2.actualizarporcentajellenado(litros2);

                    GuardarAbastecimientos();

                    LimpiarTextBox(textBox4);

                    MessageBox.Show("gUARDAR");

                    ReiniciarBomba2();
                }
            }));
        }

        private void ReiniciarBomba1()
        {
            //reiniciar valores bomba1
            activador = true;

            litros1 = 0;
            gastado1 = 0;

            label2.Text = "";
            label4.Text = "0.000";

            progressBar1.Value = 0;

            textBox1.Clear();

            comboBox4.SelectedIndex = -1;

            persona = null;
        }


        private void ReiniciarBomba2()
        {
            activador2 = true;

            litros2 = 0;
            gastado2 = 0;

            label7.Text = "";
            label5.Text = "0.000";

            progressBar2.Value = 0;

            textBox4.Clear();

            comboBox5.SelectedIndex = -1;

            persona2 = null;
        }
        private void button6_Click(object sender, EventArgs e)
        {

            if(activador)
            {
                try
                {
                    if (puerto.IsOpen)
                    {
                        progressBar1.Minimum = 0;
                        progressBar1.Maximum = 1000000;
                        progressBar1.Value = 0;

                        puerto.WriteLine("START");
                        label2.Text = "Modo Manual";
                        tipo1 = "2";
                        activador = false;
                    }
                    else
                    {
                        MessageBox.Show("Puerto cerrado");
                    }
                }
                catch (Exception ex)

                {
                    MessageBox.Show(ex.Message);
                }
            }else
            {
                MessageBox.Show("La bomba esta en uso no puede usarse");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (puerto.IsOpen)
                {
                    puerto.WriteLine("STOP");

                    label2.Text = "Deteniendo...";
                    tipo1 = "2";
                    activador = true;   
                    Abastecimiento abastecimiento1 = new Abastecimiento(persona, gastado1, litros1, precioporlitro, tipo1, b1.Numero);
                    gasolinera.agregarabastecimiento(abastecimiento1);
                    GuardarAbastecimientos();
                    LimpiarTextBox(textBox1);
                    b1.actualizarporcentajellenado(litros1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if(activador2)
            {
                try
                {
                    if (puerto.IsOpen)
                    {
                        progressBar2.Minimum = 0;
                        progressBar2.Maximum = 1000000;
                        progressBar2.Value = 0;

                        puerto.WriteLine("START2");
                        label7.Text = "Modo Manual";
                        tipo2 = "2";
                        activador2 = false;
                    }
                    else
                    {
                        MessageBox.Show("Puerto cerrado");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }else
            {
                MessageBox.Show("La bomba esta en uso ");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                if (puerto.IsOpen)
                {
                    puerto.WriteLine("STOP2");

                    label7.Text = "Deteniendo...";
                    tipo2 = "2";
                    Abastecimiento abastecimiento1 = new Abastecimiento(persona2, gastado2, litros2, precioporlitro, tipo2, b2.Numero);

                    gasolinera.agregarabastecimiento(abastecimiento1);

                    GuardarAbastecimientos();

                    LimpiarTextBox(textBox4);

                    b2.actualizarporcentajellenado(litros2);
                    activador2=true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //actualizar datos de la gasolinera nombre o el precio del litro
            gasolinera.Nombregasolinera= textBox5.Text;
            gasolinera.Preciolitro = Convert.ToDouble(textBox6.Text);
            MessageBox.Show("Actualizado correctamente");
            GuardarConfiguracion();
            precioporlitro = gasolinera.Preciolitro;//actualizar preciolitro
        }

        private void GuardarConfiguracion()
        {
            //guardar nombre y precio de litro
            Servicio config = new Servicio();

            config.Nombregasolinera= gasolinera.Nombregasolinera;
            config.Preciolitro = gasolinera.Preciolitro;

            string json = JsonSerializer.Serialize(
                config,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText("configuracion.json", json);
        }
        private void CargarConfiguracion()
        {
            //cargar a la gasolinera datos del nombre y precio del litro
            if (File.Exists("configuracion.json"))
            {
                string json =
                    File.ReadAllText("configuracion.json");

                Servicio config =
                    JsonSerializer.Deserialize<Servicio>(json);

                if (config != null)
                {
                    gasolinera.Nombregasolinera =
                        config.Nombregasolinera;

                    gasolinera.Preciolitro =
                        config.Preciolitro;

                    precioporlitro =
                        gasolinera.Preciolitro;
                }
            }
        }
        private void button11_Click(object sender, EventArgs e)
        {//agregar cliente
            Class1 nueva = new Class1(
                Convert.ToInt32(textBox9.Text),
                 textBox8.Text,
                 textBox7.Text);

            personas.Add(nueva);
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = persona;
            dataGridView2.Refresh();
            GuardarPersonas();

            LlenarComboPersonas();
        }
        private void GuardarPersonas()
        {
            //guardar al cliente en el json
            string json = JsonSerializer.Serialize(
                personas,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText("personas.json", json);
        }
        private void CargarPersonas()
        {
            //cargar cliente al json
            if (File.Exists("personas.json"))
            {
                string json =
                    File.ReadAllText("personas.json");

                personas =
                    JsonSerializer.Deserialize<List<Class1>>(json);

                if (personas == null)
                {
                    personas = new List<Class1>();
                }
            }
            dataGridView2.DataSource=null;
            dataGridView2.DataSource = personas;
            dataGridView2.Refresh();
            }

        private void LlenarComboPersonas()
        {
            //llenar combobox de personas por si se agrega una nueva
            comboBox4.Items.Clear();
            comboBox5.Items.Clear();

            foreach (Class1 p in personas)
            {
                comboBox4.Items.Add(
                    p.Id + " - " +
                    p.Nombre + " " +
                    p.Apellido);
            }
          

            foreach (Class1 p in personas)
            {
                comboBox5.Items.Add(
                    p.Id + " - " +
                    p.Nombre + " " +
                    p.Apellido);
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            persona = personas[comboBox4.SelectedIndex];
    }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            persona2 = personas[comboBox5.SelectedIndex];
            //conseguir los valores de la persona que se selecciono en el combobox
        }
        private void LimpiarTextBox(TextBox txt)
        {
            txt.Clear();
            //funcion para limpiar textbox
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void Form1_FormClosing(
           object sender,
           FormClosingEventArgs e)
        {
            //cerrar puerto
            try
            {
                if (puerto.IsOpen)
                {
                    puerto.Close();
                }
            }
            catch
            {

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
