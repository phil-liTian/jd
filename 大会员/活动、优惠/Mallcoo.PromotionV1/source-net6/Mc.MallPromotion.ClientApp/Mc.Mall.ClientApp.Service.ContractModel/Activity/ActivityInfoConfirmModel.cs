using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 信息确认页返回实体
    /// </summary>
    public class ActivityInfoConfirmModel
    {
        /// <summary>
        ///活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        ///活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 活动图片  大图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 活动图片  小图
        /// </summary>
        public string PhotoSmall { get; set; }
        /// <summary>
        /// 是否多场次
        /// </summary>
        public bool IsMultiSession { get; set; }

        /// <summary>
        /// 场次类型
        /// </summary>
        public PromotionSessionType SessionType { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 需支付现金
        /// </summary>
        public double PayAmount;

        /// <summary>
        /// 扣减的积分值，与IsDeductionBonus组合使用（正数）
        /// </summary>
        public double DeductionBonus { get; set; }

        #region V3
        /// <summary>
        /// 选择的场次信息集合
        /// </summary>
        public List<SessionComfirm> SessionComfirmList { get; set; }
        #endregion

        #region 实名认证
        /// <summary>
        /// 真实姓名
        /// </summary>
        public List<RealNameModel> RealNameList { get; set; }
        #endregion
        /// <summary>
        /// 是否展示防刷验证
        /// </summary>
        public bool IsShowAntiBrushing { get; set; }
        /// <summary>
        /// 验证码图片
        /// </summary>
        public string CodeImage { get; set; }
        /// <summary>
        /// 验证码图片GUID
        /// </summary>
        public string ImageKeyword { get; set; }

        /// <summary>
        /// 是否启用滑块验证
        /// </summary>
        public bool IsEnableSliderVerification { get; set; }

        /// <summary>
        /// 是否隐藏免费报名提示
        /// </summary>
        public bool IsHideFeeTip { get; set; }
        public long? CategoryID { get; set; }
        public long? SubCategoryID { get; set; }

    }

    public class SessionComfirm
    {
        /// <summary>
        /// 场次名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 场次开始
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 入场开始时间
        /// </summary>
        public DateTime EnterStartTime { get; set; }

        /// <summary>
        /// 入场结束时间
        /// </summary>
        public DateTime EnterEndTime { get; set; }

    }

    public class ActivityInfoConfirmResponse : ResponseModel<ActivityInfoConfirmModel>
    {

    }
    /// <summary>
    /// 实名
    /// </summary>
    public class RealNameModel
    {
        /// <summary>
        /// 场次id
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 真实姓名显示名称
        /// </summary>
        public string RealNameKey { get; set; }
        /// <summary>
        /// 身份证号显示名称
        /// </summary>
        public string IDCardKey { get; set; }
    }
    /// <summary>
    /// 真实姓名值对象
    /// </summary>
    public class RealNameValueModel
    {
        /// <summary>
        /// 场次id
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 真实姓名显示名称
        /// </summary>
        public string RealNameValue { get; set; }
        /// <summary>
        /// 身份证号显示名称
        /// </summary>
        public string IDCardValue { get; set; }
    }

    public class SessionRealNameModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 索引
        /// </summary>
        public int Index { get; set; }
    }

}
