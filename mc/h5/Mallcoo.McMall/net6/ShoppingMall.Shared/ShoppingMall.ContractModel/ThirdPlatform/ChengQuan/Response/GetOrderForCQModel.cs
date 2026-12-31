using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 获取订单详情
    /// </summary>
    public class GetOrderForCQModel
    {
        /// <summary>
        /// 第三方单号（唯一）
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 充值账号（话费商品则为手机号）
        /// </summary>
        public string RechargeNumber { get; set; }

        /// <summary>
        /// 下单时间  yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 订单完成时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string? ComplateTime { get; set; }

        /// <summary>
        /// 订单状态 10 充值中 20 充值成功  30 充值失败
        /// </summary>
        public int State { get; set; }

        /// <summary>
        ///  商品类型 12 话费充值  13 虚拟商品直充 
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 主商品编码
        /// </summary>
        public long SpuID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string SpuName { get; set; }

        /// <summary>
        /// sku编码
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 下单单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 订单总价
        /// </summary>
        public decimal OrderTotalPrice { get; set; }
    }
}
