using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 适用商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SuitShop : BaseEntity,Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 关联id
        /// </summary>
        public long TargetId { get; set; }

        /// <summary>
        /// 关联类型
        /// </summary>
        public SuitShopType TargetType { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户电话
        /// </summary>
        public string Mobile { get; set; }
        
        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 商户省code
        /// </summary>
        public string ProvinceCode { get; set; }

        /// <summary>
        ///  商户市code
        /// </summary>
        public string CityCode { get; set; }


        /// <summary>
        ///   商户区 code
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 商户省
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        ///  商户市
        /// </summary>
        public string City { get; set; }


        /// <summary>
        ///   商户区
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Lng { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Lat { get; set; }

        public SuitShop() {
            base.CreateTime = DateTime.Now;
            base.UpdateTime = DateTime.Now;
            base.Creator = "";
            base.Updator = "";
            
        }
    }
}
