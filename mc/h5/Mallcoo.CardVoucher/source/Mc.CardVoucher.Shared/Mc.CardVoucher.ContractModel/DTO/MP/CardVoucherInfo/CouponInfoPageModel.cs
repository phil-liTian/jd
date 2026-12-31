using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 获取券明细分页列表接口 回参DTO
    /// </summary>
    public class CouponInfoPageModel
    {
        #region 券信息
        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID（券中心的模板ID）
        /// </summary>
        public long CouponCenterRuleID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool? IsThirdVCode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        #region 用户相关信息

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        #endregion

        #region 核销相关信息

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
        /// </summary>
        public CouponChangeChannelV2 VerificationSource { get; set; }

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

        #endregion

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 券平台类别（1：猫酷券）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 核销方版本ID
        /// </summary>
        public long VerifiRuleVersionID { get; set; }

        /// <summary>
        /// 第三方名称【一级渠道名称】
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public PutInLevelType PutInLevelType { get; set; }

        #endregion


        #region 券模板信息
        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }
        
        /// <summary>
        /// 是否开启口令验证[如果启用了微信券体系，没有此选项]
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        #region 停车券专用字段

        /// <summary>
        /// 抵用金额(元)
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)
        /// </summary>
        public long InsteadTime { get; set; }

        #endregion

        /// <summary>
        /// 兑换说明
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明
        /// </summary>
        public string YouHuiInfo { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }
        #endregion

        /// <summary>
        /// 发券渠道描述
        /// </summary>
        public string PICName { get; set; }

        #region 转赠配置
        /// <summary>
        /// 是否支持转赠（true：支持，false：不支持）
        /// </summary>
        public bool IsDonation { get; set; }
        /// <summary>
        /// 可转赠次数
        /// </summary>
        public int DonationCount { get; set; }
        #endregion
    }
}
