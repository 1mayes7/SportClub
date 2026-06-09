using SportClub.Models;
using SportClub.Services;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

/// Логика диалога добавления/редактирования члена клуба.
namespace SportClub
{
    public partial class MemberDialog : Window
    {
        // Редактируемый член (null – режим добавления)
        private Member? _editingMember;

        public MemberDialog(Member? member)
        {
            InitializeComponent();
            _editingMember = member;
           
            // Значения по умолчанию для новых записей
            BirthDatePicker.SelectedDate = DateTime.Today.AddYears(-30);
            StartDatePicker.SelectedDate = DateTime.Today;
            
            // Если редактируем – заполняем поля
            if (member != null)
            {
                FullNameBox.Text = member.FullName;
                BirthDatePicker.SelectedDate = member.BirthDate;
                PhoneBox.Text = member.Phone;
                StartDatePicker.SelectedDate = member.SubscriptionStart;
            }
            
            // Подписка на изменения для валидации
            FullNameBox.TextChanged += (s, e) => ValidateAll();
            PhoneBox.TextChanged += (s, e) => ValidateAll();
            BirthDatePicker.SelectedDateChanged += (s, e) => ValidateAll();
            StartDatePicker.SelectedDateChanged += (s, e) => ValidateAll();

            ValidateAll();
        }
       
        /// <summary>Общая валидация всех полей и управление кнопкой Сохранить.
        private void ValidateAll()
        {
            bool isValid = IsValidFullName() && IsValidBirthDate() && IsValidPhone() && IsValidStartDate();
            SaveButton.IsEnabled = isValid;

            HighlightField(FullNameBox, IsValidFullName());
            HighlightField(PhoneBox, IsValidPhone());
        }
        
        /// <summary>Подсветка границы текстового поля (зелёный – ок, красный – ошибка)
        private void HighlightField(TextBox field, bool isValid)
        {
            if (string.IsNullOrWhiteSpace(field.Text))
                field.BorderBrush = new SolidColorBrush(Colors.Gray);
            else
                field.BorderBrush = isValid ? new SolidColorBrush(Colors.Green) : new SolidColorBrush(Colors.Red);
        }
        
        //  Правила валидации
        private bool IsValidFullName()
        {
            string val = FullNameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(val) || val.Length < 5 || val.Length > 100)
                return false;
            return Regex.IsMatch(val, @"^[а-яА-ЯёЁa-zA-Z\s\-]+$");
        }

        private bool IsValidBirthDate()
        {
            if (BirthDatePicker.SelectedDate == null)
            {
                ErrorBlock.Text = "Укажите дату рождения";
                return false;
            }

            DateTime date = BirthDatePicker.SelectedDate.Value;
            if (date > DateTime.Today)
            {
                ErrorBlock.Text = "Дата рождения не может быть позже текущей даты";
                return false;
            }
           
            // Вычисление возраста
            int age = DateTime.Today.Year - date.Year;
            if (date.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 7 || age > 100)
            {
                ErrorBlock.Text = "Возраст должен быть от 7 до 100 лет";
                return false;
            }

            ErrorBlock.Text = "";
            return true;
        }

        private bool IsValidPhone()
        {
            string phone = PhoneBox.Text.Trim();
            string pattern = @"^(\+7|8)\d{10}$";
            bool isValid = Regex.IsMatch(phone, pattern);

            if (!isValid && !string.IsNullOrWhiteSpace(phone))
                ErrorBlock.Text = "Телефон должен быть в формате +7XXXXXXXXXX или 8XXXXXXXXXX";
            else if (isValid)
                ErrorBlock.Text = "";

            return isValid;
        }

        private bool IsValidStartDate()
        {
            if (StartDatePicker.SelectedDate == null)
                return false;

            DateTime minDate = new DateTime(2020, 1, 1);
            return StartDatePicker.SelectedDate.Value >= minDate;
        }
        
        ///Обработчик сохранения – создаёт или обновляет запись через DataService.
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!IsValidFullName() || !IsValidBirthDate() || !IsValidPhone() || !IsValidStartDate())
                {
                    MessageBox.Show("Проверьте правильность заполнения полей", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var member = new Member
                {
                    FullName = FullNameBox.Text.Trim(),
                    BirthDate = BirthDatePicker.SelectedDate!.Value,
                    Phone = PhoneBox.Text.Trim(),
                    SubscriptionStart = StartDatePicker.SelectedDate!.Value
                };

                if (_editingMember == null)
                    DataService.AddMember(member);
                else
                    DataService.UpdateMember(_editingMember, member);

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