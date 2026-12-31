using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.HaiGuan
{
    /// <summary>
    /// 上报海关任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReportCustomsTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单No（Order.OrderNo）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 海关发起请求时，平台接收的会话ID。
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// 调用时的系统时间(两分钟时间内)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ServiceTime { get; set; }

        /// <summary>
        /// 支付原始数据表头
        /// </summary>
        public PayExchangeInfoHeadModel PayExchangeInfoHead { get; set; }

        /// <summary>
        /// 支付原始数据表体
        /// </summary>
        public List<PayExchangeInfo> PayExchangeInfoList { get; set; }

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
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 任务更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ReportCustomsTask()
        {
            PayExchangeInfoHead = new PayExchangeInfoHeadModel();
            PayExchangeInfoList = new List<PayExchangeInfo>();
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderNo"></param>
        /// <param name="sessionID"></param>
        /// <param name="serviceTime"></param>
        public ReportCustomsTask(long mallID, string orderNo, string sessionID, DateTime serviceTime)
        {
            MallID = mallID;
            OrderNo = orderNo;
            SessionID = sessionID;
            ServiceTime = serviceTime;
            PayExchangeInfoHead = new PayExchangeInfoHeadModel();
            PayExchangeInfoList = new List<PayExchangeInfo>();
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 支付原始数据表头
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayExchangeInfoHeadModel {

        /// <summary>
        /// 企业系统生成36位唯一序号（英文字母大写）
        /// </summary>
        public string Guid { get; set; }

        /// <summary>
        /// 跨境电商平台企业向支付企业发送的原始信息
        /// </summary>
        public string InitalRequest { get; set; }

        /// <summary>
        /// 支付企业向跨境电商平台企业反馈的原始信息
        /// </summary>
        public string InitalResponse { get; set; }

        /// <summary>
        /// 电商平台代码-电商平台的海关注册登记编号
        /// </summary>
        public string EbpCode { get; set; }

        /// <summary>
        /// 支付企业代码-支付企业的海关注册登记编号
        /// </summary>
        public string PayCode { get; set; }

        /// <summary>
        /// 交易流水号-交易唯一编号（可在央行认可的机构验证）
        /// </summary>
        public string PayTransactionId { get; set; }

        /// <summary>
        /// 交易金额- 实际交易金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 币制-实际交易币制（海关编码）
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// 验核机构-1-银联 2-网联 3-其他
        /// </summary>
        public string VerDept { get; set; }

        /// <summary>
        /// 交易成功时间- 交易支付时间 时间戳
        /// </summary>
        public string TradingTime { get; set; }

    }

    /// <summary>
    /// 支付原始数据表体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayExchangeInfo { 
    
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public List<Goods> GoodsInfo { get; set; }

        /// <summary>
        /// 收款账号
        /// </summary>
        public string RecpAccount { get; set; }

        /// <summary>
        /// 收款企业代码
        /// </summary>
        public string RecpCode { get; set; }

        /// <summary>
        /// 收款企业名称
        /// </summary>
        public string RecpName { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public PayExchangeInfo()
        {
            GoodsInfo = new List<Goods>();
        }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Goods
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string GName { get; set; }

        /// <summary>
        /// 商品展示链接地址
        /// </summary>
        public string ItemLink { get; set; }
    }
}
