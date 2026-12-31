using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 商品定制活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomActivity : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 定制预计总耗时
        /// </summary>
        public int EstimateTime { get; set; }

        /// <summary>
        /// 下单提醒文案
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 酒体说明
        /// </summary>
        public string WineBodyDesc { get; set; }

        /// <summary>
        /// 售后服务政策说明
        /// </summary>
        public string AfterSalePolicy { get; set; }

        /// <summary>
        /// 批次号说明
        /// </summary>
        public string BatchDesc { get; set; }


        /// <summary>
        /// 是否支持寄存
        /// </summary>
        public bool IsDeposit { get; set; }

        /// <summary>
        /// 是否支持转赠
        /// </summary>
        public bool IsGift { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 酒体头图
        /// </summary>
        public string WineBodyImg { get; set; }

        /// <summary>
        /// 风味头图
        /// </summary>
        public string RelishImg { get; set; }

        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomActivity() {
            Status = Status.Normal;
            ActType = ActTypeEnum.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
