using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.DL
{
    internal interface ICRUD<T>
    {
        void Add(T entity);   
        void Update(T entity); 
        void Delete(int id);
    }
}
