using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace LogoKaresz
{
	public partial class Form1 : Form
	{
        /* Függvények */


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

        void Szirom(double a, Color sziromszin)
        {

            Balra(30);
			for (int i = 0; i < 2; i++)
            {
                Ív(60, a);
                Jobbra(120);
            }
            Jobbra(30);

            Odatölt(0, a/2, sziromszin);

            // Jobbra fordulás magyarázata: így jön ki a matek, hogy a végén teljesen körbeforduljon.
            // 60+x+60+x = 360
            // 120+2x = 360
            // 2x = 240
            // x = 120
        }

        void Kör_középpontból(double a, Color korszin)
        {
            Tollat(fel);
            Előre(a);
            Jobbra(90);
            Tollat(le);

            Ív(360, a);

			Tollat(fel);
			Jobbra(90);
			Előre(a);
			Tollat(le);

            Jobbra(180);

            Tölt(korszin);
		}

		void Virág(double a, Color sziromszín, Color körszín)
        {
            // alsó szirom csúcsához megy
            Tollat(fel);
            Jobbra(180);
            Előre(a);
            Tollat(le);


            for (int i = 0; i < 9; i++)
            {
                Szirom(6 * a, sziromszín);
                Jobbra(90);
                Tollat(fel);
                Ív(40, a);
                Tollat(le);
                Balra(90);
            }

            Tollat(fel);
            Jobbra(180);
            Előre(a);
            Tollat(le);

            Kör_középpontból(0.7*a, körszín);
		}

        void Odamozog(double fok, double a)
        {
            Tollat(fel);
            Jobbra(fok);
            Előre(a);
			Balra(fok);
            Tollat(le);
		}

		void Sor(double a, int n, Color sziromszín, Color körszín)
        {
            double szög = 60;

            for (int i = 0; i < n; i++)
            {
                Virág(a, sziromszín, körszín);
				Odamozog(szög, 11 * a);
                szög = (szög == 60 ? 120 : 60); // ha szög == 60 (?) akkor 120 legyen egyébként (:) legyen 60
			}

            // visszaállítjuk a legutolsó szögváltást

            szög = (szög == 60 ? 120 : 60); // ha szög == 60 (?) akkor 120 legyen egyébként (:) legyen 60

			// negatív értékkel lejátsszuk az odamozgatásokat --> ez visszaviszi az elejére
			

			for (int i = 0; i < n; i++)
			{
				Odamozog(szög, -11 * a);
				szög = (szög == 60 ? 120 : 60); // ha szög == 60 (?) akkor 120 legyen egyébként (:) legyen 60
			}

		}

		void Mozaik(double a, int n, int m, Color sziromszín, Color körszín)
        {
            for (int i = 0; i < n; i++)
            {
                Sor(a, m, sziromszín, körszín);
                Odamozog(0,11*a);
            }
        }

		/* Függvények vége */
		void FELADAT()
		{
            /* Ezt indítja a START gomb! */
            // Teleport(közép.X, közép.Y+150, észak);

            using (new Frissítés(false))
            {
                Virág(20, Color.MediumPurple, Color.Black);
            }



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
