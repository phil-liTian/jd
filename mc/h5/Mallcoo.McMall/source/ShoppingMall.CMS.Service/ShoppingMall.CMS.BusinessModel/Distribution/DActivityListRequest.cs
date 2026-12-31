using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    /// <summary>
    /// 分销活动列表页面请求DTO
    /// </summary>
    public class DActivityListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 截止时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 上下线状态
        /// </summary>
        public int LineStatus { get; set; }
      
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public DActivityListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    /// <summary>
    /// 分销活动列表页面返回DTO
    /// </summary>
    public class DActivityModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime ETime { get; set; }
        
        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnLine { get; set; }

        /// <summary>
        /// 分销商品总数，用于统计字段
        /// </summary>
        public long ItemsCount { get; set; }

        /// <summary>
        /// 分销活动类型
        /// </summary>
        public DisActivityType DisActivityType { get; set; }

        #region 统计字段

        /// <summary>
        /// 分销员总数 - 计数 该活动下 分销订单明细中的DistributerNo， 需要去重
        /// </summary>
        public long DistributersCount { get; set; }

        /// <summary>
        /// 参与用户数 - 计数 该活动下 分销订单明细中的UID， 需要去重
        /// </summary>
        public long CustomerCount { get; set; }

        /// <summary>
        /// 参与订单数 - 计数 该活动下 分销订单明细中的DOrderNo， 需要去重
        /// </summary>
        public long DisOrderCount { get; set; }

        #endregion
    }
}
