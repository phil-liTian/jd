using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// [我的券包列表页面]返回结果
    /// </summary>
    public class MyCouponListModel
    {
        /// <summary>
        /// 券详情集合
        /// </summary>
        public List<MyCouponList_CouponInfo> CouponInfoList { get; set; }

        /// <summary>
        /// 数据总数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MyCouponListModel()
        {
            CouponInfoList = new List<MyCouponList_CouponInfo>();
        }
    }
}
