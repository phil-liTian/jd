using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 收款账号返回体
    /// </summary>
    public class ReceiptAccountChannelModel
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
        /// 商户状态
        /// </summary>
        public ShopState ShopStatus { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 渠道收款账号
        /// </summary>
        public List<ReceiptAccountChannelDetail> ChannelAccounts { get; set; }
    }


    /// <summary>
    /// 渠道收款账号详情
    /// </summary>
    public class ReceiptAccountChannelDetail
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string  MerchantNo { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 商户类型名称
        /// </summary>
        public string MerchantTypeName { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string AccountBankName { get; set; }
        /// <summary>
        /// 银行帐号	 
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public MerchantState MerchantState { get; set; }

        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 超级管理员类型	 
        /// </summary>
        public string ContactTypeName { get; set; }
        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }
        /// <summary>
        /// 是否开通进件功能
        /// </summary>
        public bool IsAllowApplyMent { get; set; }

        /// <summary>
        /// 支持收款方式
        /// </summary>
        public List<int> SupportReceiptChannels { get; set; }
        /// <summary>
        /// 渠道扩展信息
        /// </summary>
        public string ChannelExtension { get; set; }

        /// <summary>
        /// 进件大类
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        /// 增开进件渠道
        /// </summary>
        public List<ApplyChannelType> AddtionalApplyChannels { get; set; }
    }

    /// <summary>
    /// 京东聚合渠道扩展信息详情
    /// </summary>
    public class JdaExtensionDetail
    {
        /// <summary>
        /// 白条验证状态
        /// </summary>
        public JdAVerifyState WhiteBillVerifyState { get; set; }
        /// <summary>
        /// 合利宝码付验证状态
        /// </summary>
        public JdAVerifyState HeLiQrVerifyState { get; set; }
        /// <summary>
        /// 合利宝Pos验证状态
        /// </summary>
        public JdAVerifyState HeLiPosVerifyState { get; set; }
        /// <summary>
        /// 商户进件类型
        /// </summary>
        public ShopApplyType ApplyType { get; set; }
    }
}