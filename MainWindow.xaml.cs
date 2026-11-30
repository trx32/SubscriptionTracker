// SubscriptionTracker
// Copyright (c) 2026 Tony Celsi
// SPDX-License-Identifier: GPL-3.0-only
//
// Original Author: Tony Celsi
// Author attribution requirements: See README.md.
using System;
using SubscriptionTracker.Data;
using SubscriptionTracker.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SubscriptionTracker.Dialogs;

namespace SubscriptionTracker
{
    public partial class MainWindow : Window
    {
        private readonly SubscriptionRepository _repository;

        private List<Subscription> _subscriptions = new();

        public MainWindow()
        {
            InitializeComponent();

            _repository = new SubscriptionRepository();

            WireEvents();

            LoadSubscriptions();
        }

        private void WireEvents()
        {
            NewButton.Click += NewButton_Click;
            EditButton.Click += EditButton_Click;
            DeleteButton.Click += DeleteButton_Click;
            RenewButton.Click += RenewButton_Click;
            RefreshButton.Click += RefreshButton_Click;

            SubscriptionsGrid.SelectionChanged +=
                (s, e) => UpdateButtonStates();

            SubscriptionsGrid.MouseDoubleClick += (s, e) =>
            {
                if (SelectedSubscription != null)
                    EditButton_Click(s, e);
            };
        }

        private Subscription? SelectedSubscription =>
            SubscriptionsGrid.SelectedItem as Subscription;

        private void LoadSubscriptions()
        {
            _subscriptions = _repository.GetAll();

            SubscriptionsGrid.ItemsSource = _subscriptions;

            UpdateSummary();
            UpdateButtonStates();

            StatusText.Text =
                $"{_subscriptions.Count} subscriptions loaded.";
        }

        private void UpdateSummary()
        {
            MonthlyCostText.Text =
                _subscriptions.Sum(s => s.MonthlyCost)
                    .ToString("C2");

            AnnualCostText.Text =
                _subscriptions.Sum(s => s.AnnualCost)
                    .ToString("C2");

            ActiveCountText.Text =
                _subscriptions.Count(s => s.Status == "Active")
                    .ToString();

            RenewalCountText.Text =
                _subscriptions.Count(s => s.RenewalDue)
                    .ToString();
        }

        private void UpdateButtonStates()
        {
            var selected = SelectedSubscription;

            EditButton.IsEnabled = selected != null;

            DeleteButton.IsEnabled = selected != null;

            RenewButton.IsEnabled =
                selected != null &&
                selected.Status == "Active" &&
                selected.NextRenewalDate.HasValue &&
                selected.BillingCycle != "Lifetime";
        }

        private void NewButton_Click(
    object sender, RoutedEventArgs e)
        {
            var dialog = new SubscriptionDialog
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                _repository.Add(dialog.Subscription);

                LoadSubscriptions();

                StatusText.Text =
                    $"Added: {dialog.Subscription.Name}";
            }
        }

        private void EditButton_Click(
      object sender, RoutedEventArgs e)
        {
            var selected = SelectedSubscription;

            if (selected == null)
                return;

            var dialog = new SubscriptionDialog(selected)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                _repository.Update(dialog.Subscription);

                LoadSubscriptions();

                StatusText.Text =
                    $"Updated: {dialog.Subscription.Name}";
            }
        }

        private void DeleteButton_Click(
            object sender, RoutedEventArgs e)
        {
            var selected = SelectedSubscription;

            if (selected == null)
                return;

            var result = MessageBox.Show(
                $"Delete subscription '{selected.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            _repository.Delete(selected.Id);

            LoadSubscriptions();
        }



        private void RenewButton_Click(
            object sender, RoutedEventArgs e)
        {
            var selected = SelectedSubscription;

            if (selected == null)
                return;

            DateTime? nextDate =
                selected.CalculateNextRenewalDate();

            if (!nextDate.HasValue)
                return;

            var result = MessageBox.Show(
                this,
                $"Mark '{selected.Name}' as renewed?\n\n" +
                $"Renewal cost: {selected.Cost:C2}\n\n" +
                $"Current renewal: {selected.NextRenewalDate:MM/dd/yyyy}\n" +
                $"Next renewal: {nextDate:MM/dd/yyyy}",
                "Confirm Renewal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            selected.NextRenewalDate = nextDate;

            _repository.Update(selected);

            LoadSubscriptions();

            StatusText.Text =
                $"{selected.Name} renewed. " +
                $"Next renewal: {nextDate:MM/dd/yyyy}";
        }



        private void RefreshButton_Click(
    object sender, RoutedEventArgs e)
        {
            LoadSubscriptions();
        }
    }
}
