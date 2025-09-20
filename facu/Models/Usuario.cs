using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace facu.Models
{
    public class Usuario
    {

        public int UsuarioId { get; set; }
        public string Nombre { get; set; }    // nuevo campo para el registro
        public string Correo { get; set; }
        public string Contrasena { get; set; }

        public string ConfirmarContrasena { get; set; }

    }
}