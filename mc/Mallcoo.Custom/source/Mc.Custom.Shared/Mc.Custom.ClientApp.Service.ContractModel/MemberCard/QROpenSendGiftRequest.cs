using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberCard
{
    public class QROpenSendGiftCheckRequest : BaseRequest
    {
        public long mid { get; set; }
        public string q { get; set; }
        public int t { get; set; }

        public override string GetSearchKey()
        {
            return $"mid:{mid},q:{q}";
        }
    }
}
