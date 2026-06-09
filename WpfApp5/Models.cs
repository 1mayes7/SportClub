using System;

namespace SportClub.Models
{
    /// Модель члена клуба.
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; } = string.Empty;
        public DateTime SubscriptionStart { get; set; }
        
        ///Автоматическое вычисление даты окончания абонемента (+365 дней).
        public DateTime SubscriptionEnd => SubscriptionStart.AddDays(365);
    }
}