using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
   public class AdvanceConfigViewModel
    {
        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 订单消费金额支持录入外币
        /// </summary>
        public bool AmountSupportForeign { get; set; }

        /// <summary>
        /// 启用消费积分核查
        /// </summary>
        public bool ConsumeBonusCheckEnabled { get; set; }

        /// <summary>
        /// 启用 POS 销售验真（商场小票）
        /// </summary>
        public bool PosSalesVerifyEnabled { get; set; }

        /// <summary>
        /// 固定换算汇率（例如 1 USD = 6.5 CNY）
        /// </summary>
        public decimal ExchangeRate;

        public AdvanceConfigViewModel(long mallID)
        {
            MallID = mallID;
        }
        public AdvanceConfigViewModel()
        {

        }
    }
}
