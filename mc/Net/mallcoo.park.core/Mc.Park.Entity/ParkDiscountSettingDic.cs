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
    /// 规则设置字典
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkDiscountSettingDic : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]

        public long ID { get; set; }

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
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public double SortWeight { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 默认是否选择
        /// </summary>
        public bool DefaultCheck { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ParkDiscountSettingDic()
        {
            DefaultCheck = false;
            CreateTime = DateTime.Now;
        }

    }
}
