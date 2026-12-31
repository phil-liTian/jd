using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 渠道签约信息返回参数
    /// </summary>
    public class ChannelVerifyInfoResponse : ResponseModel<ChannelVerifyInfoModel>
    {


    }
    /// <summary>
    /// 渠道验证信息返回模板
    /// </summary>
    public class ChannelVerifyInfoModel
    {
        /// <summary>
        /// 验证信息
        /// </summary>
        public string VerifyInfo { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
    }

    /// <summary>
    /// 京东打款验证信息返回参数
    /// </summary>
    public class JdAVerifyInfoModel
    {
        /// <summary>
        /// 银行名称（开户银行）
        /// </summary>
        public string BankName { get; set; }
        /// <summary>
        /// 银行账户名称(开户名称)
        /// </summary>
        public string BankAccountName { get; set; }

        /// <summary>
        /// 银行账户卡号
        /// </summary>
        public string BankAccountNum { get; set; }
        /// <summary>
        /// 账户验证截止时间
        /// </summary>
        public string VerifyExpireTime { get; set; }
    }
    /// <summary>
    /// 电商收付通打款验证信息
    /// </summary>
    public class WxVerifyInfoModel
    {
        /// <summary>
        /// 法人验证链接获取签约地址
        /// </summary>
        public string QrUrl { get; set; }
        /// <summary>
        /// 法人
        /// </summary>
        public string LegalPerson { get; set; }

        /// <summary>
        /// 注册商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// 账户验证截止时间
        /// </summary>
        public string VerifyExpireTime { get; set; }

        /// <summary>
        /// 付款户名	
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 付款卡号	
        /// </summary>
        public string AccountNo { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 需要汇款的金额(单位：分)。	
        /// </summary>
        public decimal PayAmount { get; set; }

        /// <summary>
        /// 收款卡号		
        /// </summary>
        public string DestinationAccountNumber { get; set; }
        /// <summary>
        /// 收款户名		
        /// </summary>
        public string DestinationAccountName { get; set; }

        /// <summary>
        /// 开户银行		
        /// </summary>
        public string DestinationAccountBank { get; set; }
        /// <summary>
        /// 省市信息		
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 备注信息		
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 汇款截止时间		
        /// </summary>
        public string Deadline { get; set; }
    }
}