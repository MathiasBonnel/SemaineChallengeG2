using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

internal static class LecteurSqlExtensions
{
    public static int Entier(this MySqlDataReader r, string colonne)
    {
        return Convert.ToInt32(r.GetValue(r.GetOrdinal(colonne)));
    }

    public static int? EntierNullable(this MySqlDataReader r, string colonne)
    {
        int i = r.GetOrdinal(colonne);
        if (r.IsDBNull(i))
            return null;
        return Convert.ToInt32(r.GetValue(i));
    }

    public static string Texte(this MySqlDataReader r, string colonne)
    {
        int i = r.GetOrdinal(colonne);
        return r.IsDBNull(i) ? "" : r.GetString(i);
    }

    public static DateTime Date(this MySqlDataReader r, string colonne)
    {
        return r.GetDateTime(r.GetOrdinal(colonne));
    }
}
