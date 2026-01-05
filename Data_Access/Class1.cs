using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access.Entities;


namespace Data_Access
{
    public class DataBase<ClassType> where ClassType: class
    {
        private List<ClassType> items = new List<ClassType>();

        public void Add(ClassType item)
        {
            items.Add(item);

        }
        public List<ClassType> GetAll()
        {
            return items;
        }
        public void update(ClassType item,int index)
        {
            items[index] = item;
        }
        public void DeleteUnavailable(int index)
        {
            items.RemoveAt(index);
        }
        public ClassType GetItemByIndex(int index)
        {
            return items[index];
        }

        
    }
}
