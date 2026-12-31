using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 消费事件
    /// </summary>
    public class MQConsume
    {/// <summary> 
     ///内部交易编号 
     /// </summary> 
        public string TradeID { get; set; }
        /// <summary> 
        /// 业务关联ID 
        /// </summary> 
        public string RefID { get; set; }
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID { get; set; }
        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID { get; set; }
        /// <summary> 
        /// 商户ID 
        /// </summary> 
        public long ShopID { get; set; }
        /// <summary> 
        /// 第三方商户编号 
        /// </summary> 
        public string ShopCode { get; set; }
        /// <summary> 
        /// 交易金额 
        /// </summary> 
        public double Amount { get; set; }

        /// <summary> 
        /// 交易流水号 
        /// </summary> 
        public string TradeSerialNo { get; set; }
        /// <summary> 
        /// 交易单号 
        /// </summary> 
        public string TradeNO { get; set; }
        /// <summary> 
        /// 设备ID 
        /// </summary> 
        public string DeviceID { get; set; }
        /// <summary> 
        /// 交易时间 
        /// </summary> 
        public DateTime? TradeTime { get; set; }
        /// <summary> 
        ///是否整单 
        /// </summary> 
        public bool IsComplate { get; set; }
        /// <summary> 
        /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付,6：线下CRM，7：新美大(美团)） 
        /// </summary> 
        public int Channel { get; set; }
        /// <summary> 
        /// 消费积分来源 
        /// </summary> 
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// 应用渠道ID 
        /// </summary> 
        public string AppChannelID { get; set; }
        /// <summary> 
        /// 应用渠道名称 
        /// </summary> 
        public string AppChannelName { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary> 
        /// 描述 
        /// </summary> 
        public string Desc { get; set; }
        /// <summary> 
        /// 预留拓展字段 
        /// </summary> 
        public string Other { get; set; }

    }
}
