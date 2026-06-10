namespace CityExplore.Models;

public class Category
{
    public string Key { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool IsSelected { get; set; }

    public string DisplayTitle => IsSelected ? $"{Emoji} {Title} ✓" : $"{Emoji} {Title}";
}
