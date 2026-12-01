using SubscriptionTracker.ConsoleApp.Domain.Enums;

namespace SubscriptionTracker.ConsoleApp.Domain.SubscriptionManagement
{
    public abstract class Subscription
    {
        public Subscription(int id, SubscriptionType subscriptionType, DateOnly startDate, Price price) 
        {
            Id = id;
            SubscriptionType = subscriptionType;
            StartDate = startDate;
            Price = price;
        }

        public int Id { get; set; }
        public SubscriptionType SubscriptionType { get; set; }
        public DateOnly StartDate { get; set; }
        public Price Price { get; set; }
        public abstract string PlanName { get; }
        public abstract int BillingPeriodInMonths { get; }

        public abstract decimal CalculateCost();

        public DateOnly CalculateNextBillingDate(DateOnly today)
        {
            
            int counter = 0;
            DateOnly billingDate = StartDate.AddMonths(counter * BillingPeriodInMonths);

            while (billingDate < today)
            {
                counter++;
                billingDate = StartDate.AddMonths(counter * BillingPeriodInMonths);
            }

            return billingDate;
        }

        public PaymentStatus GetPaymentStatusForMonth(DateOnly firstDayOfMonth, DateOnly today)
        {
            var billingDate = CalculateNextBillingDate(firstDayOfMonth);
            PaymentStatus status;

            if (firstDayOfMonth.Month != billingDate.Month || firstDayOfMonth.Year != billingDate.Year)
            {
                status = PaymentStatus.None;
            }
            else if (billingDate <= today)
            {
                status = PaymentStatus.Paid;
            }
            else
            {
                status = PaymentStatus.Pending;
            }

            return status;
        }

        public override string ToString()
        {
            return $"{Id}, Name: {SubscriptionType.Name}, Plan: {PlanName}, Start Date: {StartDate}, Price: {Price.SubscriptionPrice} {Price.Currency}";
        }
    }
}
