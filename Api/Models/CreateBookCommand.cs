namespace Api.Models
{
    public class CreateBookCommand
    {
        public string? Title { get; set; } 
        public int ReleaseYear { get; set; }
        public List<string> Authors { get; set; } = [];
    }
}
