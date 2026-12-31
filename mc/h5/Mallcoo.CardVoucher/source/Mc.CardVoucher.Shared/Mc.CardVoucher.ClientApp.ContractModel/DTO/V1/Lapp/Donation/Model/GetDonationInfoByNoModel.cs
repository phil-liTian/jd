using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Donation
{
    /// <summary>
    /// 获取指定转赠信息 接口回参
    /// </summary>
    public class GetDonationInfoByNoModel
    {
        #region 转赠记录相关信息
        /// <summary>
        /// 转赠标识号
        /// </summary>
        public string DonationNo { get; set; }

        #region 赠与人
        /// <summary>
        /// 赠与人UID
        /// </summary>
        public long BestowUserID { get; set; }

        /// <summary>
        /// 赠与人姓名[CardVoucherInfo.UserName]
        /// </summary>
        public string BestowName { get; set; }

        /// <summary>
        /// 赠与人手机号[CardVoucherInfo.Mobile]
        /// </summary>
        public string BestowMobile { get; set; }
        #endregion

        #region 受赠人
        /// <summary>
        /// 赠与人UID
        /// </summary>
        public long AcceptUserID { get; set; }

        /// <summary>
        /// 赠与人姓名
        /// </summary>
        public string AcceptName { get; set; }

        /// <summary>
        /// 赠与人手机号
        /// </summary>
        public string AcceptMobile { get; set; }
        #endregion

        /// <summary>
        /// 受赠领取时间
        /// </summary>
        public DateTime AcceptTime { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        public DonationState DonationState { get; set; }

        #endregion

        #region 其它信息

        #region 商场信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo { get; set; }
        #endregion

        #region 用户信息
        /// <summary>
        /// 用户头像
        /// </summary>
        public string BestowLogo { get; set; }

        /// <summary>
        /// 当前用户是否已登陆
        /// </summary>
        public bool IsLogin { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 对应券相关信息
        /// </summary>
        public DonationCouponInfoModel DonationCouponInfo { get; set; }
    }

    /// <summary>
    /// 转赠对应券相关信息Model
    /// </summary>
    public class DonationCouponInfoModel
    {
        #region 券模板表数据
        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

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
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券类型描述
        /// </summary>
        public string TypeDesc { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShopEntity> JoinShopList { get; set; }
        #endregion

        #region 券表数据
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidityPeriodDesc { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }
        #endregion
    }
}
