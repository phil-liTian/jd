using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;
using Mc.Mall.Code;

namespace Mc.Park.Discount.Service
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ParameterCheckAttribute : Attribute
    {
        public bool IsCheck { get; set; }

        public List<string> CheckItem { get; set; } = new List<string>();

        public ParameterCheckAttribute()
        {
            IsCheck = true;
            this.CheckItem.Add("UID");
        }

        public ParameterCheckAttribute(bool IsCheck)
        {
            this.IsCheck = IsCheck;
            this.CheckItem.Add("UID");
        }

        public ParameterCheckAttribute(bool IsCheck,string itemString)
        {
            this.IsCheck = IsCheck;
            this.CheckItem = (string.IsNullOrWhiteSpace(itemString) ? new List<string>() : itemString.Split(',').ToList());
        }
    }
}
