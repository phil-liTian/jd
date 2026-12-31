using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.DTO.PointsCash
{
    /// <summary>
    /// 获取积分抵扣活动
    /// </summary>
    public class PointsCashGetListDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称（限制20字）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动起始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 参与商户ID集合
        /// </summary>
        public List<string> ShopList { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算（单位分）
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位分）
        /// </summary>
        public long RemainBudget { get; set; }


        /// <summary>
        /// 参与类型 1  全部商户  2 部分商户
        /// </summary>
        public PointsCashJoinType JoinType { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 规则说明
        /// </summary>
        public string RuleDesc { get; set; }
    }

    
}
