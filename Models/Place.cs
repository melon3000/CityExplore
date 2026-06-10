using SQLite;

namespace CityExplore.Models;

public class Place
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public string Name { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public string ImageName { get; set; } = string.Empty;
    public string CategoryKey { get; set; } = string.Empty;
    public string CategoryEmoji { get; set; } = string.Empty;
    public string CategoryTitle { get; set; } = string.Empty;

    [Ignore]
    public string CategoryDisplay => $"{CategoryEmoji} {(string.IsNullOrWhiteSpace(CategoryTitle) ? CategoryKey : CategoryTitle)}";
}
