using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 选择多券为一组数据
    /// </summary>
    public class SelCouponParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券选择表ID
        /// </summary>
        public long CatOptID { get; set; }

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
        public List<OptCouponParam> OptCouponList { get; set; }

        /// <summary>
        /// 是否是商场用户:默认是
        /// </summary>
        public bool IsSPMallUser { get; set; }

        /// <summary>
        /// 如果是商家用户时传
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商家名称(商家用户时传递)
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户Name
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 选择券
        /// </summary>
        public SelCouponParam()
        {
            IsSPMallUser = true;
            Minutes = 10;
            IsLTQrCode = false;
            OptCouponList = new List<OptCouponParam>();
        }
    }

    /// <summary>
    /// 券选择
    /// </summary>
    public class OptCouponParam
    {
        /// <summary>
        /// 发券表ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 选择券张数
        /// </summary>
        public int OptNumber { get; set; }
    }
}
