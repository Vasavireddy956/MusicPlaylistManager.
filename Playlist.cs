using System;
using System.Collections.Generic;

namespace MusicPlaylistManager
{
    public class Playlist
    {
        private SongNode head;
        private SongNode tail;
        private SongNode current; // For Playback Simulation (Requirement 5)

        // Requirement 2: Add a new song
        public void AddSong(string title, string artist, string album, double duration, string genre)
        {
            SongNode newNode = new SongNode(title, artist, album, duration, genre);
            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
        }

        // Requirement 3a: Delete by Title
        public bool DeleteByTitle(string title)
        {
            SongNode temp = head;
            while (temp != null)
            {
                if (temp.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    RemoveNode(temp);
                    return true;
                }
                temp = temp.Next;
            }
            return false;
        }

        // Requirement 3b: Delete by Position
        public bool DeleteAt(int index)
        {
            SongNode temp = head;
            int count = 0;
            while (temp != null)
            {
                if (count == index)
                {
                    RemoveNode(temp);
                    return true;
                }
                temp = temp.Next;
                count++;
            }
            return false;
        }

        private void RemoveNode(SongNode node)
        {
            if (node.Previous != null) node.Previous.Next = node.Next;
            else head = node.Next;

            if (node.Next != null) node.Next.Previous = node.Previous;
            else tail = node.Previous;
        }

        // Requirement 4: Sorting (Bubble Sort implementation for simplicity)
        public void SortByArtist()
        {
            if (head == null) return;
            bool swapped;
            do
            {
                swapped = false;
                SongNode current = head;
                while (current.Next != null)
                {
                    if (string.Compare(current.Artist, current.Next.Artist) > 0)
                    {
                        SwapData(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        private void SwapData(SongNode a, SongNode b)
        {
            string tempTitle = a.Title; a.Title = b.Title; b.Title = tempTitle;
            string tempArtist = a.Artist; a.Artist = b.Artist; b.Artist = tempArtist;
            double tempDuration = a.Duration; a.Duration = b.Duration; b.Duration = tempDuration;
            // Swap other fields as needed...
        }

        // Requirement 6: Search
        public int Search(string title)
        {
            SongNode temp = head;
            int index = 0;
            while (temp != null)
            {
                if (temp.Title.Equals(title, StringComparison.OrdinalIgnoreCase)) return index;
                temp = temp.Next;
                index++;
            }
            return -1;
        }

        // Requirement 7: Shuffle
        public void Shuffle()
        {
            if (head == null) return;
            List<SongNode> nodes = new List<SongNode>();
            SongNode temp = head;
            while (temp != null) { nodes.Add(temp); temp = temp.Next; }

            Random rng = new Random();
            int n = nodes.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                SwapData(nodes[k], nodes[n]);
            }
        }

        public void Display()
        {
            SongNode temp = head;
            while (temp != null)
            {
                Console.WriteLine($"[{temp.Artist}] {temp.Title} ({temp.Duration} min)");
                temp = temp.Next;
            }
        }
    }
}
