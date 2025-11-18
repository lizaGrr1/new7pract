using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace new7pract
{
    //Интерфейс ICloneable определяет метод для создания нового объекта,
    //являющегося копией текущего экземпляра
    public interface ICloneable
        {
            //Создает новый объект, который является копией текущего экземпляра
            object Clone();
        }
    
}
