using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Store
{
    /// <summary>
    /// 商户自提点配置表,可优化到商户地址库管理中ShopAddress
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StorePickUpConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID （暂不使用）
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 省份Id
        /// </summary>
        public long ProvinceID { get; set; }

        /// <summary>
        /// 城市Id
        /// </summary>
        public long CityID { get; set; }

        /// <summary>
        /// 区/县 id
        /// </summary>
        public long DistrictID { get; set; }

        /// <summary>
        /// 乡/镇 id
        /// </summary>
        public long TownID { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        #region others
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 更新者id
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者
        /// </summary>
        public string Updator { get; set; }

        #endregion
    }
}
