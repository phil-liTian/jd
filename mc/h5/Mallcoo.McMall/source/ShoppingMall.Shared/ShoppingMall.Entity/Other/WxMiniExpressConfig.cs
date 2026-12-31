using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 微信物流助手相关配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniExpressConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 账号类型 1 商场  2 商户
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 物流公司ID
        /// </summary>
        public string DeliveryID { get; set; }

        /// <summary>
        /// 物流公司名称
        /// </summary>
        public string DeliveryName { get; set; }

        /// <summary>
        /// 客户编码
        /// </summary>
        public string BizID { get; set; }

        /// <summary>
        /// 客户秘钥
        /// </summary>
        [BsonIgnore]
        public string BizPwd { get;set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BindTime { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        public WxMiniExpressConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
