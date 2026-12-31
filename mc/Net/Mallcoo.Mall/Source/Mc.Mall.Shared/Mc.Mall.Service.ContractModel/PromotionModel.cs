using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 获取用于核销的活动列表请求
    /// </summary>
    public class GetActivityList_ForConsumeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页行数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetActivityList_ForConsumeResponse : ResponseModel<List<ActivitySmpInfo>>
    {
    }

    /// <summary>
    /// 活动简单信息
    /// </summary>
    public class ActivitySmpInfo
    {
        public long ID { get; set; }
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
        /// 发布时间（开始，在APP上显示的时间）
        /// </summary>
        public DateTime PublishStartTime { get; set; }

        /// <summary>
        /// 发布时间（结束，在APP上取消显示的时间）
        /// </summary>
        public DateTime PublishEndTime { get; set; }
    }


    public class ConsumeActivityRequest : RequestModel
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
    }

    public class StatActivitySignRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }


    public class PromotionSignRequest : RequestModel
    {
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        ///活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        ///报名人手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///报名会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡 卡等级
        /// </summary>
        public long CardTypeID { get; set; }

    }

}
