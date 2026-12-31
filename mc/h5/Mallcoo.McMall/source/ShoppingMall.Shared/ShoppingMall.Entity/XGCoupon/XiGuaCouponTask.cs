using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{

    /// <summary>
    /// 西瓜券发送通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XiGuaCouponTask : Repository.IEntity.IAutoIncr<long>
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
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 1 发券通知  2 作废 3 核销通知 4 撤销核销通知
        /// 暂无2 作废
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 猫酷券码
        /// </summary>
        public string McVCode { get; set; }

        /// <summary>
        /// 西瓜券券码
        /// </summary>
        public string XiGuaVCode { get; set; }

        /// <summary>
        /// 批次号，取商品sku编码
        /// </summary>
        public string PostRefId { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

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
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 核销通知 数据
        /// </summary>
        public string JsonStr { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

        public XiGuaCouponTask()
        {
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        public XiGuaCouponTask(long mallID, long orderID, long orderDetailID, string postRefId,string propertyValueIds,int type,string mcVcode,string xgVCode)
            :this()
        {
            MallID = mallID;
            OrderID = orderID;
            OrderDetailID = orderDetailID;
            PostRefId= postRefId;
            PropertyValueIds= propertyValueIds;
            Type= type;
            McVCode = mcVcode;
            XiGuaVCode = xgVCode;
        }   
    }
}
