using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酉无忌寄语词库配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public  class CustomWishConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动Id 关联表 CustomActivity
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 寄语示例内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 1 公共寄语 2主题ID 4 酒标寄语
        /// </summary>
        public WishesType Type { get; set; }

        /// <summary>
        /// 关联酒标ID|主题ID
        /// </summary>
        public long LabelBackID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomWishConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
