using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appApiNASA
{
    //clase para deserializar la respuesta dela API de traducción
    public class Traduccion
    {
        //objeto para el texto traducito
        public ResponseData responseData { get; set; }
    }

    //clase que almacena el texto traducido
    public class ResponseData
    {
        //propiedad que guarda la traducción
        public string translatedText { get; set; }
    }
}
