using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    public class ShopAccountRecordModel
    {
        /// <summary>
        /// 商场
        /// </summary>
        public long ID { get; set; }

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
        /// 微信进件主体类型
        /// </summary>
        public string WxOrgTypeDesc { get; set; }
        /// <summary>
        /// 微信进件状态
        /// </summary>
        public ApplyMentStatus WxApplyMentStatus { get; set; }
        /// <summary>
        /// 微信商户号
        /// </summary>
        public string WxMchId { get; set; }
        /// <summary>
        /// 微信商圈收付通收款账号类型
        /// </summary>
        public string WxbCirclePayAccountTypeDesc { get; set; }
        /// <summary>
        /// 微信商圈收付通账号状态
        /// </summary>
        public ApplyMentStatus WxbCircleApplyMentStatus { get; set; }
        /// <summary>
        /// 微信商圈收付通收款商户号
        /// </summary>
        public string WxbCricleMchId { get; set; }


        /// <summary>
        /// 聚合进件主体类型
        /// </summary>
        public string JdaOrgTypeDesc { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string JdaCustomerNum { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string JdaShopNum { get; set; }
        /// <summary>
        /// 白条进件状态
        /// </summary>
        public ApplyMentStatus WhiteBillApplyMentStatus { get; set; }
        /// <summary>
        /// 白条商户号
        /// </summary>
        public string WhiteBillMchId { get; set; }
        /// <summary>
        /// 商户承担息费
        /// </summary>
        public bool MerchantFee { get; set; }

        /// <summary>
        /// 码付进件状态
        /// </summary>
        public ApplyMentStatus QrApplyMentStatus { get; set; }

        /// <summary>
        /// Pos进件状态
        /// </summary>
        public ApplyMentStatus PosApplyMentStatus { get; set; }

        /// <summary>
        /// 通联支付 商户号
        /// </summary>
        public string AllInPayMchId { get; set; }

        /// <summary>
        /// 通联支付 状态
        /// </summary>
        public ApplyMentStatus AllInPayApplyMentStatus { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopState ShopStatus { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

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
        /// 是否允许重置进件
        /// </summary>
        public bool IsAllowReset { get; set; }
        /// <summary>
        /// 是否展示境外主体信息
        /// </summary>
        public bool IsShowBusinessInfo { get; set; }

    }
}
