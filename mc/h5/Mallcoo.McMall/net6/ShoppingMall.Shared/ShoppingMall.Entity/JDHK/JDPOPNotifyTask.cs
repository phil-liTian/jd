using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.JDHK
{
    /// <summary>
    /// 京东POP店商品变更通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDPOPNotifyTask : IEntity<string>
    {
        public JDPOPNotifyTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
            CreateTime=DateTime.Now;
        }

        public JDPOPNotifyTask(string skuID, int type):this()
        {
            SkuID = skuID;
            Type = type;
        }




        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 京东pop店商品ID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 类型 0 价格变更  2 商品信息变更
        /// </summary>
        public int Type { get; set; }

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
        /// 描述
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

     
    }
}
