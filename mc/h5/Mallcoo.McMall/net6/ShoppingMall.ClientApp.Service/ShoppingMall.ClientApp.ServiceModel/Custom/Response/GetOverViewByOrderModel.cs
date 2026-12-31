using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 订单列表获取交易曲线图概览数据
    /// </summary>
    public class GetOverViewByOrderModel
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 增值
        /// </summary>
        public decimal Increment { get; set; }

        /// <summary>
        /// 存酒率
        /// </summary>
        public decimal DepositRate { get; set; }

        /// <summary>
        /// 今日指导价
        /// </summary>
        public decimal GuidePrice { get; set; }

        /// <summary>
        /// 累计销量
        /// </summary>
        public int SaleQty { get; set; }

        /// <summary>
        /// 存酒数量
        /// </summary>
        public int DepositQty { get; set; }

        /// <summary>
        /// 该批次总量
        /// </summary>
        public long BatchQty { get; set; }

        /// <summary>
        /// 批次号列表
        /// </summary>
        public List<string> BatchList { get; set; }


        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 原价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 原价涨幅率
        /// </summary>
        public decimal SalePriceIncRate { get; set; }


        /// <summary>
        /// 指导价增值
        /// </summary>
        public decimal GuideInc { get; set; }

        /// <summary>
        /// 指导价增值率
        /// </summary>
        public decimal GuideIncRate { get; set; }


        /// <summary>
        /// 购买日期 yyyy.MM.dd
        /// </summary>
        public string OrderDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetOverViewByOrderModel() {
            BatchList = new List<string>();
        }
    }
}
