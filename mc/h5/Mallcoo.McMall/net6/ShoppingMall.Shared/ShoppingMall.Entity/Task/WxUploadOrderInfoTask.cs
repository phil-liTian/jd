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
    ///  微信发货信息录入任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxUploadOrderInfoTask : Repository.IEntity.IAutoIncr<long>
    {
        public WxUploadOrderInfoTask()
        {
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        public WxUploadOrderInfoTask(long mallID, long shopID, long orderID, string orderNo, string companyName, string expressNumber)
            :this()
        {
            MallID = mallID;
            ShopID = shopID;
            OrderID = orderID;
            OrderNo = orderNo;
            CompanyName = companyName;
            ExpressNumber = expressNumber;
        }
        public WxUploadOrderInfoTask(long mallID, long shopID, long orderID, string orderNo)
            :this()
        {
            MallID = mallID;
            ShopID = shopID;
            OrderID = orderID;
            OrderNo = orderNo;
        }

        public WxUploadOrderInfoTask(long mallID, long shopID, long orderID, string orderNo,DateTime executeTime)
        {
            MallID = mallID;
            ExecuteTime = executeTime;
            ShopID = shopID;
            OrderID = orderID;
            OrderNo = orderNo;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }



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
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 接口返回消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }
     
    }
}
