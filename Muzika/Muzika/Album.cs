using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Muzika
{
    internal class Album
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public List<Song> Songs { get; set; }

        public Album()
        {
            Songs = new List<Song>();
        }

        public Album(string name, int year, List<Song> songs)
        {
            Name = name;
            Year = year;
            foreach (var Song in songs)
            {
                Songs.Add(Song);
            }
        }

        public void addSong(Song s)
        {
            Songs.Add(s);
        }

        public Song findSong(string find)
        {
            foreach (var s in Songs)
            {
                if (s.Name.Equals(find, StringComparison.OrdinalIgnoreCase))
                {
                    return s;
                }
            }

            throw new SongNotFoundException("The song " + find + " is not found in the Album");
        }

        public void removeSong(String name)
        {
            for (int i = 0; i < Songs.Count; i++)
            {
                if (Songs[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    Songs.RemoveAt(i);
                    i--;
                }
            }
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("Name of album: " + Name + "\n");
            stringBuilder.Append("Year: " + Year + "\n");
            stringBuilder.Append("Songs: \n");
            foreach (var s in Songs)
            {
                stringBuilder.Append(s + "\n");
            }

            return stringBuilder.ToString();
        }
    }
}