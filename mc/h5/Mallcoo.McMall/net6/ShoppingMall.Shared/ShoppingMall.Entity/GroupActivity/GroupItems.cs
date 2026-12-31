using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class GroupItems : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }
        /// <summary>
        /// 类型1商品，2优惠券
        /// </summary>
        public GroupItemType ItemType { get; set; }
        /// <summary>
        /// 内容ID(目前拼团只支持商品，所以这里就是商品ID)
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 商品规格ID
        /// </summary>
        public string PropertyValueIds { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 是否上线,由GroupActivity的IsOnLine控制
        /// </summary>
        public bool IsOnLine { get; set; }

        /// <summary>
        /// 投放表ID
        /// </summary>
        public long PutInId { get; set; }

        /// <summary>
        /// 自定义Id 单个活动内唯一
        /// </summary>
        public long PutInItemId { get; set; }

        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupItems()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}
