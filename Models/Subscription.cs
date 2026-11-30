// SubscriptionTracker
// Copyright (c) 2026 Tony Celsi
// SPDX-License-Identifier: GPL-3.0-only
//
// Original Author: Tony Celsi
// Author attribution requirements: See README.md.
using System;

namespace SubscriptionTracker.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Cost { get; set; }

        public string BillingCycle { get; set; } = "Monthly";

        public DateTime? NextRenewalDate { get; set; }

        public int ReminderDays { get; set; } = 30;

        public bool AutoRenew { get; set; } = true;

        public string PaymentMethod { get; set; } = string.Empty;

        public string Website { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";

        public string Notes { get; set; } = string.Empty;

        // Calculated properties

        public int? DaysUntilRenewal =>
            NextRenewalDate.HasValue
                ? (NextRenewalDate.Value.Date - DateTime.Today).Days
                : null;

        public decimal AnnualCost =>
            Status != "Active" ? 0m :
            BillingCycle switch
            {
                "Weekly" => Cost * 52,
                "Monthly" => Cost * 12,
                "Quarterly" => Cost * 4,
                "Semiannual" => Cost * 2,
                "Annual" => Cost,
                "Lifetime" => 0m,
                _ => 0m
            };

        public decimal MonthlyCost => AnnualCost / 12m;

        public bool RenewalDue =>
            Status == "Active" &&
            DaysUntilRenewal.HasValue &&
            DaysUntilRenewal.Value <= ReminderDays;


        public DateTime? CalculateNextRenewalDate()
        {
            if (!NextRenewalDate.HasValue)
                return null;

            DateTime current = NextRenewalDate.Value.Date;

            return BillingCycle switch
            {
                "Weekly" => current.AddDays(7),
                "Monthly" => current.AddMonths(1),
                "Quarterly" => current.AddMonths(3),
                "Semiannual" => current.AddMonths(6),
                "Annual" => current.AddYears(1),
                _ => null
            };
        }

    }

}
