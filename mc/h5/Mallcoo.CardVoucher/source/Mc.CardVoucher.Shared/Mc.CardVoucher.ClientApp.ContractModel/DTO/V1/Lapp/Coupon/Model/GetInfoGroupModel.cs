using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 根据发券订单/券码集合，获取对应的券信息整合 回参
    /// </summary>
    public class GetInfoGroupModel
    {
        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }
        
        /// <summary>
        /// 券基本信息集合
        /// </summary>
        public List<GetInfoGroupCoupon> GetInfoGroupCouponList { get; set; }

        /// <summary>
        /// 展示类型
        /// </summary>
        public CouponShowType ShowType { get; set; }

        /// <summary>
        /// 券Logo集合
        /// </summary>
        public List<string> LogoList { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        #region 券适用业务
        /// <summary>
        /// 是否全部业务都支持（true：全部业务都支持核销）
        /// </summary>
        public bool IsAllApplyBusiness { get; set; }

        /// <summary>
        /// 支持核销的业务渠道集合
        /// </summary>
        public List<CouponChangeChannelV2> ApplyChannelList { get; set; }
        #endregion

        /// <summary>
        /// 可使用的券数量
        /// </summary>
        public int NormalCount { get; set; }

        /// <summary>
        /// 总的券数量
        /// </summary>
        public int SumCount { get; set; }

        /// <summary>
        /// 是否开启口令核销
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
        /// </summary>
        public bool IsPartTimeUse { get; set; }
    }
}
