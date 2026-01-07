public class SongNode {
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Album { get; set; }
    public double Duration { get; set; }
    public string Genre { get; set; }
    public SongNode Next { get; set; }
    public SongNode Previous { get; set; } // Doubly linked list for playback simulation [cite: 18]

    public SongNode(string title, string artist, string album, double duration, string genre) {
        Title = title;
        Artist = artist;
        Album = album;
        Duration = duration;
        Genre = genre;
    }
}
