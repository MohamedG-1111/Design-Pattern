using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design_Pattern
{
    public interface INotify
    {
        public void notify(object sender, OrderEventArgs e);   
    }
}
