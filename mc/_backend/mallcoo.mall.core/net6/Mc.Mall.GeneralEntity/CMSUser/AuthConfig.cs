using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 用户认证配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AuthConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团类型
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 配置用户类型  1 集团商场用户  2 单商场用户  3 单商户用户
        /// </summary>
        public int AuthOrgType { get; set; }
        /// <summary>
        /// 是否开启二次验证
        /// </summary>
        public bool IsAuth { get; set; }
        /// <summary>
        /// 是否开启闲置登出
        /// </summary>
        public bool IsAutoLogOut { get; set; }
        /// <summary>
        /// 闲置登出时间（单位分钟）
        /// </summary>
        public int? AutoLogOutMinute { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }
}