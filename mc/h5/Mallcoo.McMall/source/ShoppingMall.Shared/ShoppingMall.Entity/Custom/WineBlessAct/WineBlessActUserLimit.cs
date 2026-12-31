using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.WineBlessAct
{
    /// <summary>
    /// 用户领券次数限制表
    /// </summary>
    public class WineBlessActUserLimit : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动期数
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 领券手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 券数量
        /// </summary>
        public int Count { get; set; }
    }
}
