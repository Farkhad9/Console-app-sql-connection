using Microsoft.Data.SqlClient;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string connectionString = "Server=localhost\\SQLEXPRESS;Database=School;Trusted_Connection=True;TrustServerCertificate=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();


            //InsertStudent(connection, "Ferhad Ismiyev", "1 ci kurs telebesi", 18);
            //InsertStudent(connection, "Nicat Shakirli", "4 ci kurs telebesi", 20);
            //InsertStudent(connection, "Meherrem Mamedov", "3 ci kurs telebesi", 19);
            //InsertStudent(connection, "Murad Aliyev", "2 ci kurs telebesi", 18);
            UpdateStudent(connection, 14, "Ferhad Ismiyev", "2 ci kurs telebesi", 19);
            DeleteStudent(connection, 2);

            Console.ReadLine();
        }
    }

    static void InsertStudent(SqlConnection connection, string name, string description, int age)
    {
        string insertSql = "INSERT INTO  Students ([Name], Description, Age) VALUES (@Name, @Description, @Age)";

        using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
        {
            insertCommand.Parameters.AddWithValue("@Name", name);
            insertCommand.Parameters.AddWithValue("@Description", description);
            insertCommand.Parameters.AddWithValue("@Age", age);

            insertCommand.ExecuteNonQuery();
        }
    }
    static void UpdateStudent(SqlConnection connection, int id, string name, string description, int age)
    {
        string updateSql = @"UPDATE Students
                         SET [Name] = @Name,
                             Description = @Description,
                             Age = @Age
                         WHERE Id = @Id";

        using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
        {
            updateCommand.Parameters.AddWithValue("@Id", id);
            updateCommand.Parameters.AddWithValue("@Name", name);
            updateCommand.Parameters.AddWithValue("@Description", description);
            updateCommand.Parameters.AddWithValue("@Age", age);

            updateCommand.ExecuteNonQuery();
        }
    }
    static void DeleteStudent(SqlConnection connection, int id)
    {
        string deleteSql = "DELETE FROM Students WHERE Id = @Id";

        using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
        {
            deleteCommand.Parameters.AddWithValue("@Id", id);
            deleteCommand.ExecuteNonQuery();
        }
    }

}
