using Microsoft.Data.SqlClient;

Console.WriteLine($"Runtime Version: {Environment.Version}");

string connStr = @"Server=localhost\SQLEXPRESS;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5";

try
{
    using var conn = new SqlConnection(connStr);
    conn.Open();

    using var cmd = new SqlCommand("SELECT COUNT(*) FROM Studentet", conn);
    int numri = (int)cmd.ExecuteScalar();

    Console.WriteLine($"Numri i rreshtave në tabelën Studentet: {numri}");
}
catch (SqlException ex)
{
    Console.WriteLine($"Gabim në lidhjen me databazën: {ex.Message}");
}