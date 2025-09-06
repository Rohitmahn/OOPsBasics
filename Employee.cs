using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPsBasics
{
    public class Employee
    {
        private string? _name;
        public int Id { get; set; }
        public String Name
        {
            get { return _name; }
            set
            {
                if (!(String.IsNullOrEmpty(value)))
                {
                    _name = value;
                }
            }
        }
        public string Department { get; } = "IT";
    }
}
