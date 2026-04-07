using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FiltrologiyaWPF
{
    public class Request
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string Phone { get; set; }
        public string FilterType { get; set; }
        public DateTime RequestDate { get; set; }
        public bool IsCompleted { get; set; }

        public Request()
        {
            RequestDate = DateTime.Now;
            IsCompleted = false;
        }
    }
}
