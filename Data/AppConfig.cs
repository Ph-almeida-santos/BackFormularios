namespace WebEmMVC.Context
{
    public class AppConfig
    {
        public static string GetConnectionString()
        {
            return "Server = (localdb)\\MSSQLLocalDB; Database = ProjetoSugestao; Trusted_Connection = True;";
        }
    }
}
