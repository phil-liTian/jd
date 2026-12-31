using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class JDSendConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户发货地址
        /// </summary>
        public string ShopAddress { get; set; }
       
        /// <summary>
        /// 商户联系人姓名
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 商户联系人电话
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public string Longitude { get; set; }

        /// <summary>
        ///纬度
        /// </summary>
        public string Latitude { get; set; }

        /// <summary>
        /// 坐标系类型
        /// </summary>
        public string CoordinateType { get; set; }

        #region other

        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UpdaterID { get; set; }
        #endregion

        public JDSendConfig()
        {
        }
    }
}
