using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tpprogramacion
{
    public class Usuario
    {
		public string _username;

		public string username
		{
			get { return _username; }
			set { _username = value; }
		}

		private int _contraseña;

		public int contraseña
		{
			get { return _contraseña; }
			set { _contraseña = value; }
		}

		private Perfil _perfil;

		public Perfil perfil
		{
			get { return _perfil; }
			set { _perfil = value; }
		}

		public void ValidarContraseña(int contraseña)
		{
			if(contraseña == _contraseña) 
			{
				
			}
			
		}




	}
}