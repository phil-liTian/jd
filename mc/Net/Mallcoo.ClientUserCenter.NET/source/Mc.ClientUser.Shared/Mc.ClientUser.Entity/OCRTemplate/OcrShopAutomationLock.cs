using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OCRTemplate
{
    /// <summary>
    /// 商户自动化模板锁定标记
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrShopAutomationLock : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 是否锁定模板等级
        /// </summary>
        public bool IsLockTemplateLevel { get; set; }

        /// <summary>
        /// 是否锁定商户一级识别符
        /// </summary>
        public bool IsLockShopAlias { get; set; }

        /// <summary>
        /// 是否锁定商户二级识别符
        /// </summary>
        public bool IsLockShopAlias2 { get; set; }

        /// <summary>
        /// 是否锁定商户发票识别符
        /// </summary>
        public bool IsLockInvoiceAlias { get; set; }
        /// <summary>
        /// 是否锁定交易金额前置词
        /// </summary>
        public bool IsLockTradeAmountPrefix { get; set; }
        /// <summary>
        /// 是否锁定交易日期前置词
        /// </summary>
        public bool IsLockTradeDatePrefix { get; set; }
        /// <summary>
        /// 是否锁定交易时间前置词
        /// </summary>
        public bool IsLockTradeTimePrefix { get; set; }
        /// <summary>
        /// 是否锁定交易流水号前置词
        /// </summary>
        public bool IsLockTradeNoPrefix { get; set; }
        /// <summary>
        /// 自动运维金额模式
        /// 0:默认值
        /// 1:对于待更替商户-模板，结合原有min、max进行两论回测
        /// 2:待更替商户-模板中，max、min直接做更新替换
        /// 3:待更替商户-模板中，max、min全部不做替换
        /// </summary>
        public int AutomationAmountMode { get; set; }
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
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 
        /// </summary>
        public OcrShopAutomationLock()
        {
            IsLockTemplateLevel = false;
            IsLockShopAlias = false;
            IsLockShopAlias2 = false;
            IsLockInvoiceAlias = false;
            IsLockTradeAmountPrefix = false;
            IsLockTradeDatePrefix = false;
            IsLockTradeTimePrefix = false;
            AutomationAmountMode = 0;
        }
    }
}
