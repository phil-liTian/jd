using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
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
    /// 商户识别模版
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrShopTemplateRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public long TemplateID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 模版编号
        /// </summary>
        public string TemplateCode { get; set; }
        /// <summary>
        /// 模板等级
        /// </summary>
        public int TemplateIndependent { get; set; }
        /// <summary>
        /// 商场识别符
        /// </summary>
        public string MallAlias { get; set; }
        /// <summary>
        /// 商户一级识别符
        /// </summary>
        public string ShopAlias { get; set; }
        /// <summary>
        /// 商户二级识别符
        /// </summary>
        public string ShopAlias2 { get; set; }
        /// <summary>
        /// 模板划分识别符
        /// </summary>
        public string TemplateDivide { get; set; }
        /// <summary>
        /// 发票识别符
        /// </summary>
        public string InvoiceAlias { get; set; }
        /// <summary>
        /// 流水号输出
        /// </summary>
        public int TradeNoOut { get; set; }
        /// <summary>
        /// 流水号前置词
        /// </summary>
        public string TradeNoPrefix { get; set; }
        /// <summary>
        /// 流水号类型
        /// </summary>
        public int TradeNoType { get; set; }
        /// <summary>
        /// 流水号高级补全
        /// </summary>
        public string TradeNoAdvcomp { get; set; }
        /// <summary>
        /// 流水号起始位
        /// </summary>
        public int TradeNoStart { get; set; }
        /// <summary>
        /// 流水号基础长度
        /// </summary>
        public int TradeNoBaseLen { get; set; }
        /// <summary>
        /// 流水号最小长度
        /// </summary>
        public int TradeNoMinLen { get; set; }
        /// <summary>
        /// 交易金额前置词
        /// </summary>
        public string TradeAmountPrefix { get; set; }
        /// <summary>
        /// 交易金额上限
        /// </summary>
        public decimal TradeAmountMax { get; set; }
        /// <summary>
        /// 交易金额下限
        /// </summary>
        public decimal TradeAmountMin { get; set; }
        /// <summary>
        /// 交易金额数值类型
        /// </summary>
        public int TradeAmountNumType { get; set; }
        /// <summary>
        /// 交易日期前置词
        /// </summary>
        public string TradeDatePrefix { get; set; }
        /// <summary>
        /// 交易时间前置词
        /// </summary>
        public string TradeTimePrefix { get; set; }
        /// <summary>
        /// 交易日期识别模式
        /// </summary>
        public string TradeDateTpl { get; set; }
        /// <summary>
        /// 交易时间识别模式
        /// </summary>
        public string TradeTimeTpl { get; set; }
        /// <summary>
        /// 交易日期逆序
        /// </summary>
        public int TradeDateReverse { get; set; }
        /// <summary>
        /// 交易时间逆序
        /// </summary>
        public int TradeTimeReverse { get; set; }
        /// <summary>
        /// 允许时间零值
        /// </summary>
        public int TradeTimeZero { get; set; }
        /// <summary>
        /// 时间零值补偿
        /// </summary>
        public string TradeTimeZeroDefault { get; set; }
        /// <summary>
        /// 风险识别符
        /// </summary>
        public string RiskAlias { get; set; }
        /// <summary>
        /// 不可积分识别符
        /// </summary>
        public string InvalidAlias { get; set; }
        /// <summary>
        /// 修改方式
        /// </summary>
        public EditType EditType { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }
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
        /// <summary>
        /// 构造函数
        /// </summary>
        public OcrShopTemplateRecord()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}