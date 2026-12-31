using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 积分退还任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusReturnTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 积分操作标识（GUID）
        /// </summary>
        public string IdentityID { get; set; }

        /// <summary>
        /// 扣积分时传递
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 对应商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 需要归还的积分（大于0的正数）
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分动作（与ClientUser.Enum.BonusAction一致，但此实体类库中无法引用User枚举库，所以此处直接用其int值表示）
        /// </summary>
        public int BonusAction { get; set; }

        /// <summary>
        /// 积分操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BonusTime { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 是否已处理（true：已处理）
        /// </summary>
        public bool IsProcess { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }


        /// <summary>
        /// 任务更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public BonusReturnTask()
        {
            ExcuteCount = 0;
            UpdateTime = DateTime.Now;
            IsProcess = false;
            BonusTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
