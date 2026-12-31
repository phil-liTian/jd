using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ThirdPlatform
{

    /// <summary>
    /// 橙券通知结果查询
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChengQuanOrderNotifyTask : Repository.IEntity.IAutoIncr<long>
    {
        public ChengQuanOrderNotifyTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }


        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 应用AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 需要查询订单详情后重新下单
        /// </summary>
        public bool NeedReCreateOrder { get; set; }

        /// <summary>
        /// 订单状态(SUCCESS 成功，FAILURE 失败) 
        /// </summary>
        public string OrderStatus { get; set; }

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
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

    }
}
