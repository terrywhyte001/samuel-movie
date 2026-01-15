using Microsoft.AspNetCore.Mvc.Rendering;

namespace MvcMovie.Models;

public class MovieSearchViewModel
{
    public List<Movie>? Movies { get; set; }
    public SelectList? Genres { get; set; }
    public SelectList? Years { get; set; }
    public string? SearchGenre { get; set; }
    public string? SearchString { get; set; }
}
