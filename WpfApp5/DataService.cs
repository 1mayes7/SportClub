using System.Collections.ObjectModel;
using SportClub.Models;

namespace SportClub.Services
{

    /// Статический сервис для хранения и управления данными.
    public static class DataService
    {
        public static ObservableCollection<Member> Members { get; set; } = new();
        public static ObservableCollection<Group> Groups { get; set; } = new();

        private static int _nextMemberId = 1;
        private static int _nextGroupId = 1;

        static DataService()
        {
            // Тестовые данные
            var testMember = new Member
            {
                FullName = "Пивас Пиванов Пиванович",
                BirthDate = new DateTime(1967, 5, 15),
                Phone = "+79001234567",
                SubscriptionStart = new DateTime(2024, 1, 15)
            };
            AddMember(testMember);

            var testGroup = new Group
            {
                Name = "Пивобол",
                Trainer = "Петров А.С.",
                Schedule = "Пн/Ср/Пт 18:00-20:00"
            };
            AddGroup(testGroup);
        }

        // CRUD для Members
        public static void AddMember(Member m)
        {
            m.Id = _nextMemberId++;
            Members.Add(m);
        }

        public static void UpdateMember(Member old, Member updated)
        {
            old.FullName = updated.FullName;
            old.BirthDate = updated.BirthDate;
            old.Phone = updated.Phone;
            old.SubscriptionStart = updated.SubscriptionStart;
        }

        public static void DeleteMember(Member m) => Members.Remove(m);

        // CRUD для Groups
        public static void AddGroup(Group g)
        {
            g.Id = _nextGroupId++;
            Groups.Add(g);
        }

        public static void UpdateGroup(Group old, Group updated)
        {
            old.Name = updated.Name;
            old.Trainer = updated.Trainer;
            old.Schedule = updated.Schedule;
        }

        public static void DeleteGroup(Group g) => Groups.Remove(g);
    }
}