using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom.Response
{
    /// <summary>
    /// 获取申请退款详情接口
    /// </summary>
    public class ApplyBCReturnOrderDto
    {
        /// <summary>
        /// 退款总金额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 退款总积分
        /// </summary>
        public decimal TotalBonus { get; set; }

        /// <summary>
        /// 批量订单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量订单订单号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 商品明细
        /// </summary>
        public List<BCOrderSkuDto> Items { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ApplyBCReturnOrderDto()
        {
            Items = new List<BCOrderSkuDto>();
        }
    }

    /// <summary>
    /// 批量下单商品明细
    /// </summary>
    public class BCOrderSkuDto
    {

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductPhoto { get; set; }


        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 售价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

    }
}
