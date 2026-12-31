using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    [BsonIgnoreExtraElements]
    public class ShopPayAccount : IAutoIncr<long>
    {
        /// <summary>
        ///商户号ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long PlatformAccountID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 商户简称
        /// </summary>
        public string ShopShortName { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }
        /// <summary>
        /// 微信进件状态
        /// </summary>
        public ApplyMentStatus WxApplyMentStatus { get; set; }
        /// <summary>
        /// 微信商户号
        /// </summary>
        public string WxMchId { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopState ShopStatus { get; set; }

        /// <summary>
        /// 申请Id
        /// </summary>
        public long ApplyMentId { get; set; }

        /// <summary>
        /// 申请工单Id
        /// </summary>
        public long ApplyMentOrderId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建者ID
        /// </summary>
        public long CreateUserId { get; set; }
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

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 电商收付通结算账号信息
        /// </summary>
        public WxPayBankAccount WxPayBankAccount { get; set; }

        /// <summary>
        /// 支付业务状态
        /// </summary>
        public PayBusinessStatus PayBusinessStatus { get; set; }
        /// <summary>
        /// 商户保证金类型
        /// </summary>
        public ShopDepositType ShopDepositType { get; set; }
        /// <summary>
        /// 商户保证金金额
        /// </summary>
        public decimal ShopDepositAmount { get; set; }

        /// <summary>
        /// 商户结算账号列表
        /// </summary>
        public List<SettleAccount> ShopAccounts { get; set; }
        /// <summary>
        /// 账号组
        /// </summary>
        public SettleAccountGroup AccountGroup { get; set; }

        /// <summary>
        /// 获取对应支付渠道的账号
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetAccount<T>() where T : SettleAccount
        {
            foreach (var item in ShopAccounts)
            {
                if (item is T)
                {
                    return (T)item;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// 电商收付通结算和账号信息
    /// </summary>
    public class WxPayBankAccount
    {
        /// 开户银行		 
        /// </summary>
        public BankType AccountBank { get; set; }

        /// <summary>
        /// 银行帐号account_number	 
        /// </summary>
        public string AccountNumber { get; set; }
    }

    /// <summary>
    /// 结算账号的信息
    /// 
    /// </summary>
    [BsonIgnoreExtraElements(Inherited = true)]
    public abstract class SettleAccount
    {
        /// <summary>
        /// 获取商户号
        /// </summary>
        public abstract string GetMchId();

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 获取电商平台账号Id
        /// </summary>
        /// <returns></returns>
        public abstract long GetPAccountId();

        /// <summary>
        /// 获取进件状态
        /// </summary>
        /// <returns></returns>
        public abstract ApplyMentStatus GetApplyMentStatus();
        /// <summary>
        /// 获取银行名称
        /// </summary>
        /// <returns></returns>
        public abstract string GetBankName();

        /// <summary>
        /// 银行卡类型
        /// </summary>
        /// <returns></returns>
        public abstract BankType GetBankType();

        /// <summary>
        /// 银行账号
        /// </summary>
        public string BankAccountNum { get; set; }
        /// <summary>
        /// 获取渠道商户号
        /// </summary>
        public abstract string GetChannelMerchantNum();
        /// <summary>
        /// 获取店铺号
        /// </summary>
        public abstract string GetShopNum();
    }


    /// <summary>
    /// 京东白条账号和结算信息
    /// </summary>
    public class JdaWhiteBillSettleAccount : SettleAccount
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 结算商户号
        /// </summary>
        public string SettleNum { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 白条二级商户号
        /// </summary>
        public string WhiteBillMchId { get; set; }

        /// <summary>
        /// 商户进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public JdACustomerType OrganizationType { get; set; }
        /// <summary>
        /// 商户承担息费
        /// </summary>
        public bool? MerchantFee { get; set; }

        /// <summary>
        /// 获取二级商户号
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            return WhiteBillMchId;
        }
        /// <summary>
        /// 获取电商平台账号Id
        /// </summary>
        /// <returns></returns>
        public override long GetPAccountId()
        {
            return 0;
        }
        /// <summary>
        /// 获取进件状态
        /// </summary>
        /// <returns></returns>
        public override ApplyMentStatus GetApplyMentStatus()
        {
            return ApplyMentStatus;
        }

        /// <summary>
        /// 获取银行名称
        /// </summary>
        /// <returns></returns>
        public override string GetBankName()
        {
            return BankName;
        }

        /// <summary>
        /// 暂时白条分期没有提现功能
        /// </summary>
        /// <returns></returns>
        public override BankType GetBankType()
        {
            return BankType.BCM;
        }
        /// <summary>
        /// 获取渠道商户号,聚合返回CustomerNum
        /// </summary>
        /// <returns></returns>
        public override string GetChannelMerchantNum()
        {
            return CustomerNum;
        }
        /// <summary>
        /// 获取店铺号
        /// </summary>
        /// <returns></returns>
        public override string GetShopNum()
        {
            return ShopNum;
        }
    }

    /// <summary>
    /// 电商收付通结算和账号信息
    /// </summary>
    public class WxSettleAccount : SettleAccount
    {
        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }

        public long PlatformAccountID { get; set; }

        /// <summary>
        /// 微信进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }
        /// <summary>
        /// 微信商户号
        /// </summary>
        public string WxMchId { get; set; }

        /// <summary>
        /// 开户银行		 
        /// </summary>
        public BankType AccountBank { get; set; }

        public override BankType GetBankType()
        {
            return AccountBank;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            return WxMchId;
        }
        /// <summary>
        /// 获取电商平台账号Id
        /// </summary>
        /// <returns></returns>
        public override long GetPAccountId()
        {
            return PlatformAccountID;
        }

        /// <summary>
        /// 获取进件状态
        /// </summary>
        /// <returns></returns>
        public override ApplyMentStatus GetApplyMentStatus()
        {
            return ApplyMentStatus;
        }

        /// <summary>
        /// 获取银行名称
        /// </summary>
        /// <returns></returns>
        public override string GetBankName()
        {
            return AccountBank.Description();
        }

        /// <summary>
        /// 获取渠道商户号
        /// </summary>
        /// <returns></returns>
        public override string GetChannelMerchantNum()
        {
            return WxMchId;
        }

        /// <summary>
        /// 获取店铺号
        /// </summary>
        /// <returns></returns>
        public override string GetShopNum()
        {
            return "0";
        }
    }

    /// <summary>
    /// 京东合利宝码付账号和结算信息
    /// </summary>
    public class JdaHeLiQrSettleAccount : SettleAccount
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 结算商户号
        /// </summary>
        public string SettleNum { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 合利宝码付二级商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 商户进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public JdACustomerType OrganizationType { get; set; }

        /// <summary>
        /// 支付宝支付商编
        /// </summary>
        public string AliPayMchNo { get; set; }

        /// <summary>
        /// 微信支付商编
        /// </summary>
        public string WxPayMchNo { get; set; }

        /// <summary>
        /// 获取二级商户号
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            if (string.IsNullOrEmpty(MchId))
            {
                return "";
            }
            return MchId;
        }
        /// <summary>
        /// 获取电商平台账号Id
        /// </summary>
        /// <returns></returns>
        public override long GetPAccountId()
        {
            return 0;
        }
        /// <summary>
        /// 获取进件状态
        /// </summary>
        /// <returns></returns>
        public override ApplyMentStatus GetApplyMentStatus()
        {
            return ApplyMentStatus;
        }

        /// <summary>
        /// 获取银行名称
        /// </summary>
        /// <returns></returns>
        public override string GetBankName()
        {
            return BankName;
        }

        /// <summary>
        /// 暂时白条分期没有提现功能
        /// </summary>
        /// <returns></returns>
        public override BankType GetBankType()
        {
            return BankType.BCM;
        }
        /// <summary>
        /// 获取渠道商户号,聚合返回CustomerNum
        /// </summary>
        /// <returns></returns>
        public override string GetChannelMerchantNum()
        {
            return CustomerNum;
        }

        /// <summary>
        /// 获取店铺号
        /// </summary>
        /// <returns></returns>
        public override string GetShopNum()
        {
            return ShopNum;
        }

    }

    /// <summary>
    /// 京东合利宝Pos账号和结算信息
    /// </summary>
    public class JdaHeLiPosSettleAccount : SettleAccount
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 结算商户号
        /// </summary>
        public string SettleNum { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 合利宝码付二级商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 商户进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public JdACustomerType OrganizationType { get; set; }

        /// <summary>
        /// 获取二级商户号
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            if (string.IsNullOrEmpty(MchId))
            {
                return "";
            }
            return MchId;
        }
        /// <summary>
        /// 获取电商平台账号Id
        /// </summary>
        /// <returns></returns>
        public override long GetPAccountId()
        {
            return 0;
        }
        /// <summary>
        /// 获取进件状态
        /// </summary>
        /// <returns></returns>
        public override ApplyMentStatus GetApplyMentStatus()
        {
            return ApplyMentStatus;
        }

        /// <summary>
        /// 获取银行名称
        /// </summary>
        /// <returns></returns>
        public override string GetBankName()
        {
            return BankName;
        }

        /// <summary>
        /// 暂时白条分期没有提现功能
        /// </summary>
        /// <returns></returns>
        public override BankType GetBankType()
        {
            return BankType.BCM;
        }

        /// <summary>
        /// 获取渠道商户号,聚合返回CustomerNum
        /// </summary>
        /// <returns></returns>
        public override string GetChannelMerchantNum()
        {
            return CustomerNum;
        }

        /// <summary>
        /// 获取店铺号
        /// </summary>
        /// <returns></returns>
        public override string GetShopNum()
        {
            return ShopNum;
        }
    }


    /// <summary>
    /// 结算账号组
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SettleAccountGroup
    {
        /// <summary>
        /// 京东白条进件账号
        /// </summary>
        public JdaWhiteBillSettleAccount JdaWhiteBillApplyAccount { get; set; }
        /// <summary>
        /// 微信收付通进件账号
        /// </summary>
        public WxSettleAccount WxApplyAccount { get; set; }
        /// <summary>
        /// 京东合利宝码付进件账号
        /// </summary>
        public JdaHeLiQrSettleAccount JdaHeLiQrApplyAccount { get; set; }

        /// <summary>
        /// 京东合利宝Pos进件账号
        /// </summary>
        public JdaHeLiPosSettleAccount JdaHeLiPosApplyAccount { get; set; }

        /// <summary>
        /// 所有账号
        /// </summary>
        [BsonIgnore]
        public List<SettleAccount> Accounts
        {
            get
            {
                var list = new List<SettleAccount>();
                if (JdaWhiteBillApplyAccount != null)
                {
                    list.Add(JdaWhiteBillApplyAccount);
                }
                if (WxApplyAccount != null)
                {
                    list.Add(WxApplyAccount);
                }
                if (JdaHeLiQrApplyAccount != null)
                {
                    list.Add(JdaHeLiQrApplyAccount);
                }
                if (JdaHeLiPosApplyAccount != null)
                {
                    list.Add(JdaHeLiPosApplyAccount);
                }
                return list;
            }
        }

        /// <summary>
        /// 这边只是简单写个demo，后续要填补进来完整的方法
        /// TODO...
        /// </summary>
        /// <returns></returns>
        public SettleAccount GetShopPayAccount(int payChannel)
        {
            //目前的解决方案有问题，后续通过其他的手段解决 TODO
            switch (payChannel)
            {
                case (int)PayChannel.WxPayNew: return this.WxApplyAccount;
                case (int)PayChannel.JdaWhiteBill: return this.JdaWhiteBillApplyAccount;
                case (int)PayChannel.JdaHeLiQrPay: return this.JdaHeLiQrApplyAccount;
                case (int)PayChannel.JdaHeLiPosPay: return this.JdaHeLiPosApplyAccount;
                case (int)PayChannel.JdaAliPay: return this.JdaHeLiQrApplyAccount;//增加京东聚合支付宝支付账号
                case (int)PayChannel.JdaWxPay: return this.JdaHeLiQrApplyAccount;//增加京东聚合微信支付账号
                default: return null;
            }
        }
    }
}
