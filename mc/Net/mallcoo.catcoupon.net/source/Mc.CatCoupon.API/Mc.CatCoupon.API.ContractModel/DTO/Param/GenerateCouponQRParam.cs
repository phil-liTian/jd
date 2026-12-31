using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 生成发券二维码入参
    /// </summary>
    public class GenerateCouponQRParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否长时效二维码
        /// </summary>
        public bool IsLTQrCode { get; set; }

        /// <summary>
        /// 短时效分钟
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 选券
        /// </summary>
        public List<CouponQRCouponDetailEntity> OptCouponList { get; set; }

        /// <summary>
        /// 某次生成二维码返回的ID（如果传输QRID，就不要传入OptCouponList）
        /// </summary>
        public string QRID { get; set; }

        /// <summary>
        /// 是否是商场用户:默认是
        /// </summary>
        public bool IsSPMallUser { get; set; }

        /// <summary>
        /// 商家名称(商家用户时传递)
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商家ID(商家用户时传递)
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户Name
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 发放备注
        /// </summary>
        public string SendRemark { get; set; }

        /// <summary>
        /// 选择券
        /// </summary>
        public GenerateCouponQRParam()
        {
            IsSPMallUser = true;
            Minutes = 10;
            IsLTQrCode = false;
            OptCouponList = new List<CouponQRCouponDetailEntity>();
        }
    }
}
