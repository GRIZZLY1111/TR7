using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace TRPO7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Doctor CurrentDoctor { get; set; }
        public Doctor ReadDoctor { get; set; }
        public Doctor PasswordDoctor { get; set; }
        public Doctor LoginDoctor { get; set; }
        public Pacient LoginPacient { get; set; }
        public Pacient AddPacient { get; set; }
        public Pacient IzmeneniePacient { get; set; }
        public Kolvo Kolvo { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            CurrentDoctor = new Doctor();
            ReadDoctor = new Doctor();
            PasswordDoctor = new Doctor();
            LoginDoctor = new Doctor();
            LoginPacient = new Pacient();
            AddPacient = new Pacient();
            IzmeneniePacient = new Pacient();
            Kolvo = new Kolvo();
            DataContext = this;
            UpdateCounts();
        }

        bool t=false;

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReadDoctor.LastName) ||
                string.IsNullOrWhiteSpace(ReadDoctor.Name) ||
                string.IsNullOrWhiteSpace(ReadDoctor.MiddleName) ||
                string.IsNullOrWhiteSpace(ReadDoctor.Specialisation) ||
                string.IsNullOrWhiteSpace(ReadDoctor.Password) ||
                string.IsNullOrWhiteSpace(PasswordDoctor.Password))
            {
                MessageBox.Show("Все поля обязательны для заполнения!");
                return;
            }
            if (ReadDoctor.Password != PasswordDoctor.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            ReadDoctor.ID = GenerateUniqueDoctorId();
            var jsonString = JsonSerializer.Serialize(ReadDoctor);
            File.WriteAllText($"D_{ReadDoctor.ID}.txt", jsonString);
            MessageBox.Show($"Регистрация успешна!\nВаш ID: {ReadDoctor.ID}");
            UpdateCounts();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var id = LoginDoctor.ID;
            var passwordBox = LoginDoctor.Password;
            if (id==0 || string.IsNullOrWhiteSpace(passwordBox))
            {
                MessageBox.Show("Введите ID и пароль!");
                return;
            }
            string filePath = $"D_{id}.txt";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Пользователь с таким ID не найден!");
                return;
            }
            try
            {
                var json = File.ReadAllText(filePath);
                var doctor = JsonSerializer.Deserialize<Doctor>(json);
                if (doctor.Password != passwordBox)
                {
                    MessageBox.Show("Неверный пароль!");
                    return;
                }
                CurrentDoctor.ID = doctor.ID;
                CurrentDoctor.LastName = doctor.LastName;
                CurrentDoctor.Name = doctor.Name;
                CurrentDoctor.MiddleName = doctor.MiddleName;
                CurrentDoctor.Specialisation = doctor.Specialisation;
                CurrentDoctor.Password = doctor.Password;
                t = true;
                MessageBox.Show("Успешный вход!");
                UpdateCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Ошибка! Вы не вошли в свой аккаунт! Для использования этой функции вы должны быть зарегистрированы");
                return;
            }
            if (LoginPacient.ID == 0)
            {
                MessageBox.Show("Введите ID");
                return;
            }
            string filePath = $"P_{LoginPacient.ID}.txt";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Пациент с таким ID не найден!");
                return;
            }
            var json = File.ReadAllText(filePath);
            var pacient = JsonSerializer.Deserialize<Pacient>(json);
            IzmeneniePacient.ID = pacient.ID;
            IzmeneniePacient.LastName = pacient.LastName;
            IzmeneniePacient.Name = pacient.Name;
            IzmeneniePacient.MiddleName = pacient.MiddleName;
            IzmeneniePacient.Birthday = pacient.Birthday;
            IzmeneniePacient.Diagnosis = pacient.Diagnosis;
            IzmeneniePacient.Recomendations = pacient.Recomendations;
            MessageBox.Show("Пациент найден!");
        }

        private void SbrosButton_Click(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Ошибка! Вы не вошли в свой аккаунт! Для использования этой функции вы должны быть зарегистрированы");
                return;
            }
            string filePath = $"P_{IzmeneniePacient.ID}.txt";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Сброс не может быть произведен пациент не найден");
                return;
            }
            var json = File.ReadAllText(filePath);
            var pacient = JsonSerializer.Deserialize<Pacient>(json);
            IzmeneniePacient.LastName = pacient.LastName;
            IzmeneniePacient.Name = pacient.Name;
            IzmeneniePacient.MiddleName = pacient.MiddleName;
            IzmeneniePacient.Birthday = pacient.Birthday;
            IzmeneniePacient.Diagnosis = pacient.Diagnosis;
            IzmeneniePacient.Recomendations = pacient.Recomendations;
            MessageBox.Show("Все не сохранененные изменения успешно сброшены");
        }

        private void AddPacientButton_Click(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Ошибка! Вы не вошли в свой аккаунт! Для использования этой функции вы должны быть зарегистрированы");
                return;
            }
            if (string.IsNullOrWhiteSpace(AddPacient.LastName) ||
                string.IsNullOrWhiteSpace(AddPacient.Name) ||
                string.IsNullOrWhiteSpace(AddPacient.MiddleName) ||
                string.IsNullOrWhiteSpace(AddPacient.Diagnosis) ||
                string.IsNullOrWhiteSpace(AddPacient.Recomendations))
            {
                MessageBox.Show("Все поля обязательны для заполнения!");
                return;
            }
            AddPacient.ID = GenerateUniquePacientId();
            MessageBox.Show($"{AddPacient.Birthday}");
            var jsonString = JsonSerializer.Serialize(AddPacient);
            File.WriteAllText($"P_{AddPacient.ID}.txt", jsonString);
            MessageBox.Show($"Добавление успешно завершено!\nID пациента: {AddPacient.ID}");
        }

        private void IzmeneniePacientButton_Click(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Ошибка! Вы не вошли в свой аккаунт! Для использования этой функции вы должны быть зарегистрированы");
                return;
            }
            if (string.IsNullOrWhiteSpace(IzmeneniePacient.LastName) ||
                string.IsNullOrWhiteSpace(IzmeneniePacient.Name) ||
                string.IsNullOrWhiteSpace(IzmeneniePacient.MiddleName) ||
                string.IsNullOrWhiteSpace(IzmeneniePacient.Diagnosis) ||
                string.IsNullOrWhiteSpace(IzmeneniePacient.Recomendations))
            {
                MessageBox.Show("Все поля обязательны для заполнения!");
                return;
            }
            var jsonString = JsonSerializer.Serialize(IzmeneniePacient);
            File.WriteAllText($"P_{IzmeneniePacient.ID}.txt", jsonString);
            MessageBox.Show($"Изменение успешно завершено!");
        }

        private int GenerateUniqueDoctorId()
        {
            Random rnd = new Random();
            int id;
            do
            {
                id = rnd.Next(10000, 99999);
            } while (File.Exists($"D_{id}.txt"));
            return id;
        }

        private int GenerateUniquePacientId()
        {
            Random rnd = new Random();
            int id;
            do
            {
                id = rnd.Next(1000000, 9999999);
            } while (File.Exists($"P_{id}.txt"));
            return id;
        }

        private void UpdateCounts()
        {
            Kolvo.KolvoUser = Directory.GetFiles(".", "D_*.txt").Length;
            Kolvo.KolvoPacient = Directory.GetFiles(".", "P_*.txt").Length;
        }
    }
}