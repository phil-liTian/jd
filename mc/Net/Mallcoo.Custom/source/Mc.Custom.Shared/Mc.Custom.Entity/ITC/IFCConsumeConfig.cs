using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ITC
{
    public class IFCConsumeConfig : IEntity<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 没人每天是否可以多次参与
        /// </summary>
        public bool ManyTimes { get; set; }
        public List<Rule> Rules { get; set; }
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
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    public class Rule
    {
        /// <summary>
        /// 规则id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 限制消费笔数【0表示不限】
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 券配置
        /// </summary>
        public PutInCoupon PutIn { get; set; }

        /// <summary>
        /// 是否限制每人每天参加次数
        /// </summary>
        public bool Limit { get; set; }
        /// <summary>
        /// 限制次数
        /// </summary>
        public int? limitCount { get; set; }
        /// <summary>
        /// 是否限制每日次数
        /// </summary>
        public bool LimitDay { get; set; }
        /// <summary>
        /// 每日限制次数
        /// </summary>
        public int? limitCountDay { get; set; }
        /// <summary>
        /// 活动次数
        /// </summary>
        public int Frequency { get; set; }
        /// <summary>
        /// 状态
        /// 0:冻结
        /// 1:正常
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        ///当日剩余数量
        /// </summary>
        [BsonIgnore]
        public int? limitCountDayS { get; set; }
    }
    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }
        /// <summary>
        /// 更新券数量
        /// 添加为正数
        /// 减少为负数
        /// </summary>
        [BsonIgnore]
        public int? UpdatePutInCount { get; set; } = 0;

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 单次派发数量
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }

    }
}
