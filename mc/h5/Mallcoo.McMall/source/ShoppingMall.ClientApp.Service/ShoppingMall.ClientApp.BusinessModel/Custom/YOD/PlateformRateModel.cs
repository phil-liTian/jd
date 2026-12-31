using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom.YOD
{
    /// <summary>
    /// 平台抽佣比例相关
    /// </summary>
    public class PlateformRateModel
    {
        /// <summary>
        /// 下单抽成(百分比) 如 10%即 10
        /// </summary>
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 包装服务费(百分比)
        /// </summary>
        public decimal PkgSvcRate { get; set; }

        /// <summary>
        /// 客户复购抽成(百分比)
        /// </summary>
        public decimal ReBkgeRate { get; set; }

        /// <summary>
        /// 平台商户号
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 平台用户ID
        /// </summary>
        public long UserID { get; set; }


        /// <summary>
        /// 是否复购
        /// </summary>
        public bool IsReOrder { get; set; }


        /// <summary>
        /// 获取平台抽佣比例
        /// </summary>
        /// <returns></returns>
        public decimal GetReBkgeRate() {
            return (this.IsReOrder ? this.ReBkgeRate : 0);
        }
    }
}
