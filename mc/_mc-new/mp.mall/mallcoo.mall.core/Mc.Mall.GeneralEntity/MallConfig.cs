using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 标准版商场配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 产品包类型
        /// </summary>
        public long ProductPackageID { get; set; }
        /// <summary>
        /// 产品包类型Code
        /// </summary>
        public string ProductPackageCode { get; set; }
        public MallConfig()
        {
            ProductPackageCode = "mallcooStandard";
        }

    }
}
