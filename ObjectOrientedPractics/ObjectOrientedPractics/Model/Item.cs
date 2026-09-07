using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    public class Item
    {
        private readonly int _id;
        private string _name;
        private string _info;
        private double _cost;

        public int Id => _id;
        private static int _idCounter = 0;
         
        public Item(string name, string info, double cost)
        {
            _id = ++_idCounter;
            Name = name;
            Info = info;
            Cost = cost;
        }
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length > 200)
                {
                    throw new ArgumentException("");
                }
                _name = value;
            }
        }
        public string Info
        {
            get { return _info; }
            set
            {
                if (value != null && value.Length > 1000)
                {
                    throw new ArgumentException("");
                }
                _info = value;
            }
        }
        public double Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0 || value > 100000)
                {
                    throw new ArgumentException("");
                }
                _cost = value;
            }
        }
    }
}
