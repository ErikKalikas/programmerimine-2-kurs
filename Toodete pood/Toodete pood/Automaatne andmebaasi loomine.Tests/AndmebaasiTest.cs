using Automaatne_andmebaasi_loomine;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Automaatne_andmebaasi_loomine.Tests;

public abstract class AndmebaasiTest : IDisposable
{
    private readonly SqliteConnection _yhendus;
    protected readonly ToodedContext Db;

    protected AndmebaasiTest()
    {
        _yhendus = new SqliteConnection("DataSource=:memory:");
        _yhendus.Open();

        var options = new DbContextOptionsBuilder<ToodedContext>()
            .UseSqlite(_yhendus)
            .Options;

        Db = new ToodedContext(options);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _yhendus.Dispose();
    }
}
