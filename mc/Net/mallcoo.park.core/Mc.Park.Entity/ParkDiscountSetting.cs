using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Mc.Park.Entity
{
    /// <summary>
    /// 可使用的优惠列表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkDiscountSetting : IAutoIncr<long>
    {
        /// <summary>
        /// 主键 也作为优惠编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 是否为标准优惠
        /// </summary>
        public bool IsStandard { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string DiscountName { get; set; }

        /// <summary>
        /// 查询地址
        /// </summary>
        public string QueryUrl { get; set; }

        /// <summary>
        /// 核销地址
        /// </summary>
        public string DeductUrl { get; set; }

        /// <summary>
        /// 回滚地址
        /// </summary>
        public string RollbackUrl { get; set; }

        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsOpen { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 修改人名称
        /// </summary>
        public string UpdateUserName { get; set; }
        
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public double SortWeight { get; set; }

        /// <summary>
        /// 后台配置地址
        /// </summary>
        public string BackUrl { get; set; }

        /// <summary>
        /// 默认是否选择
        /// </summary>
        [Obsolete("不要使用")]
        public bool DefaultCheck { get; set; }

        /// <summary>
        /// 优惠类型
        /// </summary>
        public DiscountType DiscountType { get; set; }

        public ParkDiscountSetting()
        {
            MallID = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            PID = 0;
            IsOpen = false;//默认不开启
            IsStandard = true;//默认为标准优惠
            SortWeight = 0;
            DefaultCheck = false;
        }
    }
}
