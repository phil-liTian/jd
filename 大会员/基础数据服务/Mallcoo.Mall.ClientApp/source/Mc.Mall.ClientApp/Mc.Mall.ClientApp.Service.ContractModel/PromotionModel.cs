using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{

    public class PromotionListModel
    {
        /// <summary>
        /// 查询分类 显示类型（true：图文模式，false：大图模式)
        /// </summary>
        public PromotionDisplayStyle PromotionDisplayStyle { get; set; }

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
        public long ID { get; set; }

        /// <summary>
        /// 1.猫酷  2.集团
        /// </summary>
        public  int CouponSysType { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }

        #region 详细时使用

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
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }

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
        public string ErrName { get; set; }
        
        /// <summary>
        /// 微信CardID
        /// </summary>
        public string WXCardID { get; set; }

        /// <summary>
        /// VCode
        /// </summary>
        public string VCode { get; set; }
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
        /// 是否少量剩余
        /// </summary>
        public bool IsLessSurplus { get; set; }

        /// <summary>
        /// 状态-1:已过期；0:已领完；1:已达到领取上限；2:未领取；3：未领完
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
}
