using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request
{

    public class GetThirdCodeByShopIDsRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public List<long> ShopIDs { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        public string TPSTID { get; set; }

        /// <summary>
        /// 类型  1 开发者 2 平台
        /// </summary>
        public int ThirdType { get; set; }

        public GetThirdCodeByShopIDsRequest()
        {
        }

        public GetThirdCodeByShopIDsRequest(long mallID, List<long> shopIDs, string tPSTID, int thirdType)
        {
            MallID = mallID;
            ShopIDs = shopIDs;
            TPSTID = tPSTID;
            ThirdType = thirdType;
        }
    }
}
