using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.CustomTask
{
    /// <summary>
    /// 定制活动数据添加任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomStatisticsTask : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制订单ID 
        /// 若COrderID!=0 去订单相关记录表中 查找
        /// 若 COrderID==0 则根据 shopId实时去查 续费的时候
        /// </summary>
        public long COrderID { get; set; }



        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 执行结果
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        public CustomStatisticsTask()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public CustomStatisticsTask(long uid, string userName)
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Creator = userName;
            CreatorID = uid;
            Updator = userName;
            UpdatorID = uid;
        }
    }
}
