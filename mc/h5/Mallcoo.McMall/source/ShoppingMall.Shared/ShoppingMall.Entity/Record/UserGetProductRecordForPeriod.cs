using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Record
{
    [BsonIgnoreExtraElements]
    public class UserGetProductRecordForPeriod : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 类型 
        /// </summary>
        public PeriodLimitTypeEnum PeriodType { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public long PurchaseTime { get; set; }

        /// <summary>
        /// 组合唯一id {MallID_UserID_ProductID_PeriodType_PurchaseTime}
        /// </summary>
        public string UnitID {get;set;}

        public void ToSetUnitID (){
            this.UnitID = $"{this.MallID}_{this.UserID}_{this.ProductID}_{((int)this.PeriodType)}_{this.PurchaseTime}";
        }
    }
}
