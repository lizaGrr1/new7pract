using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace new7pract
{
    public interface IComparable
    {
        //Сврйства, обязательные для реализации
        string FirstName { get; }
        string LastName { get; }
        int Age { get; }

        //Метод для реакции на другого человека
        string ReactTo(IComparable otherPerson);
    }
}
