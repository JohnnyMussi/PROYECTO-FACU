using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

using facu.Models;

using System.Data.SqlClient;
using System.Data;

namespace facu.Controllers

 
{
    public class AccesoController : Controller
    {

        // Cambiado a readonly para cumplir con IDE0044
        static readonly string cadena = @"Data Source=.\SQLEXPRESS05;Initial Catalog=Proyecto;Integrated Security=true";


        // GET: Acceso
        public ActionResult Login()
        {
            return View();
        }


        public ActionResult Registrar()
        {
            return View();
        }





        [HttpPost]
        public ActionResult Registrar(Usuario oUsuario)
        {
            bool registrado;
            string mensaje;

            if (oUsuario.Contrasena == oUsuario.ConfirmarContrasena)
            {

                oUsuario.Contrasena = ConvertirSha256(oUsuario.Contrasena);
            }
            else
            {
                ViewData["Mensaje"] = "Las contraseñas no coinciden";
                return View();
            }

            using (SqlConnection cn = new SqlConnection(cadena))
            {

                SqlCommand cmd = new SqlCommand("sp_RegistrarUsuario", cn);
                cmd.Parameters.AddWithValue("Nombre", oUsuario.Nombre); //agregado para guardar el nombre
                cmd.Parameters.AddWithValue("Correo", oUsuario.Correo);
                cmd.Parameters.AddWithValue("Contrasena", oUsuario.Contrasena);
                cmd.Parameters.Add("Registrado", SqlDbType.Bit).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                cmd.ExecuteNonQuery();

                registrado = Convert.ToBoolean(cmd.Parameters["Registrado"].Value);
                mensaje = cmd.Parameters["Mensaje"].Value.ToString();


            }

            ViewData["Mensaje"] = mensaje;

            if (registrado)
            {
                return RedirectToAction("Login", "Acceso");
            }
            else
            {
                return View();
            }

        }







        [HttpPost]
        public ActionResult Login(Usuario oUsuario)
        {
            oUsuario.Contrasena = ConvertirSha256(oUsuario.Contrasena);

            using (SqlConnection cn = new SqlConnection(cadena))
            {

                SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", cn);
                cmd.Parameters.AddWithValue("Correo", oUsuario.Correo);
                cmd.Parameters.AddWithValue("Contrasena", oUsuario.Contrasena);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();


                // el codigo original daba error al cargar una contraseña incorrecta
                //oUsuario.IdUsuario = Convert.ToInt32(cmd.ExecuteScalar().ToString());

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int idUsuario))
                {
                    oUsuario.UsuarioId = idUsuario;
                }
                else
                {
                    oUsuario.UsuarioId = 0; // Usuario no válido
                }

            }

            if (oUsuario.UsuarioId != 0)
            {

                Session["usuario"] = oUsuario;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewData["Mensaje"] = "usuario o contaseña incorrecta";
                return View();
            }


        }






        public static string ConvertirSha256(string texto)
        {
            //using System.Text;
            //USAR LA REFERENCIA DE "System.Security.Cryptography"

            StringBuilder Sb = new StringBuilder();
            using (SHA256 hash = SHA256Managed.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(texto));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }



    }
}