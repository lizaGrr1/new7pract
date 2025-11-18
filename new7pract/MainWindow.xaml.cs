using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace new7pract
{
    public partial class MainWindow : Window
    {
        //Приватные поля для хранения коллекций людей
        private ObservableCollection<Guy> _guyList; //Коллекция парней
        private ObservableCollection<Girl> _girlList; //Коллекция девушек
        // Текущие объекты для работы, созданные из текстовых полей
        private Guy _currentGuy; //Текущий парень из полей ввода
        private Girl _currentGirl; //Текущая девушка из полей ввода

        public MainWindow()
        {
            InitializeComponent();
            //Создание пустых наблюдаемых коллекций
            _guyList = new ObservableCollection<Guy>();
            _girlList = new ObservableCollection<Girl>();

            //Настройка DataGrid для отображения данных
            ConfigureDataGrid(dgGuy, "Парни");
            ConfigureDataGrid(dgGirl, "Девушки");
        }

        // Автоматическая проверка и обновление данных
        private void ValidateAndUpdateData()
        {
            // Проверяем и обновляем данные парня из соответствующих текстовых полей
            if (ReadGuyFromTextBox(out Guy guy))
            {
                _currentGuy = guy;
            }
            else
            {
                _currentGuy = null;
            }

            // Проверяем и обновляем данные девушки
            if (ReadGirlFromTextBox(out Girl girl))
            {
                _currentGirl = girl;
            }
            else
            {
                _currentGirl = null;
            }
        }

        // Обработчики изменений текста - автоматически проверяем данные
        private void tbGuyFirstName_TextChanged(object sender, TextChangedEventArgs e)
        {
            AutoCapitalizeFirstLetter(sender as TextBox);
            ValidateAndUpdateData();
        }

        private void tbGuyLastName_TextChanged(object sender, TextChangedEventArgs e)
        {
            AutoCapitalizeFirstLetter(sender as TextBox);
            ValidateAndUpdateData();
        }

        private void tbGuyAge_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateAndUpdateData();
        }

        private void tbGirlFirstName_TextChanged(object sender, TextChangedEventArgs e)
        {
            AutoCapitalizeFirstLetter(sender as TextBox);
            ValidateAndUpdateData();
        }

        private void tbGirlLastName_TextChanged(object sender, TextChangedEventArgs e)
        {
            AutoCapitalizeFirstLetter(sender as TextBox);
            ValidateAndUpdateData();
        }

        private void tbGirlAge_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateAndUpdateData();
        }

        //Настройка DataGrid для отображения коллекции людей
        private void ConfigureDataGrid(DataGrid dataGrid, string title)
        {
            dataGrid.AutoGenerateColumns = false; //Отключаем автоматическое создание колонок
            dataGrid.ItemsSource = dataGrid == dgGuy ? _guyList : _girlList; //Устанавливаем источник данных в зависимости от типа DataGrid

            // Добавляем колонку с номерами строк, начиная с 1
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "№",
                Width = 40,
                Binding = new System.Windows.Data.Binding(".")
                {
                    Converter = new RowNumberConverter(),
                    ConverterParameter = dataGrid
                },
                IsReadOnly = true
            });

            // Добавляем остальные колонки
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Имя",
                Binding = new System.Windows.Data.Binding("FirstName"),
                Width = 100
            });

            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Фамилия",
                Binding = new System.Windows.Data.Binding("LastName"),
                Width = 120
            });

            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Возраст",
                Binding = new System.Windows.Data.Binding("Age"),
                Width = 60
            });
        }

        // Конвертер для номеров строк
        public class RowNumberConverter : System.Windows.Data.IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                DataGrid dataGrid = parameter as DataGrid;
                if (dataGrid != null)
                {
                    int index = dataGrid.Items.IndexOf(value);
                    return (index + 1).ToString(); // Начинаем с 1 вместо 0
                }
                return "0";
            }

            public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        //Валидация чисел для возраста
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        //Автоматическое преобразование первой буквы в заглавную
        private void AutoCapitalizeFirstLetter(TextBox textBox)
        {
            if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
            {
                int cursorPosition = textBox.SelectionStart;

                if (cursorPosition == 1) //Только когда введен первый символ
                {
                    textBox.Text = char.ToUpper(textBox.Text[0]) +
                                  (textBox.Text.Length > 1 ? textBox.Text.Substring(1) : "");
                    textBox.SelectionStart = cursorPosition;
                }
            }
        }

        //Чтение параметров парня из TextBox
        private bool ReadGuyFromTextBox(out Guy guy)
        {
            string firstName = tbGuyFirstName.Text.Trim();
            string lastName = tbGuyLastName.Text.Trim();
            string ageText = tbGuyAge.Text.Trim();

            if (!string.IsNullOrEmpty(firstName) && firstName.All(char.IsLetter) &&
                !string.IsNullOrEmpty(lastName) && lastName.All(char.IsLetter) &&
                int.TryParse(ageText, out int age) && age > 0 && age < 99)
            {
                guy = new Guy(firstName, lastName, age);
                return true;
            }

            guy = null;
            return false;
        }

        //Чтение параметров девушки из TextBox
        private bool ReadGirlFromTextBox(out Girl girl)
        {
            string firstName = tbGirlFirstName.Text.Trim();
            string lastName = tbGirlLastName.Text.Trim();
            string ageText = tbGirlAge.Text.Trim();

            if (!string.IsNullOrEmpty(firstName) && firstName.All(char.IsLetter) &&
                !string.IsNullOrEmpty(lastName) && lastName.All(char.IsLetter) &&
                int.TryParse(ageText, out int age) && age > 0 && age < 99)
            {
                girl = new Girl(firstName, lastName, age);
                return true;
            }

            girl = null;
            return false;
        }

        //Добавление парня в коллекцию
        private void btnAddGuy_Click(object sender, RoutedEventArgs e)
        {
            if (_currentGuy != null)
            {
                _guyList.Add(_currentGuy);
                MessageBox.Show($"Парень {_currentGuy.FirstName} {_currentGuy.LastName} добавлен в список!");
            }
            else
            {
                MessageBox.Show("Проверьте данные парня! Имя и фамилия должны содержать только буквы, возраст - число от 1 до 99.");
            }
        }

        //Добавление девушки в коллекцию
        private void btnAddGirl_Click(object sender, RoutedEventArgs e)
        {
            if (_currentGirl != null)
            {
                _girlList.Add(_currentGirl);
                MessageBox.Show($"Девушка {_currentGirl.FirstName} {_currentGirl.LastName} добавлена в список!");
            }
            else
            {
                MessageBox.Show("Проверьте данные девушки! Имя и фамилия должны содержать только буквы, возраст - число от 1 до 99.");
            }
        }

        //Клонирование парня
        private void btnCloneGuy_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(tbCloneGuy.Text, out int index) && index >= 1 && index <= _guyList.Count)
            {
                Guy original = _guyList[index - 1];
                Guy clone = (Guy)original.Clone();
                clone = new Guy(clone.FirstName + " (клон)", clone.LastName, clone.Age);
                _guyList.Add(clone);
                MessageBox.Show($"Парень {clone.FirstName} {clone.LastName} клонирован из строки {index}!");
            }
            else
            {
                MessageBox.Show($"Укажите корректный номер строки для клонирования парня (от 1 до {_guyList.Count})!");
            }
        }

        //Клонирование девушки
        private void btnCloneGirl_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(tbCloneGirl.Text, out int index) && index >= 1 && index <= _girlList.Count)
            {
                Girl original = _girlList[index - 1];
                Girl clone = (Girl)original.Clone();
                clone = new Girl(clone.FirstName + " (клон)", clone.LastName, clone.Age);
                _girlList.Add(clone);
                MessageBox.Show($"Девушка {clone.FirstName} {clone.LastName} клонирована из строки {index}!");
            }
            else
            {
                MessageBox.Show($"Укажите корректный номер строки для клонирования девушки (от 1 до {_girlList.Count})!");
            }
        }

        //Сравнение от лица парня
        private void btnCompareBoy_Click(object sender, RoutedEventArgs e)
        {
            if (_currentGuy != null && _currentGirl != null)
            {
                string reaction = _currentGuy.ReactTo(_currentGirl);
                MessageBox.Show(reaction, "Реакция парня");
            }
            else
            {
                MessageBox.Show("Заполните корректно данные парня и девушки для сравнения!");
            }
        }

        //Сравнение от лица девушки
        private void btnCompareGirl_Click(object sender, RoutedEventArgs e)
        {
            if (_currentGuy != null && _currentGirl != null)
            {
                string reaction = _currentGirl.ReactTo(_currentGuy);
                MessageBox.Show(reaction, "Реакция девушки");
            }
            else
            {
                MessageBox.Show("Заполните корректно данные парня и девушки для сравнения!");
            }
        }

        //Очистка всех данных
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbGuyFirstName.Clear();
            tbGuyLastName.Clear();
            tbGuyAge.Clear();
            tbGirlFirstName.Clear();
            tbGirlLastName.Clear();
            tbGirlAge.Clear();
            tbCloneGuy.Clear();
            tbCloneGirl.Clear();

            _guyList.Clear();
            _girlList.Clear();
            _currentGuy = null;
            _currentGirl = null;
        }
        //Меню. Действия программы
        private void miActions_Click(object sender, RoutedEventArgs e)
        {

        }


        //Информация о программе
        private void miInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №7. \r\nСоздать интерфейс - человек. Создать классы – девушка и парень. Классы должны включать конструкторы, функцию для формирования строки информации о человеке. Определить функцию реакции человека на вновь увиденного другого человека. Сравнение производить по фамилии. \r\nРаботу выполнила Герасева Елизавета Викторовна.", "Информация");
        }

        //Выход из программы
        private void miExit_Click(object sender, RoutedEventArgs e)
        {
            string[] messages = {
        "Братан, ты точно хочешь выйти? ಥ_ಥ",
        "Точно-точно? 😭",
        "Ну ладно... Последний шанс остаться.... Ты уходишь?😿"
    };

            foreach (string message in messages)
            {
                MessageBoxResult result = MessageBox.Show(
                    message,
                    "Выход",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return; // Не выходим
                }
            }

            this.Close();
        }

        
    }
}