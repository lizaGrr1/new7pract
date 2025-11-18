using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace new7pract
{
    //Класс Девушка с базовыми характеристиками
    public class Girl : IComparable, ICloneable
    {
        //Свойства только для чтения
        public string FirstName { get; }
        public string LastName { get; }
        public int Age { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="firstName">Имя</param>
        /// <param name="lastName">Фамилия</param>
        /// <param name="age">Возраст</param>
        public Girl(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        /// <summary>
        /// Реализация метода Clone, который создает 
        /// новый объект Girl с такими же свойствами
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            return new Girl(FirstName, LastName, Age);
        }

        /// <summary>
        /// Метод реакции девушки на другого человека
        /// </summary>
        /// <param name="otherPerson">Другой человек</param>
        /// <returns></returns>
        public string ReactTo(IComparable otherPerson)
        {
            //Сравнение фамилий в алфавитном порядке при помощи метода String.Compare()
            int comparison = string.Compare(LastName, otherPerson.LastName, StringComparison.OrdinalIgnoreCase);

            if (comparison == 0) //Фамилии одинаковые
            {
                return $"{FirstName}: 'Ого! У нас одинаковая фамилия {LastName}! Приятно познакомиться!'";
            }
            else if (comparison < 0) //Фамилия девушки раньше
            {
                return $"{FirstName}: 'Здравствуйте! Моя фамилия {LastName} идет перед вашей {otherPerson.LastName}'";
            }
            else //Фамилия девушки позже
            {
                return $"{FirstName}: 'Привет! Моя фамилия {LastName} идет после вашей {otherPerson.LastName}'";
            }
        }

        /// <summary>
        /// Переопределение метода ToString
        /// для лучшего строкового представления объекта
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{FirstName} {LastName}, {Age} лет";
        }
    }

    //Класс Парень с базовыми характеристиками
    public class Guy : IComparable, ICloneable
    {
        //Свойства только для чтения
        public string FirstName { get; }
        public string LastName { get; }
        public int Age { get; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="firstName">Имя</param>
        /// <param name="lastName">Фамилия</param>
        /// <param name="age">Возраст</param>
        public Guy(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        /// <summary>
        /// Реализация метода Clone из интерфейса ICloneable
        /// Создает новый объект Guy с такими же свойствами
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            return new Guy(FirstName, LastName, Age);
        }

        /// <summary>
        /// Метод реакции парня на другого человека
        /// Сравнивает фамилии и возвращает соответствующую реакцию
        /// </summary>
        /// <param name="otherPerson">Другой человек</param>
        /// <returns></returns>
        public string ReactTo(IComparable otherPerson)
        {
            int comparison = string.Compare(LastName, otherPerson.LastName, StringComparison.OrdinalIgnoreCase);

            if (comparison == 0)
            {
                return $"{FirstName}: 'Эй! У нас одинаковая фамилия {LastName}! Круто!'";
            }
            else if (comparison < 0)
            {
                return $"{FirstName}: 'Привет! {LastName} перед {otherPerson.LastName}. Меня первым спросят на паре!'";
            }
            else
            {
                return $"{FirstName}: 'Привет! {LastName} после {otherPerson.LastName}. У меня есть время подготовиться к ответу!'";
            }
        }

        /// <summary>
        ///  Переопределение метода ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{FirstName} {LastName}, {Age} лет";
        }
    }
}
