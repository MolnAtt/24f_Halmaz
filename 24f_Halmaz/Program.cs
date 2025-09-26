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

		class Halmaz<T>
		{
			private List<T> lista;
			public int Count
			{
				get
				{
					return lista.Count;
				}
			}
			public Halmaz()
			{
				this.lista = new List<T>();
			}
			public Halmaz(Halmaz<T> h)
			{
				this.lista = new List<T>(h.lista);
			}
			public void Add(T item)
			{
				if (!this.Contains(item))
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
			public void Remove(T elem)
			{
				int helye = Helye(elem);

				if (helye != this.lista.Count) // if {Contains(szam)} --> ez nem jó! emiatt kétszer keresnénk!
				{
					this.lista.RemoveAt(helye);
				}
			}
			public bool Contains(T elem) => this.lista.Count != Helye(elem);

			private int Helye(T elem) // ha nincs ilyen, akkor Count lesz!
			{
				int i = 0;
				while (i < this.lista.Count && !this.lista[i].Equals(elem))
				{
					i++;
				}
				return i;
			}
			public static bool operator <=(Halmaz<T> h, Halmaz<T> g)
			{
//				Console.Error.WriteLine("elkezdődik a részhalmazvizsgálat");
				int i = 0;
				while(i<h.lista.Count && g.Contains(h.lista[i]))
				{
					i++;
//					Console.Error.WriteLine($"{h.lista[i]} benne van g-ben");
				}
//				Console.Error.WriteLine($"i = {i}-vel leállt a részhalmazvizsgálat");
				return i >= h.lista.Count;
			}
			public static bool operator >=(Halmaz<T> h, Halmaz<T> g) => g <= h;
			public static bool operator <(Halmaz<T> h, Halmaz<T> g) => h <= g && h.Count < g.Count;
			public static bool operator >(Halmaz<T> h, Halmaz<T> g) => g < h;
			public static bool operator ==(Halmaz<T> h, Halmaz<T> g) => h <= g && h.Count == g.Count;
			public static bool operator !=(Halmaz<T> h, Halmaz<T> g) => !(h == g);

			public static Halmaz<T> operator +(Halmaz<T> h, Halmaz<T> g)
			{
				// h elemeit bemásoljuk a result-ba.
				Halmaz<T> result = new Halmaz<T>(h);
				foreach (T elem in g.lista)
				{
					result.Add(elem);
				}
				return result;
			}

			public static Halmaz<T> operator *(Halmaz<T> h, Halmaz<T> g)
			{
				Halmaz<T> result = new Halmaz<T>();
				foreach (T h_elem in h.lista)
				{
					if (g.Contains(h_elem))
					{
						result.Add(h_elem);
					}
				}
				return result;
			}

			public static Halmaz<T> operator -(Halmaz<T> h, Halmaz<T> g)
			{
				Halmaz<T> result = new Halmaz<T>();
				foreach (T h_elem in h.lista)
				{
					if (!g.Contains(h_elem))
					{
						result.Add(h_elem);
					}
				}
				return result;
			}
			//public static SzámHalmaz operator ^(SzámHalmaz h, SzámHalmaz g)
			//{

			//}



			// hf1: Szimmetrikus differencia ^
			// hf2: 2 db új konstruktor: egy lista és egy tömb alapján

			// generikus típus

		}

		static void Main(string[] args)
		{
			Halmaz<int> h = new Halmaz<int>();
			h.Add(50);
			h.Add(24);
			h.Add(4);


			Halmaz<int> g = new Halmaz<int>();
			g.Add(4);
			g.Add(24);
			g.Add(50);
			g.Add(50);

			Halmaz<int> a = new Halmaz<int>();
			a.Add(14);
			a.Add(24);
			a.Add(50);
			a.Add(60);

			Halmaz<int> b = new Halmaz<int>();
			b.Add(14);
			b.Add(24);
			b.Add(60);


			int db = g.Count;
			Console.WriteLine(db);
			Console.WriteLine("h = " + h.ToString());
			Console.WriteLine("g = " + g.ToString());
			Console.WriteLine("a = " + a.ToString());
			Console.WriteLine("b = " + b.ToString());
			Console.WriteLine("g+a = " + (g + a).ToString());
			Console.WriteLine("g*a = " + (g * a).ToString());
			Console.WriteLine("g-a = " + (g - a).ToString());
			Console.WriteLine("g<a: " + (g < a).ToString());
			Console.WriteLine("g<h: " + (g < h).ToString());
			Console.WriteLine("b<a: " + (b < a).ToString());
			Console.WriteLine("a<b: " + (a < b).ToString());
			Console.WriteLine("g<=a: " + (g <= a).ToString());
			Console.WriteLine("g<=h: " + (g <= h).ToString());
			Console.WriteLine("b<=a: " + (b <= a).ToString());
			Console.WriteLine("a<=b: " + (a <= b).ToString());
			Console.WriteLine("g==h: " + (g == h).ToString());
			Console.WriteLine("a!=b: " + (a != b).ToString());

			g.Remove(50);
			Console.WriteLine(g);
			g.Remove(51);
			Console.WriteLine(g);

		}
	}
}
