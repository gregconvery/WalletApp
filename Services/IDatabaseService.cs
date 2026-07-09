namespace WalletApp.Services;

public interface IDatabaseService
{
    Task InitializeAsync();
    Task<string> GetDatabasePathAsync();
    Task BackupDatabaseAsync(string backupPath);
    Task RestoreDatabaseAsync(string backupPath);
    Task ClearAllDataAsync();
}
