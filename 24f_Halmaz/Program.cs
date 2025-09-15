using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _24f_Halmaz
{
	internal class Program
	{

		class SzámHalmaz
		{
			private List<int> lista;
			public int Count { get { return lista.Count; } }

			public SzámHalmaz()
			{
				this.lista = new List<int>();
			}

			public void Add(int item)
			{
				if (!this.lista.Contains(item))
				{
					this.lista.Add(item);
				}
			}

		}

		static void Main(string[] args)
		{
			SzámHalmaz h = new SzámHalmaz();
			h.Add(50);
			h.Add(24);
			h.Add(4);

			

			SzámHalmaz g = new SzámHalmaz();
			h.Add(4);
			h.Add(24);
			h.Add(50);
			h.Add(50);


			int db = g.Count;

		}
	}
}
