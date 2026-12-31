using Mc.PayCenter.Entity.PayAccountConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    public class GetAccountRouteConfigResponse
    {
        public AccountRouteConfig Conifg { get; set; }

        public string AccountId { get; set; }

        public bool Flag { get; set; }
    }
}
