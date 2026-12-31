using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{

    public class ChannelReceiptAccountResponse : ResponseModel<ChannelReceiptAccountModel>
    {

    }


    public class ChannelReceiptAccountModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopState ShopStatus { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyMentChannel ApplyMentChannel { get; set; }
        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 微信商户状态
        /// </summary>
        public MerchantState WxMerchantState { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }


        /// <summary>
        /// 超级管理员类型	 
        /// </summary>
        public ContactType ContactType { get; set; }
        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 开户银行		 
        /// </summary>
        public BankType AccountBank { get; set; }
        /// <summary>
        /// 银行帐号	account_number	 
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 是否开通进件功能
        /// </summary>
        public bool IsAllowApplyMent { get; set; }
    }
}