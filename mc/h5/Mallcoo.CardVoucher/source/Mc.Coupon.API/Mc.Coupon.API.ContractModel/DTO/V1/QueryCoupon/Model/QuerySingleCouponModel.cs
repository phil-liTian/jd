using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询单券基本信息的接口
    /// </summary>
    public class QuerySingleCouponModel
    {
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板名称
        /// </summary>
        public string CardVoucherRuleName { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商场ID
        /// </summary>
        public long OperatorMallID { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }


        //add 猫管家券码撤销核销check

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 券有效期
        /// </summary>
        public string CouponDesc { get; set; }

        /// <summary>
        /// 使用时段
        /// </summary>
        public string UsePartTime { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }
    }
}
