using WalletApp.Data;

namespace WalletApp.Services;

public class DatabaseService : IDatabaseService
{
    private readonly WalletDbContext _dbContext;
    private readonly string _databasePath;

    public DatabaseService(WalletDbContext dbContext)
    {
        _dbContext = dbContext;
        _databasePath = Path.Combine(FileSystem.AppDataDirectory, "walletapp.db");
    }

    public async Task InitializeAsync()
    {
        try
        {
            await _dbContext.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex}");
        }
    }

    public Task<string> GetDatabasePathAsync()
    {
        return Task.FromResult(_databasePath);
    }

    public async Task BackupDatabaseAsync(string backupPath)
    {
        if (File.Exists(_databasePath))
        {
            File.Copy(_databasePath, backupPath, true);
            await Task.CompletedTask;
        }
    }

    public async Task RestoreDatabaseAsync(string backupPath)
    {
        if (File.Exists(backupPath))
        {
            File.Copy(backupPath, _databasePath, true);
            await Task.CompletedTask;
        }
    }

    public async Task ClearAllDataAsync()
    {
        try
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Clear data error: {ex}");
        }
    }
}
