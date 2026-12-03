using System;
using System.Collections.Generic;
using System.Text;

namespace AppDesktopWINUI.Domain.Rules
{
    public class Reglas
    {

        public (bool,string) NombreValido(string nombre)
        {
            if(string.IsNullOrWhiteSpace(nombre) || nombre.Length < 3)
            {
                return (false, "Nombre Invalido");
            }
            else
            {
                return (true, "Bienvenido " + nombre + "!");
            }
        }


    }
}
