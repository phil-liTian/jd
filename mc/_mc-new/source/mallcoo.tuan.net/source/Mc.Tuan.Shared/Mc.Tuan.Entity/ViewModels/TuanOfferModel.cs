using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.ViewModels
{
    /// <summary>
    /// 团购列表
    /// </summary>
    [NotMapped]
    public class TuanOfferModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long TuanID { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Weight { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        public string CategoryName { get; set; }     
        /// <summary>
        /// 团购类型
        /// </summary>
        public string TuanType { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public string Price { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public string GroupPrice { get; set; }
        /// <summary>
        /// 是否支持积分抵扣
        /// </summary>
        public string IsAllowScoreDeduct { get; set; }
        /// <summary>
        /// 是否支持分账
        /// </summary>
        public string EnableShareProfit { get; set; }
        /// <summary>
        /// 是否支持退款
        /// </summary>
        public string CanRefund { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// 展示开始时间
        /// </summary>
        public string ShowBeginTime { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        public string ShowEndTime { get; set; }
        /// <summary>
        /// 有效开始时间
        /// </summary>
        public string BeginTime { get; set; }
        /// <summary>
        /// 有效结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 拼团有效期,以分钟计数
        /// </summary>
        public string GroupExpire { get; set; }
        /// <summary>
        /// 特殊标签
        /// </summary>
        public string Remarks { get; set; }
    }
}
