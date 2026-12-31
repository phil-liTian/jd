using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD.TaskEntity
{
    /// <summary>
    /// 平台垫货返积分
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PlatDunnageReturnBonusTask : Repository.IEntity.IAutoIncr<long>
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
        /// 申请单号，业务幂等
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 类型 1 优惠券
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 返积分用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal Promotion { get; set; }

        /// <summary>
        /// 返回积分数
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 修改积分时 传得唯一标识（接口幂等）
        /// </summary>
        public string RefOrderNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 参与返回的相关明细
        /// </summary>
        public string JsonStr { get; set; }

        public PlatDunnageReturnBonusTask()
        {
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            RefOrderNo = Guid.NewGuid().ToString("N");
            Type = 1;
        }

        public PlatDunnageReturnBonusTask(long mallID, string orderNo, long uid)
        {

            MallID = mallID;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            RefOrderNo = Guid.NewGuid().ToString("N");
            Type = 1;
            OrderNo = orderNo;
            UID = uid;

        }
    }
}
