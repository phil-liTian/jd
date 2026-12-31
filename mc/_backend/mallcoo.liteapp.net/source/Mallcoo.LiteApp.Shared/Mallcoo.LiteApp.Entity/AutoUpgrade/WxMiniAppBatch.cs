using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 小程序升级批次
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniAppBatch : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public WxMiniAppBatch()
        {
            BatchOneAppIds = new List<AppData>();
            BatchTwoAppIds = new List<AppData>();
            BatchThreeAppIds = new List<AppData>();
        }
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 第一批次
        /// </summary>
        public List<AppData> BatchOneAppIds { get; set; }

        /// <summary>
        /// 第二批次
        /// </summary>
        public List<AppData> BatchTwoAppIds { get; set; }

        /// <summary>
        /// 第三批次
        /// </summary>
        public List<AppData> BatchThreeAppIds { get; set; }
    }

    /// <summary>
    /// 小程序数据
    /// </summary>
    public class AppData
    {
        /// <summary>
        /// 小程序主键ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 小程序APPID
        /// </summary>
        public string AppId { get; set; }
    }
}
