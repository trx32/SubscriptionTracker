// SubscriptionTracker
// Copyright (c) 2026 Tony Celsi
// SPDX-License-Identifier: GPL-3.0-only
//
// Original Author: Tony Celsi
// Author attribution requirements: See README.md.
using SubscriptionTracker.Models;
using System;
using System.Windows;

namespace SubscriptionTracker.Dialogs
{
    public partial class SubscriptionDialog : Window
    {
        public Subscription Subscription { get; private set; }

        public SubscriptionDialog(Subscription? subscription = null)
        {
            InitializeComponent();

            Subscription = subscription ?? new Subscription();

            InitializeLists();

            LoadSubscription();

            WireEvents();

            NameTextBox.Focus();
        }

        private void InitializeLists()
        {
            CategoryComboBox.ItemsSource = new[]
            {
                "Trading",
                "Market Data",
                "Software",
                "AI Services",
                "Internet",
                "Entertainment",
                "Education",
                "Business",
                "Household",
                "Insurance",
                "Other"
            };

            BillingCycleComboBox.ItemsSource = new[]
            {
                "Weekly",
                "Monthly",
                "Quarterly",
                "Semiannual",
                "Annual",
                "Lifetime"
            };

            StatusComboBox.ItemsSource = new[]
            {
                "Active",
                "Canceled",
                "Suspended",
                "Lifetime"
            };
        }

        private void WireEvents()
        {
            SaveButton.Click += SaveButton_Click;

            BillingCycleComboBox.SelectionChanged +=
                (s, e) => UpdateRenewalControls();

            UpdateRenewalControls();
        }

        private void LoadSubscription()
        {
            NameTextBox.Text = Subscription.Name;

            CategoryComboBox.Text = Subscription.Category;

            CostTextBox.Text = Subscription.Cost.ToString("F2");

            BillingCycleComboBox.SelectedItem =
                Subscription.BillingCycle;

            RenewalDatePicker.SelectedDate =
                Subscription.NextRenewalDate;

            ReminderDaysTextBox.Text =
                Subscription.ReminderDays.ToString();

            AutoRenewCheckBox.IsChecked =
                Subscription.AutoRenew;

            PaymentMethodTextBox.Text =
                Subscription.PaymentMethod;

            WebsiteTextBox.Text = Subscription.Website;

            StatusComboBox.SelectedItem = Subscription.Status;

            NotesTextBox.Text = Subscription.Notes;
        }

        private void UpdateRenewalControls()
        {
            bool isLifetime =
                BillingCycleComboBox.SelectedItem as string
                == "Lifetime";

            RenewalDatePicker.IsEnabled = !isLifetime;

            ReminderDaysTextBox.IsEnabled = !isLifetime;

            AutoRenewCheckBox.IsEnabled = !isLifetime;
        }

        private void SaveButton_Click(
            object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowWarning("Enter a subscription name.");

                NameTextBox.Focus();

                return;
            }

            if (!decimal.TryParse(
                    CostTextBox.Text, out decimal cost)
                || cost < 0)
            {
                ShowWarning("Enter a valid subscription cost.");

                CostTextBox.Focus();

                return;
            }

            if (cost != Math.Round(cost, 2))
            {
                ShowWarning(
                    "Cost cannot contain more than two decimal places.");

                CostTextBox.Focus();

                return;
            }

            string? billingCycle =
                BillingCycleComboBox.SelectedItem as string;

            if (billingCycle == null)
            {
                ShowWarning("Select a billing cycle.");

                return;
            }

            bool isLifetime = billingCycle == "Lifetime";

            int reminderDays = 0;

            if (!isLifetime &&
                (!int.TryParse(ReminderDaysTextBox.Text,
                    out reminderDays) || reminderDays < 0))
            {
                ShowWarning("Enter a valid number of reminder days.");

                ReminderDaysTextBox.Focus();

                return;
            }

            string? status =
                StatusComboBox.SelectedItem as string;

            if (status == null)
            {
                ShowWarning("Select a subscription status.");

                return;
            }

            if (!isLifetime && status == "Lifetime")
            {
                ShowWarning(
                    "Lifetime status requires a lifetime billing cycle.");

                return;
            }

            // All validation passed.
            // Only now do we modify the subscription.

            Subscription.Name = name;

            Subscription.Category =
                CategoryComboBox.Text.Trim();

            Subscription.Cost = cost;

            Subscription.BillingCycle = billingCycle;

            Subscription.NextRenewalDate = isLifetime
                ? null
                : RenewalDatePicker.SelectedDate;

            Subscription.ReminderDays = reminderDays;

            Subscription.AutoRenew = !isLifetime &&
                AutoRenewCheckBox.IsChecked == true;

            Subscription.PaymentMethod =
                PaymentMethodTextBox.Text.Trim();

            Subscription.Website =
                WebsiteTextBox.Text.Trim();

            Subscription.Status = isLifetime
                ? "Lifetime"
                : status;

            Subscription.Notes =
                NotesTextBox.Text.Trim();

            DialogResult = true;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(
                this,
                message,
                "Subscription Tracker",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
