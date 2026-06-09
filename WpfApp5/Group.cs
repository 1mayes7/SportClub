namespace SportClub.Models
{
    ///Модель спортивной группы.
    public class Group
    {
        public int Id { get; set; }
        
        // Название группы
        public string Name { get; set; } = string.Empty;

        // ФИО тренера
        public string Trainer { get; set; } = string.Empty;

        // Расписание занятий
        public string Schedule { get; set; } = string.Empty;
    }
}