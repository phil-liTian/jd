using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MinFa
{
    /// <summary>
    /// 民发销售数据同步
    /// </summary>
    public   class MinFaSalesDataSyncRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        #region 商场商户
        /// <summary>
        ///商场ID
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
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
        #endregion
        #region 用户
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 第三方用户唯一标识
        /// </summary>

        public string ThirdOpendID { get; set; }
        #endregion
        /// <summary>
        /// 第三方返回的交易ID
        /// </summary>

        public string ThirdTradeID { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 日志
        /// </summary>
        public List<string> Logs { get; set; }

        #region 退货信息
        /// <summary>
        /// 退金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }

        /// <summary>
        /// 第三方返回的退货交易ID
        /// </summary>

        public string ThirdReturnTradeID { get; set; }
        #endregion
    }
}
