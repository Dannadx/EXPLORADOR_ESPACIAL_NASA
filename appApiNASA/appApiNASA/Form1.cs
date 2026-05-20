using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;//librería para realizar solicitudes HTTP
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;//Librería para deserializar JSON

namespace appApiNASA
{
    public partial class Form1 : Form
        
    {
        //variable que allmacena mi api de la NASA
        string miAPI = "cxFXBFQQlaQHadvKpozggNUOeoC21mFvTrFO8oW1";
        string descripcionOriginal = "";//variable para guardar la descripción originar
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        //evento clic del botón consultar
        private async void button1_Click(object sender, EventArgs e)
        {
            //llamada al método asíncrono
            await ConsultarNasa();
        }

        //método para consultar API
        private async Task ConsultarNasa()
        {
            //obtener la fecha seleccionada
            string fecha =
            dtFecha.Value.ToString("yyyy-MM-dd");
            //crear la URL de consulta
            string url =
        "https://api.nasa.gov/planetary/apod?api_key="
        + miAPI +
        "&date=" + fecha;
            //using para liberar recursos automáticamente
            using (HttpClient cliente = new HttpClient())
            {
                try
                {
                    //realizar petición get a la API
                    HttpResponseMessage respuesta =
                        await cliente.GetAsync(url);
                    //obtener respuesta json
                    string json =
                        await respuesta.Content.ReadAsStringAsync();
                    
                    //validación de la respuesta para saber si fue exitosa o no
                    if (respuesta.IsSuccessStatusCode)
                    {
                        //deserializar json a objeto NASA
                        Nasa datos =
                            JsonConvert.DeserializeObject<Nasa>(json);

                        //mostrar los datos 
                        lblTitulo.Text = datos.title;
                        lblFecha.Text = "Fecha: " + datos.date;

                        txtDescripcion.Text = datos.explanation;
                        //guardar la descripción originarl
                        descripcionOriginal = datos.explanation;
                        //cargar imagen en el picturebox
                        picNasa.LoadAsync(datos.url);

                    }
                    else
                    {
                        //mensaje si la API falla
                        MessageBox.Show("No se pudo obtener información");
                    }
                }
                catch (Exception ex )
                {
                    //Capturar errores
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        //método para traducir texto
        private async Task TraducirTexto()
        {
            //obtener el texto
            string texto =
                txtDescripcion.Text;

            //LIMITAR TEXTO
            if (texto.Length > 400)
            {
                texto = texto.Substring(0, 400);
            }

           

            if (string.IsNullOrEmpty(texto))
            {
                MessageBox.Show(
                    "No hay texto para traducir");
                return;
            }
            //URL de la API de traducción
            string url =
                "https://api.mymemory.translated.net/get?q="
                + Uri.EscapeDataString(texto)
                + "&langpair=en|es";
      
            using (HttpClient cliente = new HttpClient())
            {
                try

                {
                    //realizar petición HTTP
                    HttpResponseMessage respuesta =
                        await cliente.GetAsync(url);
                    //Obtener respuesta json
                    string json =
                        await respuesta.Content.ReadAsStringAsync();
                    //validar respueseta exitosa
                    if (respuesta.IsSuccessStatusCode)
                    {
                        Traduccion datos =
                            JsonConvert.DeserializeObject<Traduccion>(json);
                        //Mostrar texto traducido
                        txtDescripcion.Text =
                            datos.responseData.translatedText;
                    }
                    else
                    {
                        MessageBox.Show(
                            "No se pudo traducir");
                    }
                }
                catch (Exception ex)
                {//capturar errores
                    MessageBox.Show(
                        "Error: " + ex.Message);
                }
            }
        }

        //botón traducir
        private async  void btnTraducir_Click(object sender, EventArgs e)
        {
            //llamada método de traducción
            await TraducirTexto();
        }

        //Botón para ver descripción original
        private void btnOriginal_Click(object sender, EventArgs e)
        {
            //mostrar texto original
            txtDescripcion.Text = descripcionOriginal;
        }
    }
}
