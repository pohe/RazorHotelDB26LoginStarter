namespace RazorHotelDB26Login.Services
{
    public static class Secret
    {
       //Der kunne være password gemt i connectionstring
        private static string _connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

        //Dette er en test af secret...
        public static string ConnectionString
        {
            get { return _connectionString; }

        }

        //der kan anvendes forskellige connectionsstring, hvis man vil have en test db
        public static string ConnectionStringTest
        {
            get { return _connectionString; }

        }
    }
}
