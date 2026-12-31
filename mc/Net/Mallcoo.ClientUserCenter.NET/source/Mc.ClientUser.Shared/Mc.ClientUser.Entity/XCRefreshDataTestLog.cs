using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    [BsonIgnoreExtraElements]
    public class XCRefreshDataTestLog:IAutoIncr<long>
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
        /// 关联数据
        /// </summary>
        public string JoinData { get; set; }
        /// <summary>
        /// 存在哪个商场ID
        /// </summary>
        public long ExistMallID { get; set; }
        /// <summary>
        /// 错误类型
        /// </summary>
        public int ErrType{ get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrMessage { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public XCRefreshDataTestLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
