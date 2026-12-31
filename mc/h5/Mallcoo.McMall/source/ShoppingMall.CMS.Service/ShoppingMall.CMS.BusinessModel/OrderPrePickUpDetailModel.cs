using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 订单预约提货商品明细
    /// </summary>
    public class OrderPrePickUpDetailModel
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }


        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 购买数量 退款之后的数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 预约时间 xx月xx日（周三）
        /// </summary>
        public string PrePickUpDate { get; set; }

        /// <summary>
        /// 预约时段 10:00-10:20
        /// </summary>
        public string PrePickUpPeriod { get; set; }

        /// <summary>
        /// 预约提货地址
        /// </summary>
        public string PrePickUpAddress { get; set; }

        /// <summary>
        /// 配送类型
        /// </summary>
        public TransportFormType TransportForm { get; set; }
    }
}
