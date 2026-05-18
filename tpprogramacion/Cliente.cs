using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tpprogramacion
{
    public class Cliente
    {

		private int _dni;

		public int dni
		{
			get { return _dni; }
			set { _dni = value; }
		}

		private string _nombre;

		public string nombre
		{
			get { return _nombre; }
			set { _nombre = value; }
		}

		private int _telefono;

		public int telefono
		{
			get { return _telefono; }
			set { _telefono = value; }
		}

		private List<Viaje> _lviajes;

        public List<Viaje> lviajes
		{
			get { return _lviajes; }
			set { _lviajes = value; }
		}

		public void AgregarViaje(Viaje viaje)
		{

		}

		public void ObtenerDestinosVisitados()
		{

		}
	}
}
