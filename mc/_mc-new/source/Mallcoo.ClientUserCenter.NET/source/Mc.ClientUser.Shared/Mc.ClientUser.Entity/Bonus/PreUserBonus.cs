using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Bonus
{
    [BsonIgnoreExtraElements]
    public class PreUserBonus : IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double? Bonus { get; set; }
        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BonusTime { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        ///设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分渠道(相应的动作的渠道枚举值)
        /// </summary>
        public int BonusChannel { get; set; }
        /// <summary>
        /// 积分渠道名称
        /// </summary>
        public string BonusChannelName { get; set; }

        /// <summary>           
        ///动作名称
        /// </summary>
        public string ActionName { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double? Amount { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        ///数据状态
        /// </summary>
        public ProcessStatus ProcessStatus { get; set; }
        /// <summary>
        /// 是否整单
        /// </summary>
        public bool IsComplete { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public PreUserBonus()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            IsComplete = true;
            ProcessStatus = Mc.ClientUser.Enum.ProcessStatus.Normal;
        }
    }
}
