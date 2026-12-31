using Mc.MemberPro.ContractModel.ClientApp.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;

namespace Mc.MemberPro.ContractModel.ClientApp.Order
{
    /// <summary>
    /// 确认购买页面 出参DTO
    /// </summary>
    public class OrderConfirmModel
    {
        /// <summary>
        /// 付费会员名称/标题（例：超级会员）
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 卡级信息
        /// </summary>
        public List<CardLevel> CardLevelList { get; set; }

        /// <summary>
        /// 付费会员购买/续费页头图
        /// </summary>
        public string PageBuyPhoto { get; set; }
        /// <summary>
        /// 付费会员购买/续费页跳转链接
        /// </summary>
        public string PageBuyUrl { get; set; }

        /// <summary>
        /// 当前是否允许续费（true：允许续费，false：不允许续费）
        /// </summary>
        public bool NowRebuyDayBeforeExpired { get; set; }

        /// <summary>
        /// 允许使用券优惠
        /// </summary>
        public bool AllowCoupon { get; set; }

        /// <summary>
        /// 到期前多少天内允许续费
        /// </summary>
        public int RebuyDayBeforeExpired { get; set; }

        /// <summary>
        /// 当前是否允许到期前变更付费会员卡等级
        /// </summary>
        public bool NowExchangeCardBeforeExpired { get; set; }

        /// <summary>
        /// 当前允许变更付费会员卡级时，是否在可变更日期区间
        /// </summary>
        public bool NowExchangeCardUnderPeriod { get; set; }

        /// <summary>
        /// 当前卡级是否支持切换卡级补偿，true 补偿 ；false 不补偿
        /// </summary>
        public bool IsExchangeCompensate { get; set; }

        /// <summary>
        /// 支持切换到的卡等级ID集合
        /// </summary>
        public List<long> ExchangeCardList { get; set; }

        /// <summary>
        /// 到期前多少天内允许变更卡级
        /// </summary>
        public int ExchangeDayBeforeExpired { get; set; }

        /// <summary>
        /// 购买协议默认勾选
        /// </summary>
        public bool AgreementSelected { get; set; }

        /// <summary>
        /// 付费会员协议名
        /// </summary>
        public string AgreementName { get; set; }

        #region 实名认证相关信息
        /// <summary>
        /// 是否需要实名认证
        /// </summary>
        public bool IsCheckIdCard { get; set; }

        /// <summary>
        /// 实名认证配置类型
        /// </summary>
        public CheckIdCardType CheckIdCardType { get; set; }

        /// <summary>
        /// 绑定的身份证号
        /// </summary>
        public string BindIDNumber { get; set; }

        /// <summary>
        /// 绑定的真实姓名（与“身份证号”对应）
        /// </summary>
        public string BindRealName { get; set; }
        #endregion

        /// <summary>
        /// 购买页显示兑换码入口
        /// </summary>
        public bool IsShowRedeemConfirm { get; set; }

        /// <summary>
        /// 是否兑换码兑换
        /// </summary>
        public bool IsRedeemCode { get; set; }

        /// <summary>
        /// 兑换码内容
        /// </summary>
        public string RedeemCodeTitle { get; set; }

        /// <summary>
        /// 兑换码
        /// </summary>
        public string RedeemCode { get; set; }

        /// <summary>
        /// 兑换码对应规格ID
        /// </summary>
        public long RedeemSkuID { get; set; }

        /// <summary>
        /// 当前使用中的卡等级ID
        /// </summary>
        public long CardLevelID { get; set; }

        /// <summary>
        /// 当前使用中的卡等级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 当前卡级剩余补偿金额
        /// </summary>
        public Decimal RemainMoney { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderConfirmModel()
        {
            IsRedeemCode = false;//默认为非兑换码兑换
            ExchangeCardList = new List<long>();
        }
    }

    /// <summary>
    /// 获取价格规格 出参DTO
    /// </summary>
    public class GetPriceSpecModel
    {

        /// <summary>
        /// 价格规格列表
        /// </summary>
        public List<PriceSpec> PriceSpecList { get; set; }


        /// <summary>
        /// 卡内权益列表
        /// </summary>
        public List<PrivilegeOneModel> PrivilegeList { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public MemberPlusOperateType OperateType { get; set; }

    }
}
