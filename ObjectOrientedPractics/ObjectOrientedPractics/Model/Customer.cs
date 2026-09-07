using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    public class Customer
    {
        private readonly int _id;
        private string _fullname;
        private string _address;
        public Customer(string fullname; string address) 
            {
                Fullname = fullname;
                Address = address;
            }
        public string Fullname
        {
            get { return _fullname; }
            set
            {
                _fullname = value;
            }
        }
        public string Address
        {
            get { return _address; }
            set
            {
                _address = value;
            }
        }
    }
}
