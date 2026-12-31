using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request
{
    /// <summary>
    /// 获取商户的外部ID
    /// </summary>
    public class GetThirdCodeByShopIDRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        public string TPSTID { get; set; }

        /// <summary>
        /// 类型  1 开发者 2 平台
        /// </summary>
        public int ThirdType { get; set; }

        public GetThirdCodeByShopIDRequest(long mallID, long shopID, string tPSTID, int thirdType)
        {
            MallID = mallID;
            ShopID = shopID;
            TPSTID = tPSTID;
            ThirdType = thirdType;
        }

        public GetThirdCodeByShopIDRequest()
        {
        }
    }
}
