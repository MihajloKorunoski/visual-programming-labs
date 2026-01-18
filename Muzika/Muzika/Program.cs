using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Muzika
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Song song1 = new Song("Bohemian Rhapsody", 4.5, 250, "D:\\Albums\\2007 - Avenged Sevenfold (Restored)\\21312312");
                Song song2 = new Song("I want to break free", 3.5, 200, "test2");
                Song song3 = new Song("The show must go on", 4.6, 150, "test3");

                Album album = new Album();
                album.Name = "Queen";
                album.Year = 1984;
                album.addSong(song1);
                album.addSong(song2);
                album.addSong(song3);
                Console.WriteLine(album);
                Console.Read();
                song1.playSong();
            }
            catch (SongNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
        }
    }
}
