using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Inventory
{
    /// <summary>
    /// 订单销售单上传任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PostSalesTask : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户自定义编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 会员号
        /// </summary>
        public string VipCode { get; set; }

        /// <summary>
        /// 第三方接口类型
        /// </summary>
        public InventoryThirdType ThirdType { get; set; }

        /// <summary>
        /// 生成订单推送类别
        /// 下单 | 1   则推送销售单
        /// 退单 | 2   则撤销销售单（申请退款使用）
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 执行次数（用于第三方接口重复调用）
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态（任务执行成功后将状态置为删除）
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        public PostSalesTask()
        {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            OrderMode = OrderMode.Order;
        }
    }
}
