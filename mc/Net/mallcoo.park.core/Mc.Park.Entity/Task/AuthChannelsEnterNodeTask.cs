using Mc.Park.Enum;
using Mc.Park.Enum.Task;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 第三方免密入场通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuthChannelsEnterNodeTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 全局车辆流水号
        /// </summary>
        public string GlobalSerialNumber { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 第三方需要参数，【支付宝需要的PID】
        /// </summary>
        public string ThirdPayParkID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 免费时长（分钟）
        /// </summary>
        public int DelayTime { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InTime { get; set; }

        /// <summary>
        /// 绑车关联ID
        /// </summary>
        public string BindCarID { get; set; }

        /// <summary>
        /// 授权方
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public ProcessState ProcessState { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextRunTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int RunCount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public AuthChannelsEnterNodeTask()
        {
            ProcessState = ProcessState.Wait;
            NextRunTime = DateTime.Now;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
