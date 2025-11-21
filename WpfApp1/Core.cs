using WpfApp1.core_sqlite;

namespace WpfApp1
{
    public class Core
    {
        public static MainWindow FirstWindow { get; set; } = null;
        public static DBContextSQLiteEx db = new DBContextSQLiteEx();
        public const string _configName = "configLogin.cnf";
    }
}
