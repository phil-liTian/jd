using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 交易曲线图数据
    /// </summary>
    public class GetCurveDataModel
    {
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// 日期 yyyy-MM-dd
        /// </summary>
        public string DateStr { get; set; }

        /// <summary>
        /// 官方零售价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 指导价
        /// </summary>
        public decimal GuidePrice { get; set; }
    }
}
