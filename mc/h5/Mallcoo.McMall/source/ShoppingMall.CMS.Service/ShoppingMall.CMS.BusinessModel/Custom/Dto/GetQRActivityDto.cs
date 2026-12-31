using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取私定二维码活动信息
    /// </summary>
    public class GetQRActivityDto
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动规则名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNum { get; set; }

        /// <summary>
        /// 券领取说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券类型 描述
        /// </summary>
        public string CouponTypeDesc { get; set; }

        /// <summary>
        /// 券库存
        /// </summary>
        public long Stock { get; set; }

        /// <summary>
        /// 投放数量
        /// </summary>
        public long StockCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public long StockOverCount { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string CouponYXQ { get; set; }
    }
}
