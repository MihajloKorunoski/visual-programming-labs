using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMPLib;

namespace Muzika
{
    internal class Song
    {
        public string Name { get; set; }
        public double rating { get; set; }
        public int duration { get; set; }
        public string URL { get; set; }

        public Song(string name, double rating, int duration, string url)
        {
            Name = name;
            this.rating = rating;
            this.duration = duration;
            URL = url;
        }

        public void playSong()
        {
            WindowsMediaPlayer player = new WindowsMediaPlayer();
            player.URL = URL;
            player.controls.play();
        }

        public override string ToString()
        {
            return $"Name: {Name}, Duration: {duration}, Rating: {rating}, URL: {URL}";
        }
    }
}