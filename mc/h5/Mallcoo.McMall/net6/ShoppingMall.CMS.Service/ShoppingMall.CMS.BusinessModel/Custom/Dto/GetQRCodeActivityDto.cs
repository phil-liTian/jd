using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{

    /// <summary>
    /// 获取私定二维码活动列表
    /// </summary>
    public class GetQRCodeActivityDto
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
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNum { get; set; }


        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public string CouponTypeDesc { get; set; }


        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string CouponYXQ { get; set; }

        /// <summary>
        /// 投放数量
        /// </summary>
        public long StockCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public long StockOverCount { get; set; }


        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }

    }
}
