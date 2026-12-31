using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 优惠用户领取任务记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionUserReceiveOrder : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 投放ID集合
        /// </summary>
        public List<long> PICMIDList { get; set; }
             
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public PromotionExecuteStatus ExecuteStatus { get; set; }

        /// <summary>
        /// 重试次数（默认3次）
        /// </summary>
        public int TryCount { get; set; }

        /// <summary>
        /// 重试次数剩余次数
        /// </summary>
        public int RetryOverCount { get; set; }

        /// <summary>
        /// 是否已写入hangFire 【0:未写入；1、已写入】
        /// </summary>
        public int IsWriteToHangFire { get; set; } = 0;

        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 任务执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 写入hangfire错误信息
        /// </summary>
        public string WriteHangFireErr { get; set; }

        /// <summary>
        /// 优惠核销核销成功返回--用于回滚优惠核心
        /// </summary>
        public string CommPageRightsID { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public string BusinessTaskID { get; set; }
        /// <summary>
        /// 分享人ID
        /// </summary>
        public long BusinessShareID { get; set; } = 0;
        /// <summary>
        /// 礼包ID
        /// </summary>
        public long GiftPackageID { get; set; } = 0;

        /// <summary>
        /// 构造
        /// </summary>
        public PromotionUserReceiveOrder()
        {
            ReceiveTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            TryCount = 3;
            RetryOverCount = 3;
        }

    }
}
