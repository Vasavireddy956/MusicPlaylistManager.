using System;
using System.IO;

namespace MusicPlaylistManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Playlist myPlaylist = new Playlist();

            // Requirement 1: Load CSV Data
            string filePath = "songs_list.csv"; 
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines.Skip(1)) // Skip header
                {
                    string[] parts = line.Split(',');
                    myPlaylist.AddSong(parts[0], parts[1], parts[2], double.Parse(parts[3]), parts[4]);
                }
            }

            // Simple Menu
            Console.WriteLine("--- Music Playlist Manager ---");
            myPlaylist.Display();

            // Demonstrate Search
            int pos = myPlaylist.Search("Sample Song");
            Console.WriteLine($"Song found at: {pos}");

            // Demonstrate Sorting
            myPlaylist.SortByArtist();
            Console.WriteLine("\n--- Sorted by Artist ---");
            myPlaylist.Display();
        }
    }
}
