using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    /// <summary>
    /// 退货退积分请求
    /// </summary>
    public class MQReturnConsumeBonusRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 处理逻辑key
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 消息体
        /// </summary>
        public MQReturnConsumeBonusModel Data { get; set; }
        /// <summary>
        /// SearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"MallID:{Data.MallID},UID:{Data.UID}";
        }
    }

    /// <summary>
    /// 退货退积分事件
    /// </summary>
    public class MQReturnConsumeBonusModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }
        #region 单据部分
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }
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
        /// 消费积分表关联ID
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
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
        /// 当前退单ID(亿为开始)
        /// </summary>
        public long CurrentReturnID { get; set; }
        /// <summary>
        /// 退货时间（事件发生时间）
        /// </summary>
        public DateTime CreateTime { get; set; }
    }


}
