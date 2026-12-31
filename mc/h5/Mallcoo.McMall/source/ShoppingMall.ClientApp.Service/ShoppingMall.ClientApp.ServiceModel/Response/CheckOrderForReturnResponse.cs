using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    public class CheckOrderForReturnResponse
    {
        public bool IsAllowReturn { get; set; }

        public string Msg { get; set; }
    }
}
