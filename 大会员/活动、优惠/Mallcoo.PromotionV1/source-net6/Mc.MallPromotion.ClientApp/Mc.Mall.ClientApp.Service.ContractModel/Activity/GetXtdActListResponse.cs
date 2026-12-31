using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 星天地活动列表查询响应
    /// </summary>
    public class GetXtdActListResponse : ResponseModel<List<GetXtdActListItem>>
    {
    }

    /// <summary>
    /// 星天地活动列表项
    /// </summary>
    public class GetXtdActListItem
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 活动特色标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();

        /// <summary>
        /// 活动筛选标签
        /// </summary>
        public List<string> ActSelLabels { get; set; } = new List<string>();

        /// <summary>
        /// 活动地址
        /// </summary>
        public string ActAddress { get; set; }

        /// <summary>
        /// 活动头图
        /// </summary>
        public string HeadImage { get; set; }

        /// <summary>
        /// 活动小图
        /// </summary>
        public string PhotoSmall { get; set; }

        /// <summary>
        /// 活动中图
        /// </summary>
        public string PhotoMiddle { get; set; }

        /// <summary>
        /// 活动图片（按分类来取相应图片）
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 已报名人数
        /// </summary>
        public long SignCount { get; set; }

        /// <summary>
        /// 活动支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 支付积分
        /// </summary>
        public double PayBonus { get; set; }

        /// <summary>
        /// 活动状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }
    }
}