using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request
{
    public class GetThirdShopRequest
    {
        public long MallID { get; set; }

        public string TPSTID { get; set; } = "tiktokads";

        public GetThirdShopRequest()
        {
        }

        public GetThirdShopRequest(long mallID)
        {
            MallID = mallID;
        }
    }
}
