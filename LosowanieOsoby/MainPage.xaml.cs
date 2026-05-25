using LosowanieOsoby.Models;
using LosowanieOsoby.Services;
using System.Collections.ObjectModel;

namespace LosowanieOsoby
{
    public partial class MainPage : ContentPage
    {
        ObservableCollection<Student> students = new();
        FileService fileService = new();
        Random random = new();

        string currentClass = "";
        Student lastSelected = null;

        public MainPage()
        {
            InitializeComponent();
            StudentsList.ItemsSource = students;

            NumberPicker.SelectedIndex = 0;
            LetterPicker.SelectedIndex = 0;
        }

        void SelectClass(object sender, EventArgs e)
        {
            if (NumberPicker.SelectedItem == null ||
                LetterPicker.SelectedItem == null)
                return;

            currentClass = NumberPicker.SelectedItem + LetterPicker.SelectedItem.ToString();

            LoadClassData();
        }

        void LoadClass(object sender, EventArgs e)
        {
            LoadClassData();
        }

        void LoadClassData()
        {
            students.Clear();

            var loaded = fileService.LoadClass(currentClass);

            foreach (var s in loaded)
                students.Add(s);
        }

        void SaveClass(object sender, EventArgs e)
        {
            fileService.SaveClass(currentClass, students.ToList());
        }

        void AddStudent(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StudentEntry.Text))
                return;

            students.Add(new Student(StudentEntry.Text));
            StudentEntry.Text = "";
        }

        void DeleteStudent(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            students.Remove((Student)btn.CommandParameter);
        }

        void RefreshList()
        {
            StudentsList.ItemsSource = null;
            StudentsList.ItemsSource = students;
        }

        void DrawStudent(object sender, EventArgs e)
        {
            var available = students
                .Where(s => s.IsPresent && (s.lastSelected == 0))
                .ToList();

            if (available.Count == 0)
            {
                ResultLabel.Text = "Brak uczniów!";
                return;
            }

            var shuffled = available.OrderBy(x => random.Next()).ToList();

            var selected = shuffled.First();

            foreach (var s in students)
            {
                if (s.lastSelected == 1)
                {
                    s.lastSelected++;
                }else if(s.lastSelected == 2)
                {
                    s.lastSelected = 0;
                }
            }

            selected.lastSelected++;
            selected.AnswerCount++;
            

            ResultLabel.Text = selected.Name;

            lastSelected = selected;

            RefreshList();
        }

        void ResetStudents(object sender, EventArgs e)
        {
            foreach (var s in students)
            {
                s.lastSelected = 0;
                s.AnswerCount = 0;
            }

            ResultLabel.Text = "Reset OK";
            RefreshList();
        }
    }
}