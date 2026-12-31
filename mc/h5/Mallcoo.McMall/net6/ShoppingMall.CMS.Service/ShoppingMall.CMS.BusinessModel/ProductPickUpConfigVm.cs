using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductPickUpConfigVm
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        public long ProductID { get; set; }

        public string ProductCode { get; set; }

        /// <summary>
        /// 关联商户自提点配置表ID
        /// </summary>
        public long StorePickUpConfigID { get; set; }

        /// <summary>
        /// 关联商户自提点配置表ID 仅预约情况下有值
        /// </summary>
        public List<long> PickUpConfigIDList { get; set; }

        /// <summary>
        /// 天数或者小时 
        /// </summary>
        public int Time { get; set; }

        /// <summary>
        /// 逾期时间类型 (小时或天)
        /// </summary>
        public PickUpTimeType TimeType { get; set; }

        /// <summary>
        /// 逾期处理类型 (自动退款或完成交易)
        /// </summary>
        public PickUpOverDueType OverDueType { get; set; }

        public string PickUpAddress { get; set; }

        public bool IsLimitPickUp { get; set; }

        /// <summary>
        /// 自提开始时间
        /// </summary>
        public DateTime? BeginTime { get; set; }

        /// <summary>
        /// 自提结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
