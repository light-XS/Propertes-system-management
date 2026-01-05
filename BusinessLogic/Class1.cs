using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Data_Access;
using Data_Access.Entities;


namespace BusinessLogic
{
    public class Class1
    {
        DataBase<User> d_b_u = new DataBase<User>();
        DataBase<Property> d_b_p = new DataBase<Property>();
        DataBase<Deal> d_b_d = new DataBase<Deal>();
        public bool UserAdd(string UserName,string Password,Role role)
        {
            foreach (var item in d_b_u.GetAll())
            {
                if (item.UserName == UserName)
                {
                    return false;
                }
                    
            }
            d_b_u.Add(new User(UserName, Password, role));
            return true;
        }
        public void PropertyAdd(string title, string description, PropertyType p_T, double price, bool isAvailable, bool isForRent)
        {
            d_b_p.Add(new Property(title, description, p_T, price, isAvailable, isForRent));
        }
        public void DealAdd(int propertyId, int clientId,  DateTime dealDate, double totalAmount,int index)
        {
            Property item =  d_b_p.GetItemByIndex(index);
            DealType d_t;
            if (item.IsForRent )
                d_t = DealType.Rent;
            else
                d_t = DealType.Buy;
            
            d_b_d.Add(new Deal(propertyId,clientId,d_t,dealDate,totalAmount));
            d_b_p.update(new Property(item.Id, item.Title, item.Description, item.P_T, item.Price, false, item.IsForRent), index);
        }
        public (bool,Role,int) Login(string username, string password)
        {
            foreach (var item in d_b_u.GetAll())
            {
                if (item.UserName == username && item.Password == password)
                    return (true,item.role,item.Id);

            }
            return (false,default,default);
        }

        public bool UserUpdate(int id , string UserName, string Password, Role role,int index)
        {
            foreach (var item in d_b_u.GetAll())
            {
                if (item.UserName == UserName)
                {
                    return false;
                }

            }
            d_b_u.update(new User(id, UserName, Password, role), index);
            return true;
        }

        public void PropertyUpdate (int id,string title, string description, PropertyType p_T, double price, bool isAvailable, bool isForRent,int index)
        {
            d_b_p.update(new Property(id, title, description, p_T, price, isAvailable, isForRent),index);
        }
        
        public (int,int,int,int,int) statistic()  
        {
            List<Property> proper = d_b_p.GetAll(); //get all object from Property 
            
            int TotalProperty = proper.Select(pro => pro).Count();
            int AvailableProperty = proper.Where(pro => pro.IsAvailable == true).Count();
            int RentProperty = proper.Where(pro => pro.IsAvailable == false && pro.IsForRent == true).Count();
            int Deals = d_b_d.GetAll().Select(deals => deals).Count(); 
            int SoldProperty = Deals - RentProperty;
            

            return (TotalProperty,AvailableProperty,RentProperty,SoldProperty,Deals);
        }
        public (bool,int) checker_user_id(int id)
        {
            int index=0;
            foreach (var item in d_b_u.GetAll())
            {
                if (item.Id == id)
                    return (true,index);
                index++;

            } 
            return (false,default);
        }
        public (bool, int) checker_property_id(int id)
        {
            int index = 0;
            foreach (var item in d_b_p.GetAll())
            {
                if (item.Id == id)
                    return (true, index);
                index++;

            }
            return (false, default);
        }
        public void UnAvDeleter()
        {
            int index=0;
            foreach (var item in d_b_p.GetAll())
            {

                if (item.IsAvailable == false)
                    d_b_p.DeleteUnavailable(index);
                index++;
            }

        }

        public void GetAvailableProperty()
        {
            List<Property> proper = new List<Property>();
            proper = d_b_p.GetAll();
            foreach (var item in proper)
            {
                if(item.IsAvailable)
                    Console.WriteLine($"Id : {item.Id}\nTitle : {item.Title}\nProperty type : {item.P_T}\nIs available : {item.IsAvailable}\nIs for rent : {item.IsForRent}");
            }
        }


    }
}
