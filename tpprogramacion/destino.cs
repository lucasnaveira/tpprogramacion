using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tpprogramacion
{
    public class Destino
    {
		private int _id;

		public int id
		{
			get { return _id; }
			set { _id = value; }
		}

		private string _nombreDest;

		public string nombredest
		{
			get { return _nombreDest; }
			set { _nombreDest = value; }
		}

		private int _cupo;

		public int cupo
		{
			get { return _cupo; }
			set { _cupo = value; }
		}

		public void DescontarCupo(int cantidad)
		{

		}

        public void AumentarCupo(int cantidad)
        {

        }


		public bool Haycupo(int cantidad)
		{
			return true;
		}
    }
}