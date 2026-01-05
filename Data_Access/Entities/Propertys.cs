using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Entities
{
    public class Property : Base
    {

        public string Title { get; private set; }
        public string Description { get; private set; }
        public PropertyType P_T { get; private set; }
        public double Price { get; private set; }
        public bool IsAvailable { get; private set; }
        public bool IsForRent { get; private set; }

        public static int counter = 0;

        public Property(string title, string description, PropertyType p_T, double price, bool isAvailable, bool isForRent)
        {
            Id = counter++;
            Title = title;
            Description = description;
            P_T = p_T;
            Price = price;
            IsAvailable = isAvailable;
            IsForRent = isForRent;
        }
        public Property(int id,string title, string description, PropertyType p_T, double price, bool isAvailable, bool isForRent)
        {
            Id = id;
            Title = title;
            Description = description;
            P_T = p_T;
            Price = price;
            IsAvailable = isAvailable;
            IsForRent = isForRent;
        }
    }
}
