using Mc.Mall.Entity;
using Mc.Mall.Entity.Common;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Request_Model
{
    /// <summary>
    /// 新增活动入参
    /// </summary>
    public class RegisterActivityRequest: RequestModel
    {
        /// <summary>
        /// 是否暂存
        /// </summary>
        public bool IsStaging { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        #region 基础信息
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 主分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 自定义分类名称(一级)
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 副分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 自定义分类名称(二级)
        /// </summary>
        public string SubCategoryName { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        ///活动结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        ///展示开始时间
        /// </summary>
        public string ShowStartTime { get; set; }
        /// <summary>
        ///展示结束时间
        /// </summary>
        public string ShowEndTime { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 活动详情（富文本框）
        /// </summary>
        public string Article { get; set; }
        /// <summary>
        /// 规则
        /// </summary>
        public string Pact { get; set; }
        /// <summary>
        /// 是否支持小程序分享
        /// </summary>
        public bool IsSupportShare { get; set; } = true;
        /// <summary>
        /// 小程序分享设置【WeixinRelay包含Photo、Title、Content】
        /// </summary>
        public WeixinRelay AppletRelay { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        #endregion

        #region 报名信息
        /// <summary>
        ///报名开始时间
        /// </summary>
        public string SignStartTime { get; set; }
        /// <summary>
        ///报名结束时间
        /// </summary>
        public string SignEndTime { get; set; }
        /// <summary>
        /// 场次类型 1|单场次 2|多场次 3|周期场次
        /// </summary>
        public PromotionSessionType SessionType { get; set; }
        /// <summary>
        /// 场次信息
        /// </summary>
        public List<SessionModel> SessionList { get; set; }
        /// <summary>
        /// 是否开启限制报名次数
        /// </summary>
        public bool IsSignLimit { get; set; } = false;
        /// <summary>
        /// 限制报名次数【用户最多可报名人次数】
        /// </summary>
        public int? SignLimitCount { get; set; }
        /// <summary>
        /// 单场次最多可报名次数【最大值等于限制报名次数】
        /// </summary>
        public int? SingleSignCount { get; set; }
        /// <summary>
        /// 是否限制会员等级【报名条件】
        /// </summary>
        public bool IsNeedCardType { get; set; }
        /// <summary>
        /// 是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
        /// </summary>
        public bool IsAllCardType { get; set; }
        /// <summary>
        ///参与商场会员卡类型ID
        /// </summary>
        public List<long> MallCardTypeIDList { get; set; }
        /// <summary>
        /// 商场会员卡类型名称
        /// </summary>
        public string MallCardTypeName { get; set; }
        /// <summary>
        /// 是否包含付费会员
        /// </summary>
        public bool IsIncludeVipCard { get; set; }
        /// <summary>
        /// 付费会员卡类型ID集合
        /// </summary>
        public List<long> VipCardTypeIDList { get; set; }
        /// <summary>
        /// 付费会员卡类型名称
        /// </summary>
        public string VipCardTypeName { get; set; }
        /// <summary>
        /// 报名是否需要费用【报名需要费用】
        /// </summary>
        public bool IsNeedFee { get; set; }
        /// <summary>
        /// 支付类型[0、免费；1、全积分；2、全金额；3、混合支付]
        /// </summary>
        public PromotionPayType PayType { get; set; }
        /// <summary>
        /// 总价
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 需支付现金
        /// </summary>
        public double PayAmount { get; set; }
        /// <summary>
        /// 扣减的积分值（正数）
        /// </summary>
        public double DeductionBonus { get; set; }
        /// <summary>
        /// 报名是否支持退款
        /// </summary>
        public bool IsSupportRefund { get; set; } = false;
        /// <summary>
        /// 退款截止日期类型【1、活动开始前多少小时；2、任意时段】
        /// </summary>
        public int RefundDateType { get; set; } = 0;
        /// <summary>
        /// 是否自动退[IsSupportRefund=true时有效]
        /// </summary>
        public bool IsAutoExpiredRefund { get; set; } = false;

        #endregion

        #region 券投放数据
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 券规则名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 卡券类型ID
        /// </summary>
        public int CVTypeID { get; set; }

        /// <summary>
        /// 卡券类型名称
        /// </summary>
        public string CVTypeName { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        #endregion

    }

    /// <summary>
    /// 场次信息
    /// </summary>
    public class SessionModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 场次日期（开始）
        /// </summary>
        public string SessionStartDate { get; set; }
        /// <summary>
        /// 场次日期（结束）
        /// </summary>
        public string SessionEndDate { get; set; }
        /// <summary>
        /// 场次开始时间
        /// </summary>
        public string SessionStartTime { get; set; }
        /// <summary>
        /// 场次结束时间
        /// </summary>
        public string SessionEndTime { get; set; }
        /// <summary>
        /// 入场开始时间
        /// </summary>
        public string EnterStartTime { get; set; }
        /// <summary>
        /// 入场结束时间
        /// </summary>
        public string EnterEndTime { get; set; }
        /// <summary>
        /// 总名额
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 操作了多少【ActID大于0时,操作库存填写】
        /// </summary>
        public int OperateCount { get; set; }
        /// <summary>
        /// 是否删除【ActID大于0时,操作库存填写】
        /// </summary>
        public bool IsDelete { get; set; }


    }
}
