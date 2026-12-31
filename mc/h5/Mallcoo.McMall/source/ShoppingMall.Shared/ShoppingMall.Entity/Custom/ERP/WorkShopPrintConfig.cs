using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 车间打印配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WorkShopPrintConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }

        /// <summary>
        ///  物流类型 1001 吉首  1010 吉首2
        /// </summary>
        public int LogisticyType { get; set; }

        /// <summary>
        /// 是否打印三五好友活动
        /// </summary>
        public bool PrintAct { get; set; }

        /// <summary>
        /// 活动链接
        /// </summary>
        public string ActLink { get; set; }

        /// <summary>
        /// 寄送方联系人
        /// </summary>
        public string Sender { get; set; }

        /// <summary>
        /// 寄送方手机号
        /// </summary>
        public string SenderMobile { get; set; }

        /// <summary>
        /// 寄送方地址
        /// </summary>
        public string SendAddress { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public WorkShopPrintConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
