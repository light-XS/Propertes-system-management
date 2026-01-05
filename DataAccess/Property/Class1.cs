using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public enum PropertyType
{
    Flat,
    Villa,
    Office,
    Hsop,
    Ground,
}
namespace DataAccess.Property
{
    internal class Property
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public enum PropertyType
        public double Price { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsForRent { get; set; }
    }
}
