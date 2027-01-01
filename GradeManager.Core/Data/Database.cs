using GradeManager.Core.Services;
using Microsoft.Data.Sqlite;

namespace GradeManager.Core.Data;

/// <summary>
/// Opens the SQLite file, creates the tables and runs parameterised SQL.
/// Repositories use this class, so connection handling lives in one place.
/// SQLite has no real asynchronous I/O, so these methods are synchronous.
/// </summary>
public class Database
{
    private const int ConstraintError = 19;
    private readonly string _connectionString;

    public Database(string filePath)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = filePath,
            ForeignKeys = true
        }.ToString();
    }

    /// <summary>Applies any schema changes this database file does not have yet.</summary>
    public void Initialise()
    {
        using var connection = Open();
        var version = Convert.ToInt32(Scalar(connection, "PRAGMA user_version"));

        for (var next = version; next < Schema.Migrations.Length; next++)
        {
            using var transaction = connection.BeginTransaction();
            Execute(connection, Schema.Migrations[next]);
            Execute(connection, $"PRAGMA user_version = {next + 1}");
            transaction.Commit();
        }
    }

    public List<T> Query<T>(
        string sql, Func<SqliteDataReader, T> map, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = CreateCommand(connection, sql, parameters);
        using var reader = command.ExecuteReader();

        var rows = new List<T>();
        while (reader.Read())
        {
            rows.Add(map(reader));
        }
        return rows;
    }

    public int Count(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        return Convert.ToInt32(Scalar(connection, sql, parameters));
    }

    public int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        return Execute(connection, sql, parameters);
    }

    /// <summary>Runs several statements so that either all of them succeed or none do.</summary>
    public void InTransaction(Action<SqliteConnection> work)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        work(connection);
        transaction.Commit();
    }

    public static int Execute(
        SqliteConnection connection, string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = CreateCommand(connection, sql, parameters);
        return Guard(command.ExecuteNonQuery);
    }

    public static object? Scalar(
        SqliteConnection connection, string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = CreateCommand(connection, sql, parameters);
        return Guard(command.ExecuteScalar);
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static SqliteCommand CreateCommand(
        SqliteConnection connection, string sql, (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
        return command;
    }

    // The services check for duplicates first. This is the safety net behind them.
    private static T Guard<T>(Func<T> action)
    {
        try
        {
            return action();
        }
        catch (SqliteException exception) when (exception.SqliteErrorCode == ConstraintError)
        {
            throw new AppException(
                "That change conflicts with an existing record, so it was not saved.", exception);
        }
    }
}
