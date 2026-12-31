using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.AppStore.Entity.Developer
{
    /// <summary>
    /// 插件基础信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeveloperInfo : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 开发者名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 电话号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// State 状态
        /// </summary>
        public int State { get; set; }

    }
}
