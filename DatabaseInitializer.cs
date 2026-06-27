using System;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.IO;

namespace SchoolSystem
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            var connStr = ConfigurationManager.ConnectionStrings["SchoolDB"].ConnectionString;
            var builder = new SqlConnectionStringBuilder(connStr);
            string dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var conn = new SqlConnection(builder.ConnectionString))
            {
                conn.Open();

                // Create database if not exists
                var cmd = new SqlCommand(
                    $"IF DB_ID('{dbName}') IS NULL CREATE DATABASE [{dbName}]", conn);
                cmd.ExecuteNonQuery();
            }

            // Now run the init script on the target database
            var scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "init-db.sql");
            if (File.Exists(scriptPath))
            {
                var script = File.ReadAllText(scriptPath);
                // Split by GO and execute each batch
                builder.InitialCatalog = dbName;
                using (var conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    foreach (var batch in script.Split(new[] { "\nGO\n", "\nGO\r\n", "\r\nGO\r\n" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        var batchText = batch.Trim();
                        if (string.IsNullOrEmpty(batchText)) continue;
                        using (var batchCmd = new SqlCommand(batchText, conn))
                        {
                            batchCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}
