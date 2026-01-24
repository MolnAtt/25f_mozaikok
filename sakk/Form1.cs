using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace LogoKaresz
{
	public partial class Form1 : Form
	{
        /* Függvények */

        void Alap(double a)
        {
            Tollszín(Color.SaddleBrown);
			for (int i = 0; i < 4; i++)
            {
				Előre(a);
				Jobbra(90);
				Ív(-90, a);
				Jobbra(90);
			}

            Odatölt(90, a, Color.SaddleBrown);
            Tollszín(Color.Black);
		}

        void Sor(int db, double a)
        {

            using (new Frissítés(false))
            {
                for (int i = 0; i < db; i++)
                {
				    Alap(a);
                    Oldalaz(3.5*a);
                }

                Oldalaz(-3.5 * a * db);
            }
        }

        void Asztal(int sorok_száma, int oszlopok_száma, double a)
        {

			// keret: mindig kezdjük ezzel!

			Oldalaz(-0.5 * a);
			Hátra(1.5 * a);

			Téglalap(sorok_száma * 3.5 * a + 0.5 * a, oszlopok_száma * 3.5 * a + 0.5 * a, Color.SaddleBrown, Color.BurlyWood);

			Előre(1.5 * a);
			Oldalaz(0.5 * a);


            Pihi(500);

			// belső rész: a mozaik

			for (int i = 0; i < sorok_száma; i++)
            {
                Sor(oszlopok_száma, a);

                Tollat(fel);
                Előre(3.5 * a);
                Tollat(le);
            }
            Tollat(fel);
            Hátra(sorok_száma*3.5*a);
            Tollat(le);



		}

		void Téglalap(double a, double b, Color széle, Color belseje)
        {
            Tollszín(széle);

            for (int i = 0; i < 2; i++)
            {
                Előre(a);
                Jobbra(90);
                Előre(b);
                Jobbra(90);
			}
            Odatölt(45, Math.Min(a,b), belseje);
			Tollszín(Color.Black);
        }

		void Oldalaz(double a)
        {
            Tollat(fel);
            Jobbra(90);
            Előre(a);
            Balra(90);
            Tollat(le);
		}

		/// <summary>
		/// Felemeli a tollat, elfordul az adott irányba, előre megy a megadott távolságot, és ott a megadott színnel tölt!
		/// </summary>
		/// <param name="irány">ennyit fordul jobbra</param>
		/// <param name="tav">ennyit megy</param>
		/// <param name="szin">ilyennel színez</param>
		void Odatölt(double irány, double tav, Color szin)
        {
            Tollat(fel);
            Jobbra(irány);
            Előre(tav);

            Tölt(szin, false);

			Hátra(tav);
			Balra(irány);
			Tollat(le);
        }

        void Kocka(double a, Color szin)
        {
            Téglalap(a, a, szin, szin);
        }

        void Sakksor(double a, int db, Color szin1, Color szin2)
        {
            Color szin = szin1;
            for (int i = 0; i < db; i++)
            {
                Kocka(a, szin);
                Oldalaz(a);
				// váltakozva színezés, szín váltása

				if (szin == szin1)
				{
					szin = szin2;
				}
				else
				{
					szin = szin1;
				}
			}
            Oldalaz(-a * db); // állapot-átlátszóság
		}

        void Sakkmozaik(double a, int sorokszama, int oszlopok_szama, Color szin1, Color szin2)
        {
            for (int i = 0; i < sorokszama; i++)
            {
                Sakksor(a, oszlopok_szama, szin1, szin2);  // fekete-fehér
                Tollat(fel);
                Előre(a);
                Tollat(le);

                // színek cseréje!

                Color temp = szin1;                         // szin1: fekete, szin2: fehér, temp: fekete
                szin1 = szin2;                              // szin1: fehér, szin2: fehér, temp: fekete
				szin2 = temp;                              // szin1: fehér, szin2: fekete, (temp: fekete)


                // (szin1, szin2) = (szin2, szin1); C#-ban és Pythonban ilyen is van. Máshol nemigen.

            }
            Tollat(fel);
            Hátra(sorokszama * a); // állapot-átlátszóság
            Tollat(le);
		}

		/* Függvények vége */
		void FELADAT()
		{
			/* Ezt indítja a START gomb! */
			// Teleport(közép.X, közép.Y+150, észak);

			Sakkmozaik(30, 5, 5, Color.Blue, Color.Red);
			//Sakksor(20, 8);

			//Kocka(30, Color.Black);
			//Kocka(20, Color.BlanchedAlmond);
		}
	}
}


