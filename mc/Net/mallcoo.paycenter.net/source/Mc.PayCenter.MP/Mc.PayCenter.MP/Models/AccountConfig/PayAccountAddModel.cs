using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 添加支付账号参数模型
    /// </summary>
    public class PayAccountAddModel
    {
        public string Id { get; set; }
        public string AccountName { get; set; }
        public long ProjectId { get; set; }
        public AccountType AccountType { get; set; }
        public long MallId { get; set; }
        public int AppId { get; set; }
        public List<RouteParamer> Paramers { get; set; }
        public PayAccountGroup AccountGroup { get; set; }
        public long RuleId { get; set; }
        public string WxMpCert { get; set; }
        public string WxOpenCert { get; set; }
        public string UnionCert { get; set; }
        public string WxMinCert { get; set; }
        public string JdCert { get; set; }
        /// <summary>
        /// 京东无感api证书
        /// </summary>
        public string JdNoSecApiCert { get; set; }
        /// <summary>
        /// 京东无感代付证书
        /// </summary>
        public string JdNoSecAgreeMentCert { get; set; }

        /// <summary>
        /// 江苏银行商户私有证书
        /// </summary>
        public string JsbPrivateCert { get; set; }
        /// <summary>
        ///江苏银行一码付银行公钥证书 
        /// </summary>
        public string JsbBankPubCert { get; set; }

        /// <summary>
        /// 卓悦汇微信小程序支付私钥
        /// </summary>
        public string InJoyWxMinPrivateCert { get; set; }
        /// <summary>
        ///卓悦汇微信小程序支付公钥 
        /// </summary>
        public string InJoyWxMinPublicCert { get; set; }
        /// <summary>
        ///云闪付商户私钥
        /// </summary>
        public string YsfMinPrivateCert { get; set; }
        /// <summary>
        ///云闪付银联公钥 
        /// </summary>
        public string YsfMinMinPublicCert { get; set; }

        public long ServiceAccountId { get; set; }
        public long MinServiceAccountId { get; set; }


        public List<CommonPayAccountAddModel> CommonPayAccountList { get; set; }

        public PayAccountConfig ToConfig()
        {
            var config = new PayAccountConfig
            {
                ID = GeneraterId(),
                AccountType = AccountType,
                AccountGroup = AccountGroup,
                AppId = AppId,
                DisplayName = AccountName,
                MallId = MallId,
                Paramers = Paramers,
                ProjectId = ProjectId,
                RuleId = RuleId,
                Version = 0,
            };
            return config;
        }
        /// <summary>
        /// 根据规则生成ID
        /// </summary>
        /// <returns></returns>
        private string GeneraterId()
        {
            //如果是编辑，并且不是自定义账号，则ID是固定的，如果更改了参数数值，则直接重新生成新的ID
            if (!string.IsNullOrEmpty(Id) && AccountType != AccountType.Customer)
                return Id;
            switch (AccountType)
            {
                case AccountType.Mallcoo:
                    return $"Mallcoo_{StringUtils.RandomString(4)}";
                case AccountType.Project:
                    return $"Project_{ProjectId}_{StringUtils.RandomString(4)}";
                case AccountType.Mall:
                    return $"Mall_{MallId}";
                case AccountType.MallApp:
                    return $"MallApp_{MallId}_{AppId}";
            }
            var sb = new StringBuilder();
            sb.Append($"{MallId}_{AppId}_{RuleId}_");
            foreach (var item in Paramers)
            {
                sb.Append($"{item.Name}{item.ParamValue}_");
            }
            return sb.ToString().TrimEnd('_');
        }
    }

    /// <summary>
    /// 支付账号参数实体
    /// </summary>
    public class CommonPayAccountParamsModel
    {
        /// <summary>
        /// 参数标记
        /// </summary>
        public string ParamsLabel { get; set; }
        /// <summary>
        /// 参数值
        /// </summary>
        public string ParamsValue { get; set; }
        /// <summary>
        /// 参数数据类型
        /// </summary>
        public ParamsSourceType ParamsSourceType { get; set; }

        /// <summary>
        /// 参数使用类型
        /// </summary>
        public ParamsUseType ParamsUseType { get; set; }
    }

    /// <summary>
    /// 通用支付账号添加实体
    /// </summary>
    public class CommonPayAccountAddModel
    {
        /// <summary>
        /// 支付渠道数值
        /// </summary>
        public int ChannelId { get; set; }

        /// <summary>
        /// 参数子项
        /// </summary>

        public List<CommonPayAccountParamsModel> ParamsItems { get; set; }
    }
}