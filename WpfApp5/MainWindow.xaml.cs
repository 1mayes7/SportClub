using System;
using System.Windows;
using SportClub.Models;
using SportClub.Services;

namespace SportClub
{
    ///Главное окно приложения (списки членов и групп)
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                MembersGrid.ItemsSource = DataService.Members;
                GroupsGrid.ItemsSource = DataService.Groups;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Члены клуба
        private void AddMemberBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new MemberDialog(null);
                if (dialog.ShowDialog() == true)
                    RefreshMemberBtn_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditMemberBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = MembersGrid.SelectedItem as Member;
                if (selected == null)
                {
                    MessageBox.Show("Выберите запись для редактирования", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new MemberDialog(selected);
                if (dialog.ShowDialog() == true)
                    RefreshMemberBtn_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteMemberBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = MembersGrid.SelectedItem as Member;
                if (selected == null)
                {
                    MessageBox.Show("Выберите запись для удаления", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить запись о {selected.FullName}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    DataService.DeleteMember(selected);
                    RefreshMemberBtn_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshMemberBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MembersGrid.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MembersGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            EditMemberBtn_Click(null, null);
        }

        // Группы
        private void AddGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new GroupDialog(null);
                if (dialog.ShowDialog() == true)
                    RefreshGroupBtn_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = GroupsGrid.SelectedItem as Group;
                if (selected == null)
                {
                    MessageBox.Show("Выберите группу для редактирования", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new GroupDialog(selected);
                if (dialog.ShowDialog() == true)
                    RefreshGroupBtn_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = GroupsGrid.SelectedItem as Group;
                if (selected == null)
                {
                    MessageBox.Show("Выберите группу для удаления", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить группу {selected.Name}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    DataService.DeleteGroup(selected);
                    RefreshGroupBtn_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GroupsGrid.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GroupsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            EditGroupBtn_Click(null, null);
        }
    }
}