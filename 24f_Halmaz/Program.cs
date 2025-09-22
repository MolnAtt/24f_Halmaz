using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Policy;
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
			public int Count
			{
				get
				{
					return lista.Count;
				}
			}

			public SzámHalmaz()
			{
				this.lista = new List<int>();
			}



			public void Add(int item)
			{
				if (!this.lista.Contains(item)) // ezt betiltjuk!
				{
					this.lista.Add(item);
				}
			}


			public override string ToString()
			{
				// { 5, 3, 4, 8 }
				string s = "{ ";
				if (this.lista.Count != 0)
				{
					s += lista[0];
				}

				// további elemek kiírása
				for (int i = 1; i < this.lista.Count; i++)
				{
					s += ", " + lista[i];
				}
				return s + " }";
			}

			public void Remove(int szam)
			{
				int helye = Helye(szam);

				if (helye != this.lista.Count) // if {Contains(szam)} --> ez nem jó! emiatt kétszer keresnénk!
				{
					this.lista.RemoveAt(helye);
				}
			}

			public bool Contains(int szam) => this.lista.Count != Helye(szam);

			private int Helye(int szam) // ha nincs ilyen, akkor Count lesz!
			{
				int i = 0;
				while (i < this.lista.Count && this.lista[i] != szam)
				{
					i++;
				}
				return i;
			}

			public static bool operator <=(SzámHalmaz h, SzámHalmaz g)
			{
				int i = 0;
				while(i<h.lista.Count && g.Contains(h.lista[i]))
				{
					i++;
				}
				return i < h.lista.Count;
			}

			public static bool operator >=(SzámHalmaz h, SzámHalmaz g) => g <= h;
			public static bool operator <(SzámHalmaz h, SzámHalmaz g) => h <= g && h.Count < g.Count;
			public static bool operator >(SzámHalmaz h, SzámHalmaz g) => g < h;
			public static bool operator ==(SzámHalmaz h, SzámHalmaz g) => h <= g && h.Count == g.Count;
			public static bool operator !=(SzámHalmaz h, SzámHalmaz g) => !(h == g);


			
			// Unió +
			// Metszet *
			// Különbség -
			// Szimmetrikus differencia ^

		}

		static void Main(string[] args)
		{
			SzámHalmaz h = new SzámHalmaz();
			h.Add(50);
			h.Add(24);
			h.Add(4);
			

			SzámHalmaz g = new SzámHalmaz();
			g.Add(4);
			g.Add(24);
			g.Add(50);
			g.Add(50);

			int db = g.Count;
			Console.WriteLine(db);
			Console.WriteLine(h);
			Console.WriteLine(g);


		}
	}
}
