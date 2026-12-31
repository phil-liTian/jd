using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Fulu
{

    /// <summary>
    /// 福禄商品变更通知
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FuluProductChangeTask :  Repository.IEntity.IAutoIncr<long>
    {
        public FuluProductChangeTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public FuluProductChangeTask(string appID, long productID, int changedType, string productSaleStatus, string productPrice)
            :this()
        {
            AppID = appID;
            ProductID = productID;
            ChangedType = changedType;
            ProductSaleStatus = productSaleStatus;
            ProductPrice = productPrice;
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
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品变更类型：1、商品状态变更，2、商品价格变更
        /// </summary>
        public int ChangedType { get;set; }

        /// <summary>
        /// 商品变更后的状态：上架，下架
        /// </summary>
        public string ProductSaleStatus { get; set; }

        /// <summary>
        /// 商品变更后的价格
        /// </summary>
        public string ProductPrice { get; set; }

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
