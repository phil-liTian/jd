using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 查看券列表详情
    /// </summary>
    public class GetQRCouponListParam
    {
        /// <summary>
        /// 冻结表ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否长时效二维码
        /// </summary>
        public bool IsLongQrCode { get; set; }

        /// <summary>
        /// 是否是商场用户:默认是
        /// </summary>
        public bool IsSPMallUser { get; set; }

        /// <summary>
        /// 商家名称(商家用户时传递)
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetQRCouponListParam()
        {
            IsLongQrCode = false;
            IsSPMallUser = true;
        }
    }
}
