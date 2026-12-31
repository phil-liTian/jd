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
    /// IFS定制 活动列表接口入参
    /// </summary>
    public class IFSActivityListRquest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动用途
        /// </summary>
        public PromotionUsedForType Type { get; set; } = PromotionUsedForType.Activity;
        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 加载数据类型： 1、即将开始；2、进行中；
        /// </summary>
        public int DataType { get; set; } = 1;
        /// <summary>
        /// 排序字段(1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;)
        /// </summary>
        public int OrderField { get; set; } = 1;
        /// <summary>
        /// 活动时间：0：全部时间，1：今天 2：明天 3：后天 4：本周六 5：本周日 6：时间段
        /// </summary>
        public int TimeType { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool? isNeedSign { get; set; }
        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int pageIndex = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int pageSize = 10;
    }

    public class IFSActivityResponse:ResponseModel<IFSActivityListModel>
    {

    }

    /// <summary>
    /// IFS定制 活动列表返回实体
    /// </summary>
    public class IFSActivityListModel
    {
        /// <summary>
        /// 活动列表
        /// </summary>
        public List<IFSActivityModel> ActivityList { get; set; }
    }

    /// <summary>
    /// IFS定制 活动列表返回实体
    /// </summary>
    public class IFSActivityModel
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
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 场次类型
        /// </summary>
        public PromotionSessionType? SessionType { get; set; }
        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; } = 0;
        /// <summary>
        /// 剩余可报名人数
        /// </summary>
        public long? RemainingCount { get; set; } = 0;

        /// <summary>
        /// 活动、优惠状态 (1、即将开始；2、进行中；)
        /// </summary>
        public int DataType { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 一级分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime SignStartTime { get; set; }
        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime SignEndTime { get; set; }
        /// <summary>
        /// 活动是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        /// <summary>
        /// 是否隐藏活动名额
        /// </summary>
        public bool IsHideSignCount { get; set; }
        /// <summary>
        /// 失效数量
        /// </summary>
        public long ExpireCount { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 支付类型
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayAmount { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public double PayBonus { get; set; }
        /// <summary>
        /// 列表小图
        /// </summary>
        public string PhotoSmall { get; set; }
        /// <summary>
        /// 列表中图
        /// </summary>
        public string MidPhotoForList { get; set; }
    }

    #region 优惠
    public class IFSPromotionListRquest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 排序字段(1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;)
        /// </summary>
        public int OrderField { get; set; } = 1;
        /// <summary>
        /// 活动时间：0：全部时间，1：今天 2：明天 3：后台 4：本周六 5：本周日 6：时间段
        /// </summary>
        public int timeType { get; set; }
        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int pageIndex = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int pageSize = 10;
    }
    public class IFSPromotionResponse : ResponseModel<IFSPromotionListModel> {}

    /// <summary>
    /// IFS定制 活动列表返回实体
    /// </summary>
    public class IFSPromotionListModel
    {
        /// <summary>
        /// 活动列表
        /// </summary>
        public List<IFSPromotionModel> PromotionList { get; set; }
    }
    /// <summary>
    /// 优惠列表
    /// </summary>
    public class IFSPromotionModel
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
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
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public long RemainingCount { get; set; }
    }

    /// <summary>
    /// 券剩余
    /// </summary>
    public class IFSCouponModel
    {
        /// <summary>
        /// 投放
        /// </summary>
        public long PICMID { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public int StoreOverGount { get; set; }
    }
    #endregion

}
