using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using ShoppingMall.Enum;

namespace ShoppingMall.OpenEntity
{
    /// <summary>
    /// 电子商城 订单信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderRecorded : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单交易流水号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        #region 收货信息

        /// <summary>
        /// 配送方式
        /// 1：快递， 
        /// 2：EMS， 
        /// 3：平邮，
        /// 4，京东速配，
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 发货方式
        /// 1：自提， 
        /// 2：物流，
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 发货人地址
        /// </summary>
        public string SendAddress { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 用户备注
        /// </summary>
        public string UserRemark { get; set; }

        #endregion

        #region 发票

        /// <summary>
        /// 发票类别Id
        /// 1.普通发票（纸质）
        /// 2.增值税发票（纸质）
        /// </summary>
        public InvoiceIssuedType InvoiceIssuedType { get; set; }

        /// <summary>
        /// 发票类别
        /// 1.个人
        /// 2.公司
        /// </summary>
        public InvoiceTitleType InvoiceTitleType { get; set; }

        /// <summary>
        /// 发票台头
        /// </summary>
        public string InvoiceTitle { get; set; }
        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceContent { get; set; }

        /// <summary>
        /// 发票单号
        /// </summary>
        public string InvoiceNO { get; set; }

        #endregion

        #region 物流信息

        /// <summary>
        /// 物流公司编号
        /// </summary>
        public string ExpressComCode { get; set; }
        /// <summary>
        /// 物流公司名
        /// </summary>
        public string ExpressComName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        #endregion

        /// <summary>
        /// 商品总销售金额(由orderDetail.SubTotalPrice汇总)
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 商品总销售金额3(商品总销售金额(TotalPrice) + 运费(PostFee))
        /// </summary>
        public decimal TotalPrice3 { get; set; }

        /// <summary>
        /// 退单金额(由orderDetail.BackPrice汇总)
        /// </summary>
        public decimal BackTotalPrice { get; set; }

        /// <summary>
        /// 订单类别
        /// 1.下单
        /// 2.退单
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 支付方式id
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付方式名称
        /// </summary>
        public string PayTypeName { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单详情列表
        /// </summary>
        public List<OrderDetailRecorded> OrderDetailRecordedList { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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

        #endregion
        
        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 是否已处理
        /// </summary>
        public bool IsProcessed { get; set; }

        /// <summary>
        /// 第三方流水号
        /// </summary>
        public string TPOrderNo { get; set; }

        /// <summary>
        /// 订单中是否有预付卡商品（true：有预付卡商品）
        /// </summary>
        public bool IsPrepaidCard { get; set; }

        /// <summary>
        /// 身份证名字
        /// </summary>
        public string IdentityName { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdentityNo { get; set; } 


        /// <summary>
        /// 传入Json
        /// </summary>
        public string InterFaceJson { get; set; }

        /// <summary>
        /// 调用接口返回结果
        /// </summary>
        public string InterFaceMsg { get; set; }

        /// <summary>
        /// 订单流水号前缀（POS机号）
        /// </summary>
        public string OrderNoPrefix { get; set; }
        
        /// <summary>
        /// 微信OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderRecorded()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
            OrderMode = OrderMode.Order;

            ExecuteCount = 0;
            IsProcessed = false;
        }

    }
}
