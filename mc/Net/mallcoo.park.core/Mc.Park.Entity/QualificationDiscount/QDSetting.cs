using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.QualificationDiscount
{
    /// <summary>
    ///规则配置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class QDSetting : IAutoIncr<string>
    {
        /// <summary>
        /// 主键 也作为优惠编号
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 场景
        /// </summary>
        public SceneType SceneType { get; set; }

        /// <summary>
        /// 类型ID
        /// </summary>
        public string BusiID { get; set; }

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
        /// 构造赋值
        /// </summary>
        public QDSetting()
        {
            MallID = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            BusiID = "";
            IsOpen = false;//默认不开启
            IsStandard = true;//默认为标准优惠
            SortWeight = 0;
        }
    }
}
