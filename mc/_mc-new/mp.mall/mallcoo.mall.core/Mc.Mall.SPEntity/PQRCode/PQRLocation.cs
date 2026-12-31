using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 带参二维码-投放点
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PQRLocation : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 投放点
        /// </summary>
        public string Location { get; set; }
        /// <summary>
        /// 场景ID
        /// </summary>
        public string SceneID { get; set; }
        /// <summary>
        /// 场景名称
        /// </summary>
        public string Scene { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public PQRBusinessType BusinessType { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        ///中间页Url
        /// </summary>
        public string TransferUrl { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 版本 1|老版 2|新版
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public PQRLocation()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Version = 2;
        }
    }
}
