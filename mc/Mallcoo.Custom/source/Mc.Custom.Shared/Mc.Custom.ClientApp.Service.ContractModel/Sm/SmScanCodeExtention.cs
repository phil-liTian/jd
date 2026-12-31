using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Sm
{
    /// <summary>
    /// sm 扫码积分扩展配置
    /// </summary>
    public class SmScanCodeExtention
    {
        /// <summary>
        /// 是否开启DevshopID
        /// </summary>
        public bool isDevShopID { get; set; }
        /// <summary>
        /// 消费时间一天
        /// </summary>
        public bool isTradeTimeOneDay { get; set; }
        /// <summary>
        /// 扫码积分有效期
        /// </summary>
        public int tradeTimeDays { get; set; }

        /// <summary>
        /// 使用id作为消费积分的TradeSerialNo 
        /// </summary>
        public string useIdAsTradeSerialNo { get; set; }

        /// <summary>
        /// 自定义备注
        /// </summary>
        public string customTypeName { get; set; }
    }
}
