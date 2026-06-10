using CityExplore.Models;
using SQLite;

namespace CityExplore.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? database;
    private readonly SemaphoreSlim initializeLock = new(1, 1);
    private readonly string databasePath = Path.Combine(FileSystem.AppDataDirectory, "cityexplorer.db3");

    public async Task InitializeAsync()
    {
        if (database is not null)
            return;

        await initializeLock.WaitAsync();

        try
        {
            if (database is not null)
                return;

            SQLitePCL.Batteries_V2.Init();

            database = new SQLiteAsyncConnection(
                databasePath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            await database.CreateTableAsync<Place>();
        }
        catch
        {
            database = null;
            throw;
        }
        finally
        {
            initializeLock.Release();
        }
    }

    public async Task<List<Place>> GetFavoritesAsync()
    {
        try
        {
            await InitializeAsync();
            return await database!.Table<Place>().OrderBy(p => p.Name).ToListAsync();
        }
        catch
        {
            return new List<Place>();
        }
    }

    public async Task<bool> AddFavoriteAsync(Place place)
    {
        try
        {
            await InitializeAsync();

            if (await IsFavoriteAsync(place.Name))
                return false;

            var favorite = new Place
            {
                Name = place.Name,
                ShortDescription = place.ShortDescription,
                FullDescription = place.FullDescription,
                ImageName = place.ImageName,
                CategoryKey = place.CategoryKey,
                CategoryEmoji = place.CategoryEmoji,
                CategoryTitle = place.CategoryTitle
            };

            await database!.InsertAsync(favorite);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task DeleteFavoriteAsync(Place place)
    {
        try
        {
            await InitializeAsync();

            if (place.Id > 0)
            {
                await database!.DeleteAsync(place);
                return;
            }

            var existing = await database!.Table<Place>()
                .Where(p => p.Name == place.Name)
                .FirstOrDefaultAsync();

            if (existing is not null)
                await database.DeleteAsync(existing);
        }
        catch
        {
        }
    }

    public async Task<bool> IsFavoriteAsync(string name)
    {
        try
        {
            await InitializeAsync();
            var existing = await database!.Table<Place>()
                .Where(p => p.Name == name)
                .FirstOrDefaultAsync();

            return existing is not null;
        }
        catch
        {
            return false;
        }
    }
}
