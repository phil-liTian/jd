using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.QCRG
{
    /// <summary>
    /// 团购列表Model
    /// </summary>
    public class MallTuanModel
    {
        /// <summary>
        ///团购ID
        /// </summary>
        public long TuanID { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 是否只显示金额
        /// </summary>
        public bool ShowPriceOnly { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }
        /// <summary>
        /// 大图
        /// </summary>
        public string BigImage { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal PayAmount { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public long PayScore { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 类型
        /// </summary>        
        public int Type { get; set; }
    }
}
