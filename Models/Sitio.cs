using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace PM2E1271014.Models
{
    public class Sitio
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string FotoBase64 { get; set; }
    }
}
