// SubscriptionTracker
// Copyright (c) 2026 Tony Celsi
// SPDX-License-Identifier: GPL-3.0-only
//
// Original Author: Tony Celsi
// Author attribution requirements: See README.md.

using Microsoft.Data.Sqlite;
using SubscriptionTracker.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SubscriptionTracker.Data
{
    public class SubscriptionRepository
    {
        private readonly string _connectionString;

        public SubscriptionRepository()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SubscriptionTracker");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(
                folder, "Subscriptions.db");

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databasePath
            }.ToString();

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Subscriptions
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Category TEXT NOT NULL DEFAULT '',
                    Cost INTEGER NOT NULL DEFAULT 0,
                    BillingCycle TEXT NOT NULL DEFAULT 'Monthly',
                    NextRenewalDate TEXT,
                    ReminderDays INTEGER NOT NULL DEFAULT 30,
                    AutoRenew INTEGER NOT NULL DEFAULT 1,
                    PaymentMethod TEXT NOT NULL DEFAULT '',
                    Website TEXT NOT NULL DEFAULT '',
                    Status TEXT NOT NULL DEFAULT 'Active',
                    Notes TEXT NOT NULL DEFAULT ''
                );";

            command.ExecuteNonQuery();
        }

        public List<Subscription> GetAll()
        {
            var subscriptions = new List<Subscription>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT *
                FROM Subscriptions
                ORDER BY NextRenewalDate IS NULL,
                         NextRenewalDate,
                         Name;";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                subscriptions.Add(new Subscription
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Cost = reader.GetInt64(3) / 100m,
                    BillingCycle = reader.GetString(4),

                    NextRenewalDate = reader.IsDBNull(5)
                        ? null
                        : DateTime.ParseExact(
                            reader.GetString(5),
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture),

                    ReminderDays = reader.GetInt32(6),
                    AutoRenew = reader.GetInt32(7) == 1,
                    PaymentMethod = reader.GetString(8),
                    Website = reader.GetString(9),
                    Status = reader.GetString(10),
                    Notes = reader.GetString(11)
                });
            }

            return subscriptions;
        }

        public void Add(Subscription subscription)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO Subscriptions
                (
                    Name, Category, Cost, BillingCycle,
                    NextRenewalDate, ReminderDays, AutoRenew,
                    PaymentMethod, Website, Status, Notes
                )
                VALUES
                (
                    $Name, $Category, $Cost, $BillingCycle,
                    $NextRenewalDate, $ReminderDays, $AutoRenew,
                    $PaymentMethod, $Website, $Status, $Notes
                );

                SELECT last_insert_rowid();";

            AddParameters(command, subscription);

            subscription.Id = Convert.ToInt32(
                command.ExecuteScalar());
        }

        public void Update(Subscription subscription)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Subscriptions
                SET
                    Name = $Name,
                    Category = $Category,
                    Cost = $Cost,
                    BillingCycle = $BillingCycle,
                    NextRenewalDate = $NextRenewalDate,
                    ReminderDays = $ReminderDays,
                    AutoRenew = $AutoRenew,
                    PaymentMethod = $PaymentMethod,
                    Website = $Website,
                    Status = $Status,
                    Notes = $Notes
                WHERE Id = $Id;";

            AddParameters(command, subscription);

            command.Parameters.AddWithValue(
                "$Id", subscription.Id);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                DELETE FROM Subscriptions
                WHERE Id = $Id;";

            command.Parameters.AddWithValue("$Id", id);

            command.ExecuteNonQuery();
        }

        private static void AddParameters(
            SqliteCommand command,
            Subscription subscription)
        {
            command.Parameters.AddWithValue(
                "$Name", subscription.Name);

            command.Parameters.AddWithValue(
                "$Category", subscription.Category);

            command.Parameters.AddWithValue(
                "$Cost", decimal.ToInt64(
                    Math.Round(subscription.Cost * 100m,
                        0, MidpointRounding.AwayFromZero)));

            command.Parameters.AddWithValue(
                "$BillingCycle", subscription.BillingCycle);

            command.Parameters.AddWithValue(
                "$NextRenewalDate",
                (object?)subscription.NextRenewalDate?.ToString(
                    "yyyy-MM-dd", CultureInfo.InvariantCulture)
                    ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "$ReminderDays", subscription.ReminderDays);

            command.Parameters.AddWithValue(
                "$AutoRenew", subscription.AutoRenew ? 1 : 0);

            command.Parameters.AddWithValue(
                "$PaymentMethod", subscription.PaymentMethod);

            command.Parameters.AddWithValue(
                "$Website", subscription.Website);

            command.Parameters.AddWithValue(
                "$Status", subscription.Status);

            command.Parameters.AddWithValue(
                "$Notes", subscription.Notes);
        }
    }
}
