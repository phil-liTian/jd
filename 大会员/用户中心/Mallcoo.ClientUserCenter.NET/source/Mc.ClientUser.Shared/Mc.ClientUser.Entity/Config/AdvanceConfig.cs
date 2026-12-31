using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Bonus
{
    /// <summary>
    /// 高级配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AdvanceConfig: IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单消费金额支持录入外币 
        /// </summary>
        public bool AmountSupportForeign { get; set; }

        /// <summary>
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        /// <summary>
        /// 是否启用消费积分核查（MQ 落核查记录）
        /// </summary>
        public bool ConsumeBonusCheckEnabled { get; set; }

        /// <summary>
        /// 是否启用 POS 销售验真（商场小票总开关；与店铺 IsMallReceipt 双开才预检+调 3rd）
        /// </summary>
        public bool PosSalesVerifyEnabled { get; set; }

        /// <summary>
        /// 默认头像
        /// </summary>
        public string DefaultAvatar { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion

        public AdvanceConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }

    /// <summary>
    /// 外币汇率
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExchangeRateItem
    {
        /// <summary>
        /// 源货币代码（如 USD, CNY, EUR 等）
        /// </summary>
        public Currency SourceCurrency;

        /// <summary>
        /// 目标货币代码（如 USD, CNY, EUR 等）
        /// </summary>
        public Currency TargetCurrency;

        /// <summary>
        /// 固定换算汇率（例如 1 USD = 6.5 CNY）
        /// </summary>
        public decimal ExchangeRate;

        /// <summary>
        /// 反向固定换算汇率（例如 1 CNY = 0.1538 USD）
        /// </summary>
        public decimal RevExchangeRate;
    }

}
