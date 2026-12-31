using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 商家
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Shop : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 所在城市，由商场数据得到
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所在商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        ///品牌logo
        /// </summary>
        //public string BrandLogo { get; set; }

        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Shop()
        { 
        }
    }
}