/* HASZNÁLHATÓ PARANCSOK:
 
void Előre(double d):
    Előre lép d hosszan, és ha le van téve a toll, akkor vonalat is húz maga után. 
    Negatív szám esetén hátra lép.

void Hátra(double d): 
    Hátra lép d hosszan. 
    Negatív szám esetén előre lép.

void Jobbra(double d):
    Jobbra fordul d fokot. 
    Negatív szám esetén balra fordul annyit.

void Balra(double d):
    Balra fordul d fokot. 
    Negatív szám esetén jobbra fordul annyit.

void Pihi(int i):
    Karesz várni fog i ezredmásodpercet, mielőtt továbbrajzol.

void Tollat(bool b): 
    Ha b igaz, akkor leteszi a tollat és vonalat húz, mikor mozog. 
    Ha b hamis, akkor felemeli a tollat és nem húz vonalat, mikor mozog.
    a fel és le kifejezések logikai konstansok, tehát a Tollat(fel) fel fogja emelni a tollat, a Tollat(le) pedig leteszi a tollat.

Color Milyen_szín_van_itt():
    Megmondja, hogy Karesz milyen színű területen áll. A visszaadott érték Color típusú!

void Tölt(Color c, bool beszólós = true):
    A megadott c színnel kitölti azt a másik színnel körülhatárolt azonos színű régiót, ahol van. 
    Amennyiben a felület már eleve ilyen színű, akkor felugrik egy idegesítő ablak
    Ha van egy további, hamis argumentum, ez lenne a "beszólós paraméter" értéke, akkor nem ugrik fel popup ablak.

void Tollszín(Color c):
    Átállítja a rajzolás színét c színre. A megadott paraméter Color típusú! 
    Tehát pl. az lehet egy lehetséges bemenet, hogy Color.Red

void Tollszín(int i): 
    Hasonló a fentihez, de néhány színhez sorszám van rendelve és a megadott i-edik színt választja ilyenkor. Hasznos olyankor, amikor random vagy összevissza színekkel kell valamit kiszínezni!

void Tollvastagság(float v): 
    Átállítja a toll vastagságát v vastagságúra. 

void Ív(double f, double r):
    Elindul egy r sugarú körön úgy, hogy a végén f fokkal lesz elfordulva jobbra. Negatív érték esetén balra rajzolja az ívet.
        
void Ív((double, double)fr):
    Ugyanaz, mint az előbb, de egy double-double párral dolgozik. Az első a fok, a második a sugár.
 
bool Kilépek_e_a_pályáról(double d): 
    megmondja, hogy d hosszú előremenés után Karesz kilépne-e a pályáról.
 
void Fordulj(double d):
    Ez valójában a Jobbra(d) parancs.

void Lépj(double d): 
    ez valójában az Előre(d) parancs
 

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - 
A következő parancsok ún. Bezier-görbék rajzolására adnak lehetőséget. Ezeknek viszont nézz utána, mert nem nagyon lehet itt összefoglalni őket...

void Bezier(double ilyen_erővel_indul,
            double erre_néz_érkezéskor,
            double ilyen_erővel_érkezik,
            double az_érkezési_pont_jelenleg_ilyen_irányban_van,
            double az_érkezési_pont_ilyen_messze_van, 
            bool kontrolpont = false,
            bool kontrolszakasz = false
            ) 

void Bezier_3_pontos( (double, double) erre_indul, 
                      (double, double) erről_érkezik, 
                      (double, double) cél,
                      bool kontrolpont = false,
                      bool kontrolszakasz = false
                      )

void Bezier_3_pontos( Pont erre_indul, Pont erről_érkezik, Pont cél,
                      bool kontrolpont = false,
                      bool kontrolszakasz = false
                      ) 
 */
