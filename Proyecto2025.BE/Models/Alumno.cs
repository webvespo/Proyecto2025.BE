using System;

namespace Proyecto2025.BE.Models
{
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido {  get; set; }
        public string Legajo { get; set; }
        public DateTime FechaNacimiento { get; set; }
    }
}
