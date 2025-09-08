using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoublyLinkedList
{
    public class Song
    {
        public string Name { get; set; }
        public string Artist { get; set; }

        public Song(string name, string artist)
        {
            Name = name;
            Artist = artist;
        }

        public override string ToString()
        {
            return $"{Name} by {Artist}";
        }
    }
}
