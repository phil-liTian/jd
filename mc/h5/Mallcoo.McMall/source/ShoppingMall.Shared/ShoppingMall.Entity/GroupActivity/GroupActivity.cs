using Mallcoo.Lib.Enum;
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
    public class GroupActivity : Repository.IEntity.IAutoIncr<long>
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
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime STime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ETime { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 拼团有效期(分钟)
        /// </summary>
        public int Period { get; set; }
        /// <summary>
        /// 1普通拼团，2阶梯拼团
        /// </summary>
        public GAType GAType { get; set; }
        /// <summary>
        /// 是否凑团
        /// </summary>
        public bool IsPublic { get; set; }
        /// <summary>
        /// 是否到期自动开团
        /// </summary>
        public bool IsAutoFull { get; set; }
        /// <summary>
        /// 到期自动成团开启时，需参团人数最低限制
        /// </summary>
        public long AutoNumber { get; set; }
        /// <summary>
        /// 自动成团类型
        /// </summary>
        public AutoGroupType AutoGroupType { get; set; }
        /// <summary>
        /// 是否开启团长优惠
        /// </summary>
        public bool IsParentDisCount { get; set; }
        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnLine { get; set; }

        /// <summary>
        /// 活动限制类型
        /// </summary>
        public GroupLimitType LimitType { get; set; }

        /// <summary>
        /// 参与身份限制类型
        /// </summary>
        public List<JoinType> JoinTypeList { get; set; }

        /// <summary>
        /// 时间限制类型 1 按多少天以内开卡可参与  2 活动期间内开卡参与
        /// </summary>
        public GroupTimeLimit TimeLimitType { get; set; }

        /// <summary>
        /// 按多少天以内开卡可参与
        /// </summary>
        public int LimitDays { get; set; }

        /// <summary>
        /// 库存释放类型 0 不处理  1 到期自动释放库存   
        /// </summary>
        public int StockReleaseType { get; set; }


        /// <summary>
        /// 是否已经释放
        /// </summary>
        public bool IsRelease { get; set; }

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
        public GroupActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
            LimitType = GroupLimitType.None;
        }
    }
}
