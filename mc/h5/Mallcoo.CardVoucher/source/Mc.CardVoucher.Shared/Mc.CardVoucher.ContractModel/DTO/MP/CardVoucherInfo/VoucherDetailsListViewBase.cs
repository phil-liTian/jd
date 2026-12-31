using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 券明细列表查询实体基类
    /// </summary>
    public class VoucherDetailsListViewBase
    {
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long ID { get; set; }

        #region 券模板编号及ID 相关查询条件
        /// <summary>
        /// 商场券模板编号
        /// </summary>
        public string RuleNO { get; set; }

        /// <summary>
        /// 商场券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 集团券模板编号
        /// </summary>
        public string GroupRuleNo { get; set; }

        /// <summary>
        /// 集团券模板ID
        /// </summary>
        public long GroupRuleID { get; set; }
        #endregion

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 渠道ID集合【渠道分类】
        /// </summary>
        public List<long> PutInChannelIDs { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        #region 用户相关信息

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        #endregion

        /// <summary>
        /// 创建时间开始（发券时间）
        /// </summary>
        public DateTime? CreateTimeBegin { get; set; }

        /// <summary>
        /// 创建时间开始（发券时间）
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }

        /// <summary>
        /// 核销时间开始
        /// </summary>
        public DateTime? OperatorTimeBegin { get; set; }
        /// <summary>
        /// 核销时间结束
        /// </summary>
        public DateTime? OperatorTimeEnd { get; set; }

        /// <summary>
        /// 删除时间开始
        /// </summary>
        public DateTime? DelTimeBegin { get; set; }
        /// <summary>
        /// 删除时间结束
        /// </summary>
        public DateTime? DelTimeEnd { get; set; }

        /// <summary>
        /// 过期时间开始
        /// </summary>
        public DateTime? OverdueTimeBegin { get; set; }
        /// <summary>
        /// 过期时间结束
        /// </summary>
        public DateTime? OverdueTimeEnd { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 领取时间开始
        /// </summary>
        public DateTime? ReceiveTimeBegin { get; set; }
        /// <summary>
        /// 领取时间结束
        /// </summary>
        public DateTime? ReceiveTimeEnd { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】集合
        /// </summary>
        public List<string> TraceIDs { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】集合
        /// </summary>
        public List<string> BussinessIDs { get; set; }

        /// <summary>
        /// 第三方ID【一级渠道ID】集合
        /// </summary>
        public List<string> ThirdPartyIDs { get; set; }

        /// <summary>
        /// 第三方名称【一级渠道名称】
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】集合
        /// </summary>
        public List<string> ThirdPartyItemIDs { get; set; }

        /// <summary>
        /// 操作对象【核销人】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 券渠道（猫酷券、微信券、……）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 核销方
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 生效时间【开始】
        /// </summary>
        public DateTime? EnableTimeBegin { get; set; }

        /// <summary>
        /// 生效时间【结束】
        /// </summary>
        public DateTime? EnableTimeEnd { get; set; }

        /// <summary>
        /// 核销业务
        /// </summary>
        public CouponChangeChannelV2 VerificationSource { get; set; }

        /// <summary>
        /// 核销对象集合（核销 商场ID 或 商户ID）
        /// </summary>
        public List<long> OperatorMallOrShopIDList { get; set; }

        /// <summary>
        /// 适用商场ID集合
        /// </summary>
        public List<long> JoinMallIDList { get; set; }

        /// <summary>
        /// 发券商场ID集合
        /// </summary>
        public List<long> SendMallIDList { get; set; }

        /// <summary>
        /// 核销商场ID集合
        /// </summary>
        public List<long> OperatorMallIDIDList { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public PutInLevelType PutInLevelType { get; set; }

        /// <summary>
        /// 当前后台层级
        /// </summary>
        public MPLevelType MPLevelType { get; set; }

        /// <summary>
        /// 所属方类别（查询用）
        /// </summary>
        public BlevelType BlevelType { get; set; }

        /// <summary>
        /// 是否支持转赠（null：全部，true：支持，false：不支持）
        /// </summary>
        public bool? IsDonation { get; set; }

        /// <summary>
        /// 组合搜索
        /// </summary>
        public string Combination { get; set; }

        /// <summary>
        /// 显示条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }
    }
}
