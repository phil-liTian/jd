using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 基础配置
    /// </summary>
    public class BaseSetting
    {
        public string Creator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public string Updator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public SettingStatus Status { get; set; }
    }

    /// <summary>
    /// 设置数据的状态
    /// </summary>
    public enum SettingStatus
    {
        Normal = 0,
        Disable = 1,
        Delete = 2,
    }
}
