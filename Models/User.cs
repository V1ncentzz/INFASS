namespace infass.Models
{
    public class User
    {
        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public string ConfirmPassword { get; set; } = "";

        public string Sql()
        {

            string[] fields =
               {
                    "FullName",
                    "Email",
                    "Password"
                };

            string[] values =
                {
                    $"'{FullName}'",
                    $"'{Email}'",
                    $"'{Password}'"
                };

            return
                $"INSERT INTO User({string.Join(", ", fields)}) " +
                $"VALUES({string.Join(", ", values)})";
        }

        //public string Login()
        //{
        //    return
        //        "SELECT * FROM User " + "\n" +
        //        "WHERE Email = '" + Email + "' AND Password = '" + Password + "'";
        //}   }

        public string _sqlGetTable(string tableName) { string sql = $"SELECT * FROM {tableName}"; return sql; }
    }
}
