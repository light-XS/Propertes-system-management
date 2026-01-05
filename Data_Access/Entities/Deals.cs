using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Entities
{
    public class Deal:Base
    {

        public int PropertyId { get; private set; }
        public int ClientId { get; private set; }
        public  DealType D_T { get; private set; }
        public DateTime DealDate { get; private set; }
        public double TotalAmount { get; private set; }

        internal static int counter = 0;

        public Deal( int propertyId, int clientId, DealType d_T, DateTime dealDate, double totalAmount)
        {
            Id = counter++;
            PropertyId = propertyId;
            ClientId = clientId;
            
            D_T = d_T;
            DealDate = dealDate;
            TotalAmount = totalAmount;
        }
    }
}
