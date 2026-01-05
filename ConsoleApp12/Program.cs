using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;
using Microsoft.Win32;
namespace ConsoleApp12
{
    public class Deal
    {
        public int Id { get; set; }
        public int ClintId { get; set; }
        public int PropertyId { get; set; }
        static int counter = 0;
        public Deal(int clinteId,int propertyId)
        {
            Id = counter++;
            ClintId = clinteId;
            PropertyId = propertyId;
        }
    }
    internal class Program
    {
        //___________________________________________________Functions___________________________________________________//
        public static int IntOrError()
        {
            int n;
        here:
            try
            {
                n = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.Write("pleas Enter just number :");
                goto here;

            }
            return n;
        }
        public static double DoubleOrError()
        {
            double n;
        here:
            try
            {
                n = double.Parse(Console.ReadLine());
            }
            catch
            {
                Console.Write("pleas Enter just number :");
                goto here;

            }
            return n;
        }

        public static DateTime DateEnter(string x)
        {
            DateTime data;
        InvalidDate:
            Console.Write(x);
            string input = Console.ReadLine();
            if (DateTime.TryParseExact(input, "yyyy-mm-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out data))
                return data;
            else
            {
                Console.WriteLine("invalid valie...!");
                goto InvalidDate;
            }


        }
        
        //__________________________________________________Main Program_________________________________________________//
        static void Main(string[] args)
        {
            List<Deal> deal = new List<Deal>();
            //create Admin Account
            Class1 business = new Class1();
            Console.WriteLine("wellcom...you should create adminstrater account");
            Console.Write("Enter user name : ");
            string u_n = Console.ReadLine();
            Console.Write("Enter Password : ");
            string pass = Console.ReadLine();
            if(!business.UserAdd(u_n, pass, Role.Admin))
            {
                Console.WriteLine("Sorry this user name is used...!");
            }
            

            bool logging_in = false;


            while (true)
            { log:
                if (!logging_in)
                {
                    Console.WriteLine("Login ");
                    Console.Write("Enter your user name : ");
                    string UserName = Console.ReadLine();
                    Console.Write("Enter your password : ");
                    string password = Console.ReadLine();
                    var log = business.Login(UserName, password);
                    if (log.Item1)
                    {
                        logging_in = true;
                        u_n = UserName;
                        pass = password;
                        
                    }
                        
                    goto log;
                }

                switch (business.Login(u_n, pass).Item2)
                {
                    case Role.Admin:
                        Console.Write("1- View general statistics\n" +
                            "2- Employee Account management\n3- logout\nchoose : ");
                        int choose = IntOrError();
                        switch (choose)
                        {
                            case 1:
                                if (business.Login(u_n, pass).Item2 == Role.Admin)
                                {
                                    var statistic = business.statistic();
                                    Console.WriteLine($"Totoal number of Properties : {statistic.Item1}\n" +
                                        $"Number of available properties : {statistic.Item2}\n" +
                                        $"Number of rented properties : {statistic.Item3}\n" +
                                        $"Number of sold property : {statistic.Item4}\n" +
                                        $"Number of completed deals : {statistic.Item5} ");
                                }

                                break;
                            case 2:
                                Console.Write("1- Add a new employ\n2- modify employ data\nchoose : ");
                                choose = IntOrError();
                                if (business.Login(u_n, pass).Item2 == Role.Admin && choose == 1)
                                {
                                    Console.Write("Enter employ user name : ");
                                    string UserName = Console.ReadLine();
                                    Console.Write("Enter employ password : ");
                                    string PassWord = Console.ReadLine();
                                    if (!business.UserAdd(UserName, PassWord, Role.Employ))
                                    {
                                        Console.WriteLine("Sorry this user name is used...!");
                                    }

                                }

                                else if (business.Login(u_n, pass).Item2 == Role.Admin && choose == 2)
                                {
                                    Console.Write("Enter Employ Id : ");
                                    int id = IntOrError();
                                    var check = business.checker_user_id(id);
                                    if (check.Item1)
                                    {
                                        Console.Write("Enter new user name : ");
                                        string UserName = Console.ReadLine();
                                        Console.Write("Enter new Password : ");
                                        string PassWord = Console.ReadLine();
                                        if (!business.UserUpdate(id, UserName, PassWord, Role.Employ, check.Item2))
                                            Console.WriteLine("Sorry this user name is used...!");
                                    }
                                }
                                break;
                            case 3:
                                if (business.Login(u_n, pass).Item2 == Role.Admin)
                                {
                                    logging_in = false;
                                    goto log;
                                }

                                break;
                            default:
                                break;

                        }

                        break;
                    case Role.Employ:
                        Console.Write($"1- Property management\n2- Clinte account management\n3- Deals management\n4- Logout\nchoose : ");
                        choose = IntOrError();
                        switch (choose)
                        {
                            case 1:
                                int id;
                                string title, description;
                                PropertyType Type;
                                double price;
                                bool IsAvailable, IsForRent;

                                Console.Write("1- Add a new property\n2- Update property data\n3- Delete unavailable property\n4- Back\nchoose : ");
                                choose = IntOrError();
                                switch (choose)
                                {
                                    case 1:
                                        Console.Write("Enter title : ");
                                        title = Console.ReadLine();
                                        Console.Write("\nEnter description : ");
                                        description = Console.ReadLine();
                                        Console.WriteLine("");
                                        int counter = 0;
                                        //enum printer 
                                        foreach (var item in Enum.GetNames(typeof(PropertyType)))
                                        {


                                            Console.WriteLine($"{counter}- {item}");
                                            counter++;
                                        }
                                        Error:
                                        Console.Write("Select property Type : ");
                                        int Types = IntOrError();
                                        if (Types > counter || Types < 0)
                                            goto Error;
                                        Type = (PropertyType)Types;
                                        Console.Write("\nEnter price : ");
                                        price = DoubleOrError();
                                        Console.Write("This property for \n0- Sale\n1- Rent\nchoose : ");
                                        choose = IntOrError();
                                        IsForRent = (choose == 1);
                                        if (business.Login(u_n, pass).Item2 == Role.Employ)
                                            business.PropertyAdd(title, description, Type, price, true, IsForRent);
                                        else
                                            Console.WriteLine("sorry you should be employ");
                                        break;
                                    case 2:
                                        Console.Write("Enter property id : ");
                                        id = IntOrError();
                                        var checker = business.checker_property_id(id);
                                        if (checker.Item1 && business.Login(u_n, pass).Item2 == Role.Employ) //Note business.Login(u_n,pass).Item2==Role.Employ    to check if the user is an Employ 
                                        {

                                            Console.Write("Enter title : ");
                                            title = Console.ReadLine();
                                            Console.Write("\nEnter description : ");
                                            description = Console.ReadLine();
                                            Console.WriteLine("");
                                            counter = 0;
                                            //enum printer 
                                            foreach (var item in Enum.GetNames(typeof(PropertyType)))
                                            {

                                                Console.WriteLine($"{counter}- {item}");

                                            }
                                        Error3:
                                            Console.Write("Select property Type : ");
                                            Types = IntOrError();
                                            if (Types > counter || Types < 0)
                                                goto Error3;
                                            Type = (PropertyType)Types;
                                            Console.Write("\nEnter price : ");
                                            price = DoubleOrError();
                                            Console.Write("This property for \n0- Sale\n1- Rent\nchoose : ");
                                            int choose1 = IntOrError();
                                            IsForRent = (choose == 1);
                                            Console.Write("This property is \n0- Available\n1- Unavailabel\nchoose : ");
                                            int choose2 = IntOrError();
                                            IsAvailable = (choose == 0);
                                            business.PropertyUpdate(id, title, description, Type, price, IsAvailable, IsForRent, checker.Item2);
                                        }

                                        break;
                                    case 3:   // Delete unavailable property
                                        business.UnAvDeleter();
                                        break;
                                    default:
                                        break;

                                }
                                break;
                            case 2:
                                Console.Write("1- Add a new clinte\n2- Update clinte data\n- Back\nchoose : ");
                                choose = IntOrError();
                                switch (choose)
                                {
                                    case 1:
                                        if (business.Login(u_n, pass).Item2 == Role.Employ)
                                        {
                                            Console.Write("Enter user name : ");
                                            string u_n1 = Console.ReadLine();
                                            Console.Write("Enter Password : ");
                                            string pass1 = Console.ReadLine();
                                            if (!business.UserAdd(u_n1, pass1, Role.Client))
                                            {
                                                Console.WriteLine("Sorry this user name is used...!");
                                            }

                                        }

                                        break;
                                    case 2:
                                        Console.Write("Enter clinte Id : ");
                                        id = IntOrError();
                                        var check = business.checker_user_id(id);
                                        if (check.Item1 && business.Login(u_n, pass).Item2 == Role.Employ)
                                        {
                                            Console.Write("Enter user name : ");
                                            string u_n1 = Console.ReadLine();
                                            Console.Write("Enter Password : ");
                                            string pass1 = Console.ReadLine();
                                            if(!business.UserUpdate(id, u_n1, pass1, Role.Client, check.Item2))
                                                Console.WriteLine("Sorry this user name used...!");
                                        }
                                        break;
                                    default:
                                        break;
                                }

                                break;
                            case 3:
                                if (deal.Count!=0)
                                {
                                    List<int> ides = new List<int>();

                                    foreach (var item in deal)
                                    {
                                        Console.WriteLine(item.Id);
                                    }
                                Error1: 
                                    Console.Write("Enter id of deal to add : ");
                                    int IdEnter = IntOrError();
                                    if (!ides.Contains(IdEnter))
                                        goto Error1;
                                    DateTime times = DateEnter("Enter date of deals complation : ");
                                    Console.WriteLine("Enter total amount");
                                    double TotalAmount = DoubleOrError();
                                    foreach (var item in deal)
                                    {
                                       if(item.Id == IdEnter)
                                            business.DealAdd(item.PropertyId, item.ClintId, times, TotalAmount, business.checker_property_id(item.PropertyId).Item2);
                                    }
                                }
                                
                                break;
                            case 4:
                                if (business.Login(u_n, pass).Item2 == Role.Employ)
                                {
                                    logging_in = false;
                                    goto log;
                                }
                                break;
                        } 
                        break;
                    case Role.Client:
                        Console.Write("1- Add a new account\n2- View available property\n3- Submit a purchase or rent of a specific property\n4- Follow up on the status of my order and deals\n5- Logout \nchoose : ");
                        choose = IntOrError();
                        switch (choose)
                        {
                            case 1 :
                                
                                Console.Write("Enter user name : ");
                                string u_n1 = Console.ReadLine();
                                Console.Write("Enter Password : ");
                                string pass1 = Console.ReadLine();
                                if(business.UserAdd( u_n1, pass1, Role.Client))
                                    Console.WriteLine("Sorry this user name used...!");
                                break;

                            case 2 :
                                if (business.Login(u_n, pass).Item2 == Role.Client)
                                    business.GetAvailableProperty();
                                break;
                            case 3 :
                                int clinte = business.Login(u_n, pass).Item3;
                                Console.Write("Enter Property id : ");
                                int Property = IntOrError();
                                deal.Add(new Deal(clinte, Property));

                                break;
                            case 4 :
                                int counter = 0;
                                clinte = business.Login(u_n, pass).Item3;
                                foreach (var item in deal)
                                {
                                    counter++;

                                }
                                Console.WriteLine($"you have {counter} deals pending");
                                break;
                            case 5:
                                goto log;
                            default:
                                break;

                        }
                        break;
                    default:
                        break;

                }
            }
        }
    }
}
