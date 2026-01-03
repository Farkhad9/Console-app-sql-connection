using System;
using Microsoft.Data.SqlClient;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string connectionString = "Server=SUN03\\MAIN;Database=School;Trusted_Connection=True;TrustServerCertificate=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();


            InsertStudent(connection, "Ferhad Ismiyev", "2 ci kurs telebesi", 18);

            Console.WriteLine("Студент Ferhad Ismiyev добавлен!");
            Console.ReadLine();
        }
    }

    static void InsertStudent(SqlConnection connection, string name, string description, int age)
    {
        string insertSql = "INSERT INTO STUDENT ([Name], Description, Age) VALUES (@Name, @Description, @Age)";

        using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
        {
            insertCommand.Parameters.AddWithValue("@Name", name);
            insertCommand.Parameters.AddWithValue("@Description", description);
            insertCommand.Parameters.AddWithValue("@Age", age);

            insertCommand.ExecuteNonQuery();
        }
    }
}
