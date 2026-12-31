using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
namespace Mc.AppStore.Entity
{
    /// <summary>
    /// 插件操作日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PluginLog:IEntity<string>
    {
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 插件ID
        /// </summary>
        public long PlugInID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public ChangeModel Name { get; set; }

        /// <summary>
        /// 插件URL
        /// </summary>
        public ChangeModel Url { get; set; }

        /// <summary>
        /// 插件配图
        /// </summary>
        public ChangeModel Photo { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public ChangeModel Rank { get; set; }

        /// <summary>
        /// 插件描述
        /// </summary>
        public ChangeModel Description { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ChangeModel Status { get; set; }


        /// <summary>
        /// 操作者
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作者姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }
    }

    public class ChangeModel
    {
        /// <summary>
        /// 原值
        /// </summary>
        public string OriginValue { get; set; }

        /// <summary>
        /// 当前值
        /// </summary>
        public string CurrentValue { get; set; }
    }
}
