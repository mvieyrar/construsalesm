using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class InicioDeSesionService
    {
        public bool Iniciarsesion(string usuario, string contrasena)
        {            
            
            // Por simplicidad, vamos a asumir que el usuario es "admin" y la contraseña es "password".
            if (usuario == "admin" && contrasena == "password")
            {
                return true; // Inicio de sesión exitoso
            }
            return false; // Inicio de sesión fallido
        }
    }
}
