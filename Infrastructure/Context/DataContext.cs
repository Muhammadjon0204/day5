using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{

    private readonly string connectionString = "Host = localhost ; Port = 5432 ; Database = Library ; Username = postgres ; Password = mai2026";

    public IDbConnection CreateConnection()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }

}
