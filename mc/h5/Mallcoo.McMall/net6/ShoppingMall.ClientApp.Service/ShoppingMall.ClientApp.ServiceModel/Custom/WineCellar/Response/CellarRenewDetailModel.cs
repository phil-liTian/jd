using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Response
{
    /// <summary>
    /// 获取续费弹框 详情 数据
    /// </summary>
    public class CellarRenewDetailModel
    {

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayPrice { get; set; }

        /// <summary>
        /// 过期时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string ExpireTime { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 每月价格
        /// </summary>
        public decimal MonthlyPrice { get; set; }

        /// <summary>
        /// 一个月 过期时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string MonthExpireTime { get; set; }
    }
}
