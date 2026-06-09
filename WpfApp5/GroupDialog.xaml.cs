using System;
using System.Windows;
using SportClub.Models;
using SportClub.Services;

namespace SportClub
{
    ///Логика диалога добавления/редактирования группы.
    public partial class GroupDialog : Window
    {
        private Group? _editingGroup;

        public GroupDialog(Group? group)
        {
            InitializeComponent();
            _editingGroup = group;

            if (group != null)
            {
                NameBox.Text = group.Name;
                TrainerBox.Text = group.Trainer;
                ScheduleBox.Text = group.Schedule;
            }

            // Валидация при изменении текста
            NameBox.TextChanged += (s, e) => ValidateFields();
            TrainerBox.TextChanged += (s, e) => ValidateFields();
            ScheduleBox.TextChanged += (s, e) => ValidateFields();

            ValidateFields();
        }

        ///Проверка, что все поля заполнены.
        private void ValidateFields()
        {
            bool isValid = !string.IsNullOrWhiteSpace(NameBox.Text) &&
                          !string.IsNullOrWhiteSpace(TrainerBox.Text) &&
                          !string.IsNullOrWhiteSpace(ScheduleBox.Text);
            SaveButton.IsEnabled = isValid;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!SaveButton.IsEnabled)
                {
                    MessageBox.Show("Все поля обязательны для заполнения", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var group = new Group
                {
                    Name = NameBox.Text.Trim(),
                    Trainer = TrainerBox.Text.Trim(),
                    Schedule = ScheduleBox.Text.Trim()
                };

                if (_editingGroup == null)
                    DataService.AddGroup(group);
                else
                    DataService.UpdateGroup(_editingGroup, group);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}