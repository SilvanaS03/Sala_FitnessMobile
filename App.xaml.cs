using Sala_FitnessMobile.Data;

namespace Sala_FitnessMobile;

public partial class App : Application
{
    private static AppDatabase database;

    public static AppDatabase Database
    {
        get
        {
            if (database == null)
            {
                string dbPath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "SalaFitness.db3"
                );

                database = new AppDatabase(dbPath);
            }

            return database;
        }
    }

    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}
