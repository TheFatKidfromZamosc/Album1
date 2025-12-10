namespace Albums1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamReader reader = new StreamReader("Data.txt");
            /*************************************
             * nazwa funkcji : StreamReader
             * opis funkcji : zczytuje dane do obiektu reader, który pozwala 
             *                odczyt z pliku Data.txt
             * parametry funkcji : plik.txt
             * zwracany typ i opis : brak
             * autor : Michael
             * ***********************************/
            string[] album = reader.ReadToEnd().Split('\n');
            /*************************************
             * nazwa funkcji : ReadToEnd
             * opis funkcji : zczytuje dane z obiektu reader 
             *                oraz rozdziela poszczególne linie za pomocą funkcji Split('\n')
             * parametry funkcji : brak
             * zwracany typ i opis : string z zawartością całego pliku
             * autor : Michael
             * ***********************************/
            int i = 0;
            int j = 0;
            string[] artists = new string[Convert.ToInt16(album.Length/6)];
            string[] titles = new string[Convert.ToInt16(album.Length / 6)];
            int[] songsNumber = new int[Convert.ToInt16(album.Length / 6)];
            int[] year = new int[Convert.ToInt16(album.Length / 6)];
            string[] donwloadNumber = new string[album.Length / 6];
            // przypisywanie danych z pliku do tablic
           while (i < album.Length) {

                artists[j] = album[i].Trim();
                i++;
                titles[j] = album[i].Trim();
                i++;
                songsNumber[j] = Convert.ToInt16(album[i].Trim());
                i++;
                year[j] = Convert.ToInt16(album[i].Trim());
                i++;
                donwloadNumber[j] = album[i].Trim();
                i += 2;
                j++;
               
            }
           // wypisywanie zawartości tablic
            for (i = 0; i < artists.Length; i++)
            {
            Console.WriteLine(artists[i]);
            Console.WriteLine(titles[i]);
             Console.WriteLine(songsNumber[i]);
                Console.WriteLine(year[i]);
                Console.WriteLine(donwloadNumber[i]);
                Console.WriteLine();
            }
        }
    }
}
