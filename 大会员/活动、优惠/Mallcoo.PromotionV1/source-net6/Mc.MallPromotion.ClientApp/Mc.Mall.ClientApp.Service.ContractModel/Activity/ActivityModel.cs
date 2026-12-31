using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{

    #region 查询参数

    /// <summary>
    /// 活动详细参数 (PromotionRequest)
    /// </summary>
    public class ActivityRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// (活动、优惠)ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 可选参数，如果没传，则代码未登陆
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 版本2，代表多场次多人次
        /// </summary>
        public int Version { get; set; }
    }
    #endregion

    #region 返回实体

    /// <summary>
    /// 详细返回实体
    /// </summary>
    public class ActivityResponse : ResponseModel<ActivityModel> { }

    /// <summary>
    /// 活动详情返回实体
    /// </summary>
    public class ActivityModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 1.猫酷  2.集团
        /// </summary>
        public int CouponSysType { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 付费会员名称
        /// </summary>
        public string VipCardName { get; set; }

        /// <summary>
        /// 是否需要付费会员
        /// </summary>
        public bool IsIncludeVipCard { get; set; }

        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public bool IsOpenMemberPrice { get; set; }

        /// <summary>
        /// 会员优惠价列表
        /// </summary>
        public List<MemberPriceItemModel> MemberPriceList { get; set; }

        /// <summary>
        /// 活动地址
        /// </summary>
        public string ActAddress { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 有序活动头图，首张同步为 Photo
        /// </summary>
        public List<string> Photos { get; set; } = new List<string>();

        /// <summary>
        /// 活动筛选标签，按排序值降序返回，未配置时为空数组
        /// </summary>
        public List<string> ActSelLabels { get; set; } = new List<string>();

        /// <summary>
        /// 用户身份（公寓、办公），返回中文名称，未配置时为空数组
        /// </summary>
        public List<string> UserIdentityList { get; set; } = new List<string>();

        /// <summary>
        /// 是否自动轮播活动头图
        /// </summary>
        public bool IsSupportCarousel { get; set; } = false;

        /// <summary>
        /// 自动轮播间隔（秒）：1、3、5、10
        /// </summary>
        public int CarouselFrequency { get; set; } = 3;

        /// <summary>
        /// 活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }

        #region 详细时使用

        /// <summary>
        /// 活动详情图文
        /// </summary>
        public List<ActArticleModel> ProArticleModelList { get; set; }

        /// <summary>
        /// 活动详情图文（富文本框）
        /// </summary>
        public string Article { get; set; }

        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        /// 是否需要绑定手机号
        /// </summary>
        public bool IsBindMobile { get; set; }

        /// <summary>
        /// 是否需要扣减积分
        /// </summary>
        public bool IsDeductionBonus { get; set; }

        /// <summary>
        /// 扣减的积分值，与IsDeductionBonus组合使用（正数）
        /// </summary>
        public double DeductionBonus { get; set; }

        /// <summary>
        /// 是否是多场次
        /// </summary>
        public bool IsMultiSession { get; set; }

        /// <summary>
        /// 场次类型
        /// </summary>
        public PromotionSessionType SessionType { get; set; }

        /// <summary>
        /// 是否需要报名费
        /// </summary>
        public bool IsNeedFee { get; set; }

        /// <summary>
        /// 是否隐藏免费报名提示
        /// </summary>
        public bool IsHideFeeTip { get; set; }

        /// <summary>
        /// 报名费用
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 是否需要填写报名信息（RI：registration information）
        /// </summary>
        public bool IsWriteRI { get; set; }

        /// <summary>
        /// 是否限制会员等级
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
        ///参与商场会员卡类型名称,逗号分隔
        /// </summary>
        public string MallCardTypeName { get; set; }

        /// <summary>
        ///总人数限制
        /// </summary>
        public int? TotalCountLimit { get; set; }

        /// <summary>
        /// 剩余人数
        /// </summary>
        public int? TotalSurplusCount { get; set; }

        /// <summary>
        /// 报名是否已经报满(True：已满；False：未满)
        /// </summary>
        public bool IsFulled { get; set; }
        /// <summary>
        /// 是否开启限制报名次数
        /// </summary>
        public bool? IsSignLimit { get; set; }
        /// <summary>
        /// 限制报名次数
        /// </summary>
        public int? SignLimitCount { get; set; }
        /// <summary>
        /// 是否已经报名
        /// </summary>
        public bool IsSignUp { get; set; }

        /// <summary>
        /// 报名审核状态（null表示不需要审核）
        /// </summary>
        public AuditStatus? AuditStatus { get; set; }

        /// <summary>
        /// 是否已支付
        /// </summary>
        public bool IsPayMent { get; set; }

        /// <summary>
        /// 是否已收藏当前活动（用户登录时根据收藏表是否存在记录判定；未登录为 false）
        /// </summary>
        public bool IsFavorite { get; set; } = false;

        /// <summary>
        /// 报名成功后领取的券ID（若没有成功则为0）
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string Vcode { get; set; }

        /// <summary>
        /// 是否已经开通会员
        /// </summary>
        public bool IsMallCard { get; set; }
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public long MemberTypeID { get; set; }

        /// <summary>
        /// 当前会员积分（真实积分）
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 报名人数
        /// </summary>
        public long SignCount { get; set; }
        /// <summary>
        /// 已报名人数
        /// </summary>
        public long RegistrantsQuantity { get; set; }

        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSignUp { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string Pact { get; set; }

        /// <summary>
        /// 优惠券列表
        /// </summary>
        public List<DiscountModel> DisCountList { get; set; }

        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime SignStartTime { get; set; }

        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime SignEndTime { get; set; }

        #endregion

        #region 分享

        /// <summary>
        /// 是否可以分享优惠连接
        /// </summary>
        public bool CanWeixinShare { get; set; }

        /// <summary>
        /// 分享图片
        /// </summary>
        public string SharePhoto { get; set; }

        /// <summary>
        /// 转发标题
        /// </summary>
        public string ShareTitle { get; set; }

        /// <summary>
        /// 转发内容
        /// </summary>
        public string ShareContent { get; set; }

        #endregion

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        ///展示开始时间
        /// </summary>
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        ///展示结束时
        /// </summary>
        public DateTime? ShowEndTime { get; set; }


        #region 优惠的会员领取限制
        public MemberLimit MemberLimit { get; set; }
        #endregion

        #region 场次判断

        /// <summary>
        /// 用户是否有未报名的场次【true:有；false:没有】
        /// </summary>
        public bool IsUserNotSign { get; set; }

        /// <summary>
        /// 报名已经报满【true:已报满；false:未报满】
        /// </summary>
        public bool IsSessionSignFull { get; set; }

        /// <summary>
        /// 场次时间结束【true:已结束；false:未结束】
        /// </summary>
        public bool IsSessionTimeEnd { get; set; }
        /// <summary>
        /// 用户已报名的场次数量
        /// </summary>
        public int SignedSessionCount { get; set; }
        /// <summary>
        /// 用户是否已达报名次数上限
        /// </summary>
        public bool IsUserSignLimit { get; set; }
        #endregion

        /// <summary>
        /// 是否隐藏活动名额
        /// </summary>
        public bool IsHideActivityQuota { get; set; }

        /// <summary>
        /// 状态【1、即将开始；2、正常(立即报名)；3、报名已截止；4、活动已结束；5、已报满；6、已达报名次数上限；
        ///       7、查看券详细；8、查看订单列表（仅多场次用到）;9、查看订单详细（非多场次用到）；10、积分不足；
        ///       0、不需要报名】
        /// </summary>
        public int AnotherStatus { get; set; }
        /// <summary>
        /// 场次ID+订单ID+活动ID，待审核时可以跳转到订单详细
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 订单ID+场次ID+活动ID，待审核时可以跳转到订单详细
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 是否满足优惠核心
        /// </summary>
        public bool IsSatisfyDiscount { get; set; } = true;
        /// <summary>
        /// 优惠核心错误描述信息
        /// </summary>
        public string DiscountDesc { get; set; }
        /// <summary>
        /// 最新5个报名数据
        /// </summary>
        public List<string> AvatarList { get; set; }
        /// <summary>
        /// 是否显示报名提醒按钮[活动消息通知功能优化-7559]
        /// </summary>
        public bool IsShowSignRemindBtn { get; set; } = false;
        /// <summary>
        /// 是否显示活动开始提醒按钮[活动消息通知功能优化-7559]
        /// </summary>
        public bool IsShowActivityRemindBtn { get; set; } = false;
        #region 小程序分享
        /// <summary>
        /// 是否支持小程序分享(默认支持)
        /// </summary>
        public bool IsSupportAppletShare { get; set; } = true;
        /// <summary>
        /// 分享图片
        /// </summary>
        public string appletShareImg { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        public string appletShareTitle { get; set; }
        /// <summary>
        /// 分享内容
        /// </summary>
        public string appletShareContent { get; set; }

        #endregion
        /// <summary>
        /// 是否开启了防刷验证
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
        /// 是否开启了滑块验证码（分类级开关，以活动所属一级分类为准）
        /// </summary>
        public bool IsEnableSliderVerification { get; set; }
        /// <summary>
        /// 视频地址
        /// </summary>
        public string VideoUrl { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();
        /// <summary>
        /// 一级分类
        /// </summary>
        public long? CategoryID { get; set; }
        public string CategoryName { get; set; }
        public long? SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsUseDaySeesionLimit { get; set; } = false;
        /// <summary>
        /// 单日场次限制
        /// </summary>
        public int DayCycleSessionLimit { get; set; }
        /// <summary>
        /// 单日人次限制
        /// </summary>
        public int DayCyclePersionLimit { get; set; }
        /// <summary>
        /// 不可用原因
        /// </summary>
        public string DisabledReason { get; set; }
    }



    /// <summary>
    /// 活动详情图文
    /// </summary>
    public class ActArticleModel
    {
        /// <summary>
        /// 图文内容
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImgUrl { get; set; }
    }


    #endregion

    #region 消息通知入参
    /// <summary>
    /// 报名提醒入参
    /// </summary>
    public class SignRemindRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 授权ID
        /// </summary>
        public string AuthApplyID { get; set; }
    }

    /// <summary>
    /// 开始提醒入参
    /// </summary>
    public class ActivityStartRemindRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 授权ID
        /// </summary>
        public string AuthApplyID { get; set; }
    }
    #endregion

    #region 需要提醒的集合
    /// <summary>
    /// 需要提醒的集合
    /// </summary>
    public class RemindModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime EnterStartTime { get; set; }
        /// <summary>
        ///次数
        /// </summary>
        public int Count { get; set; }
    }
    #endregion

    #region 查询数据
    public class InformationRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// (活动、优惠)ID
        /// </summary>
        public long PromotionID { get; set; }
    }
    public class InformationResponse : ResponseModel<InformationModel> { }
    /// <summary>
    /// 详细
    /// </summary>
    public class InformationModel
    {
        public string Name { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

    }
    #endregion

    #region 防刷验证
    public class GetVCodeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    /// <summary>
    /// 验证码
    /// </summary>
    public class GetVCodeResponse : ResponseModel<GetVCodeModel> { }

    public class GetVCodeModel
    {
        /// <summary>
        /// 验证码图片
        /// </summary>
        public string CodeImage { get; set; }
        /// <summary>
        /// 验证码图片GUID
        /// </summary>
        public string ImageKeyword { get; set; }
    }
    #endregion
}
