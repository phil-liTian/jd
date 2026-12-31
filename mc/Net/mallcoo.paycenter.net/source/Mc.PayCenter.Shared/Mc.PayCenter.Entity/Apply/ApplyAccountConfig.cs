using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using Mc.PayCenter.Enum.ShopPayAccount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 进件账号配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ApplyAccountConfig : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 进件类型，现在有微信以及京东聚合
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        /// 渠道唯一编号
        /// </summary>
        public string ChannelMerchantNum { get; set; }

        /// <summary>
        /// 商户保证金类型
        /// </summary>
        public ShopDepositType ShopDepositType { get; set; }

        /// <summary>
        /// 商户保证金金额
        /// </summary>
        public decimal ShopDepositAmount { get; set; }
        /// <summary>
        /// 进件账号扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument ApplyAccountExtend { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
    }

    /// <summary>
    /// 渠道扩展信息
    /// </summary>
    public class ApplyAccountExtendInfo
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 超级管理员类型	 
        /// </summary>
        public ContactType ContactType { get; set; }
        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }
        /// <summary>
        /// 银行帐号account_number	 
        /// </summary>
        public string BankAccountNum { get; set; }
    }
    /// <summary>
    /// 微信电商收付通扩展详情
    /// </summary>
    public class WxBusineseAccountExtend : ApplyAccountExtendInfo
    {

        public long PlatformAccountID { get; set; }

        /// 开户银行		 
        /// </summary>
        public BankType AccountBank { get; set; }
        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }
    }

    /// <summary>
    /// 京东聚合扩展详情
    /// </summary>
    public class JdaApplyAccountExtend : ApplyAccountExtendInfo
    {
        /// <summary>
        /// 商户类型 
        /// </summary>
        public JdACustomerType CustomerType { get; set; }
        /// 开户银行名称		 
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 白条相关-商户承担息费
        /// </summary>
        public bool? MerchantFee { get; set; }
    }

    /// <summary>
    /// 微信商圈收付通扩展详情
    /// </summary>
    public class WxBusineseCircleAccountExtend 
    {
        /// <summary>
        /// 电商平台账号Id
        /// </summary>
        public long PlatformAccountID { get; set; }
    }


    /// <summary>
    /// 境外主体信息
    /// </summary>
    public class OverseaBusinessInfo
    {
        ///经营主体名称		 
        /// </summary>
        public string BusinessName { get; set; }

        ///经营主体店铺名称		 
        /// </summary>
        public string ShopName { get; set; }

        /// 收款人识别号		 
        /// </summary>
        public string PayeeId { get; set; }

        /// <summary>
        /// 境外收款币种
        /// </summary>
        public CurrencyType ForeignCurrencyType { get; set; }
    }
}
