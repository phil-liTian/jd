using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    public class ReturnConsumeMQRequest: RequestModel
    {

        #region 单据部分
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double ConsumeAmount { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        ///CRM用户ID
        /// </summary>
        public string CardRefID { get; set; }
        /// <summary>
        /// 退金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }
        #endregion

        #region 积分部分
        /// <summary>
        /// 扣除消费积分
        /// </summary>
        public double ComsumeBonus { get; set; }
        /// <summary>
        /// 实际扣除积分
        /// </summary>
        public double RealBonus { get; set; }
        #endregion
  
        /// <summary>
        /// 退货时间（事件发生时间）
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
