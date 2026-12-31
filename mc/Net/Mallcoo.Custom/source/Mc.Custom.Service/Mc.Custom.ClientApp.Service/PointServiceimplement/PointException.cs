using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.PointServiceimplement
{
    public class PointException :Exception
    {
        public PointException(string message):base(message)
        {

        }
    }
}
