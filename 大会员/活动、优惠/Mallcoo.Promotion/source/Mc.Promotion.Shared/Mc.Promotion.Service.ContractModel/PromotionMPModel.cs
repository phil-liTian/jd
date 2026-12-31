using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel
{
    public class PromotionMPModel
    {
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 所在商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 活动用途
        /// </summary>
        public PromotionUsedForType UsedForType { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 自定义分类名称(一级)
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 自定义分类名称(二级)
        /// </summary>
        public string SubCategoryName { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string Pact { get; set; }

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
        ///展示结束时间
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        /// <summary>
        /// 发布时间（开始，在APP上显示的时间）
        /// </summary>
        public DateTime PublishStartTime { get; set; }

        /// <summary>
        /// 发布时间（结束，在APP上取消显示的时间）
        /// </summary>
        public DateTime PublishEndTime { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        #region 报名相关
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }

        /// <summary>
        ///报名开始时间
        /// </summary>
        public DateTime? SignStartTime { get; set; }

        /// <summary>
        ///报名结束时间
        /// </summary>
        public DateTime? SignEndTime { get; set; }

        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        /// 是否需要绑定手机号
        /// </summary>
        public bool IsBindMobile { get; set; }

        /// <summary>
        /// 自动不通过时间
        /// </summary>
        public DateTime? NoPassTime { get; set; }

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
        /// 是否包含付费会员
        /// </summary>
        public bool IsIncludeVipCard { get; set; }

        /// <summary>
        ///参与商场会员卡类型名称,逗号分隔
        /// </summary>
        public string MallCardTypeName { get; set; }

        /// <summary>
        ///总人数限制
        /// </summary>
        public int? TotalCountLimit { get; set; }
        /// <summary>
        /// 报名总人数
        /// </summary>
        public int TotalSignCount { get; set; }

        #endregion

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 图片用于列表(小图)
        /// </summary>
        public string PhotoForList { get; set; }

        /// <summary>
        /// 图片用于列表(中图)
        /// </summary>
        public string MidPhotoForList { get; set; }

        /// <summary>
        /// 活动详情（富文本框）
        /// </summary>
        public string Article { get; set; }

        /// <summary>
        /// 不在活动列表中展示（true不展示，false才展示）
        /// </summary>
        public bool NotShowInList { get; set; }

        #region 分享
        /// <summary>
        /// 用户可否分享与转发
        /// </summary>
        public bool CanWeixinShare { get; set; }

        /// <summary>
        /// 分享次数条件（每多少次得多少积分）
        /// </summary>
        public long? ShareCount { get; set; }
        /// <summary>
        /// 分享获得积分（每多少次得多少积分，整数）
        /// </summary>
        public long? ShareBonus { get; set; }
        /// <summary>
        /// 分享最多可获得积分
        /// </summary>
        public long? MaxShareBonus { get; set; }
        #endregion


        /// <summary>
        ///  1.猫酷券系统  2.集团券系统(印力券)
        /// </summary>
        public int CouponSysType { get; set; }


        #region
        /// <summary>
        /// 是否用户大礼包
        /// </summary>
        public bool IsGiftPackage { get; set; }
        #endregion


        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }

    #region GetListWithTotal 入参、出参
    /// <summary>
    /// 活动优惠列表参数
    /// </summary>
    public class PromotionListWithTotalRequest : RequestModel
    {
        /// <summary>
        /// 所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动用途
        /// </summary>
        public PromotionUsedForType UsedForType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 不在活动列表中展示（true不展示，false才展示）
        /// </summary>
        public bool? NotShowInList { get; set; }

        /// <summary>
        /// 0|即将开始，1|进行中，2|已结束
        /// </summary>
        public int? Plane { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string keyword { get; set; } = "";

        /// <summary>
        /// 排序字段 (_id[默认])
        /// </summary>
        public string sf { get; set; } = "_id";

        /// <summary>
        /// 排序方式 desc(倒序)[默认] asc(正序)
        /// </summary>
        public string sd { get; set; } = "desc";

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 数量
        /// </summary>
        public int PageSize { get; set; } = 10;

    }


    /// <summary>
    /// 活动优惠列表返回
    /// </summary>
    public class PromotionListWithTotalResponse : ResponseModel<PromotionListModel>
    {

    }

    public class PromotionListModel
    {
        public List<PromotionMPModel> PromotionList { get; set; }

        public long Count { get; set; }

    }
    #endregion


}
