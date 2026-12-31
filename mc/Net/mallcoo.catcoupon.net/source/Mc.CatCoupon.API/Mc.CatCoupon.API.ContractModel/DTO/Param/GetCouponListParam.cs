using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 获取猫管家可以进行发券你的券列表
    /// </summary>
    public class GetCouponListParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【选传】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID 【与商场对应】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 最后一次冻结成功的ID，默认0
        /// </summary>
        public string LastFreezeCatOptID { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetCouponListParam()
        {
            pageIndex = 1;
            pageSize = 10;
        }
    }
}
