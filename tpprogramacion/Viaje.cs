using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tpprogramacion
{
    public class Viaje
    {
        public Viaje(int numeroreserva, Cliente clientito, Destino destinito, DateTime Fechasalida, DateTime FechaRetorno, int cantadult, int edadniño, int mediotransporte, int importe, int estado  )
        {
			_nReserva = numeroreserva;
			_cliente = clientito;
            _destino = destinito;
			_FechaSalida = Fechasalida;
			_FechaRetorno = FechaRetorno;
			_importe = importe;
			_estado = estado;
			_CantAdult = cantadult;
			_EdadesNiños = edadniño;
			_mediotransporte = mediotransporte;

        }

        private int _nReserva;

		public int nReserva
		{
			get { return _nReserva; }
			set { _nReserva = value; }
		}

		private Cliente _cliente;

		public Cliente cliente
		{
			get { return _cliente; }
			set { _cliente = value; }
		}

		private Destino _destino;

		public Destino destino
		{
			get { return _destino; }
			set { _destino = value; }
		}

		private DateTime _FechaSalida;

		public DateTime FechaSalida
        {
			get { return _FechaSalida; }
			set { _FechaSalida = value; }
		}

        private DateTime _FechaRetorno;

        public DateTime FechaRetorno
        {
            get { return _FechaRetorno; }
            set { _FechaRetorno = value; }
        }

		private int _CantAdult;

		public int CantAdult
        {
			get { return _CantAdult; }
			set { _CantAdult = value; }
		}

		private int _EdadesNiños;

		public int EdadesNiños
		{
			get { return _EdadesNiños; }
			set { _EdadesNiños = value; }
		}

		private int _mediotransporte;

		public int mediotransporte
        {
			get { return _mediotransporte; }
			set { _mediotransporte = value; }
		}

		private int _importe;

		public int importe
		{
			get { return _importe; }
			set { _importe = value; }
		}

		private int _estado;

		public int estado
		{
			get { return _estado; }
			set { _estado = value; }
		}

		public void CalcularImporteDevolucion(DateTime FechaCancelacion)
		{
			

		}

		public void Cancelar() 
		{

		}



	}
}