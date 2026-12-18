using MySql.Data.MySqlClient;

namespace AtelierLutins
{
    public static class ConnexionSql
    {
        private const string ChaineConnexion = "Server=localhost;Port=3306;Database=challenge_noel;Uid=root;Pwd=;";

        public static MySqlConnection Creer()
        {
            return new MySqlConnection(ChaineConnexion);
        }

        public static bool Tester()
        {
            try
            {
                using (MySqlConnection cnx = Creer()) { cnx.Open(); }
                return true;
            }
            catch (MySqlException)
            {
                return false;
            }
        }
    }
}
