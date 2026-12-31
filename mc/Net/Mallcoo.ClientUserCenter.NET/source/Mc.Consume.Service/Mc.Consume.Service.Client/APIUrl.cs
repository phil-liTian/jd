using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Service.Client
{
    internal class APIUrl
    {
        /// <summary>
        /// 消费接库v2，支持多种支付方式，多种优惠方式
        /// </summary>
        internal const string ConsumeV2 = "Spend/ConsumeV2";
        /// <summary>
        ///消费接口
        /// </summary>
        internal const string Consume = "Spend/Consume";
        /// <summary>
        ///消费接口ForOpen
        /// </summary>
        //internal const string ConsumeForOpen = "Spend/ConsumeForOpen";

        /// <summary>
        ///消费集合接口
        /// </summary>
        internal const string GetConsumeList = "Spend/GetConsumeList";

        /// <summary>
        ///消费集合接口
        /// </summary>
        internal const string GetConsume = "Spend/GetConsume";

        /// <summary>
        /// 客服台积分接口
        /// </summary>
        internal const string ModifyCsTicketBonus = "Spend/ModifyCsTicketBonus";

        /// <summary>
        /// 获取消费数据
        /// </summary>
        internal const string GetConsumeByTradeID = "Spend/GetConsumeByTradeID";

        /// <summary>
        /// 拍照积分登记
        /// </summary>
        internal const string AddPosTicket = "Spend/AddPosTicket";
    }
}
