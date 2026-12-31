using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class PromotionListModel
    {
        /// <summary>
        /// 查询分类 显示类型（true：图文模式，false：大图模式)
        /// </summary>
        public int PromotionDisplayStyle { get; set; }


        /// <summary>
        /// 日历背景图片【小程序使用】
        /// </summary>
        public string CalendarBgImg { get; set; }
        ///// <summary>
        /////  (活动、优惠)
        ///// </summary>
        //public List<PromotionModel> PromotionModelList { get; set; }

        /// <summary>
        ///  (活动、优惠)
        /// </summary>
        public List<PromotionLModel> PromotionModelList { get; set; }
    }

    public class PromotionListResponse : ResponseModel<PromotionListModel>
    {
    }

    /// <summary>
    /// (活动、优惠)（详情页使用）
    /// </summary>
    //public class PromotionModel : ResponseModel
    public class PromotionModel
    {
        /// <summary>用户身份（公寓、办公），返回中文名称；未配置时返回空列表</summary>
        public List<string> UserIdentityList { get; set; } = new List<string>();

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
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 小图专用
        /// </summary>
        public string PhotoSmall { get; set; }

        /// <summary>
        /// 活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }

        #region 详细时使用

        /// <summary>
        /// 不在活动列表中展示（true不展示，false才展示）
        /// </summary>
        public bool NotShowInList { get; set; }

        /// <summary>
        /// 活动详情图文
        /// </summary>
        public List<ProArticleModel> ProArticleModelList { get; set; }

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
        /// 报名是否已经报满(True：已满；False：未满)
        /// </summary>
        public bool IsFulled { get; set; }

        /// <summary>
        /// 是否已经报名
        /// </summary>
        public bool? IsSignUp { get; set; }

        /// <summary>
        /// 报名审核状态（null表示不需要审核）
        /// </summary>
        public AuditStatus? AuditStatus { get; set; }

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
        /// 当前会员积分（真实积分）
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 报名人数
        /// </summary>
        public long SignCount { get; set; }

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

        #region 优惠的会员领取限制
        public MemberLimit MemberLimit { get; set; }
        #endregion

        /// <summary>
        /// 版本2:新版本；其他老版本
        /// </summary>
        public int Version { get; set; }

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
        /// 视频地址
        /// </summary>
        public string VideoUrl { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();

    }

    /// <summary>
    /// 活动、优惠（列表页使用）
    /// </summary>
    public class PromotionLModel
    {
        public long ID { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 小图专用
        /// </summary>
        public string PhotoSmall { get; set; }

        /// <summary>
        /// 剩余可报名人数
        /// </summary>
        public long? RemainingCount { get; set; }

        /// <summary>
        /// 前三名报名人头像
        /// </summary>
        public string[] Avatars { get; set; }


        /// <summary>
        /// 活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        #region 新增活动分类数据
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 一级分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 二级分类名称
        /// </summary>
        public string SubCategoryName { get; set; }

        #endregion

        #region 定制返回排序权重和发布时间
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime PublishTime { get; set; }

        #endregion
        /// <summary>
        /// 活动是否需要报名
        /// </summary>
        public bool IsNeedSignUp { get; set; }
        /// <summary>
        /// 活动是否需要审核
        /// </summary>
        public bool IsAudit { get; set; }
        /// <summary>
        /// 活动已报名人数
        /// </summary>
        public long SignCount { get; set; }

        /// <summary>
        /// 失效数量
        /// </summary>
        public long ExpireCount { get; set; }

        /// <summary>
        /// 是否隐藏活动名额
        /// </summary>
        public bool IsHideSignCount { get; set; }

        /// <summary>
        /// 支付积分
        /// </summary>
        public double PayBonus { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 是否有剩余名额【仅适用有传入时间段的且是一天的 -- 定制】
        /// </summary>
        public bool IsHasSurplusSession { get; set; }
        /// <summary>
        /// 是否商户活动
        /// </summary>
        public bool IsShopActivity { get; set; }

        #region 星河集团定制 返回限制的会员卡名称
        /// <summary>
        /// 是否限制会员卡
        /// </summary>
        public bool IsCardTypeLimit { get; set; }
        /// <summary>
        /// 限制的卡名称
        /// </summary>
        public string CardName { get; set; }
        #endregion
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();
        /// <summary>
        /// 活动筛选标签，按配置 Sort 降序排列，未配置时返回空数组
        /// </summary>
        public List<string> ActSelLabels { get; set; } = new List<string>();
        /// <summary>
        /// 用户身份（公寓、办公），返回中文名称，未配置时为空数组
        /// </summary>
        public List<string> UserIdentityList { get; set; } = new List<string>();
        /// <summary>
        /// 头图
        /// </summary>
        public string HeadImage { get; set; }

        /// <summary>
        /// 活动地址
        /// </summary>
        public string ActAddress { get; set; }

    }

    /// <summary>
    /// 活动详情图文
    /// </summary>
    public class ProArticleModel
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

    /// <summary>
    /// (活动、优惠)详细参数
    /// </summary>
    public class PromotionRequest : RequestModel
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
    }

    /// <summary>
    /// 获取页面详细【传入的ID为加密后的数据】
    /// </summary>
    public class PromotionDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// (活动、优惠)ID
        /// </summary>
        public string PromotionID { get; set; }

        /// <summary>
        /// 可选参数，如果没传，则代码未登陆
        /// </summary>
        public string UserToken { get; set; }
    }

    public class PromotionResponse : ResponseModel<PromotionModel> { }

    /// <summary>
    /// 领券返回
    /// </summary>
    public class CouponResponseModel
    {
        /// <summary>
        /// 是否所有领券都成功
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 是否部分领券成功
        /// </summary>
        public bool IsPartSuccess { get; set; }

        /// <summary>
        /// 领取失败的券名称
        /// </summary>
        public string ErrName { get; set; } = "";

        /// <summary>
        /// 微信CardID
        /// </summary>
        public string WXCardID { get; set; } = "";

        /// <summary>
        /// VCode
        /// </summary>
        public string VCode { get; set; } = "";
    }

    /// <summary>
    /// 优惠券列表
    /// </summary>
    public class DiscountModel
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券图片
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 用户已经领取
        /// </summary>
        public long UserGetCount { get; set; }

        /// <summary>
        /// 用户实际已经领取
        /// </summary>
        public long UserReceiveCount { get; set; }

        /// <summary>
        /// 是否少量剩余
        /// </summary>
        public bool IsLessSurplus { get; set; }

        /// <summary>
        /// 状态-1:已过期；0:已领完；1:已达到每人领取上限；2:未领取；3:未领完；4:已达到每日总领取上限；5:已达到每人每日领取上限
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 券的状态描述
        /// </summary>
        public string StatusDesc { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string TimeBeginAEnd { get; set; }

        /// <summary>
        /// 1，猫酷券   2，集团券
        /// </summary>
        public int CouponSysType { get; set; }

        /// <summary>
        /// 是否展示券剩余数量
        /// </summary>
        public bool IsShowLeftCouponCount { get; set; }
    }


    public class GetShPromotionListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 加载数据类型： 1往期数据  0正常数据
        /// </summary>
        public int DataType { get; set; }
    }

    /// <summary>
    /// 异步领券结果
    /// </summary>
    public class ReceiveCouponResponseModel
    {
        /// <summary>
        /// 任务唯一值ID
        /// </summary>
        public string BussinessID { get; set; }
        /// <summary>
        /// 领取ID
        /// </summary>
        public long ReceiveOrderID { get; set; }
    }

    public class GetReceiveOrderRequest : RequestModel
    {
        /// <summary>
        /// 领取ID
        /// </summary>
        public long ReceiveOrderID { get; set; }

        /// <summary>
        /// 任务唯一值ID
        /// </summary>
        public string BussinessID { get; set; }
    }

    public class GetReceiveOrderResponse : ResponseModel<GetReceiveOrderModel> { }

    public class GetReceiveOrderModel
    {
        /// <summary>
        /// 领取状态【1、成功；2、失败；3、部分成功；4、领取中】
        /// </summary>
        public int ReceiveStatus { get; set; }
    }
}
