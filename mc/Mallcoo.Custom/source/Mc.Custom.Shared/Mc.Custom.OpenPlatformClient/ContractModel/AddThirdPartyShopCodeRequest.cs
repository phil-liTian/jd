using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.OpenPlatformClient.ContractModel
{
    public class AddThirdPartyShopCodeRequest
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
        public int IsInline { get; set; } = 1;
        public long DevID { get; set; }
        public string ThirdPartyCode { get; set; }
    }
}
