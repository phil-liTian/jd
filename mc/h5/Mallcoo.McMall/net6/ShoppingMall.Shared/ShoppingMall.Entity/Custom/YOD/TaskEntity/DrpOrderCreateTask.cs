using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD.TaskEntity
{
    /// <summary>
    /// 分销单生成任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpOrderCreateTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 1 下单 2 退单
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }


        /// <summary>
        /// 退单ID
        /// </summary>
        public long ReturnOrderID { get; set; }


        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UID { get; set; }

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
        /// 执行状态 1 不可执行 2 待执行 3 执行中 10 执行成功 99 执行失败
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 分销相关数据
        /// </summary>
        public List<DrpOrderCreateTaskItem> Items { get; set; }

        /// <summary>
        /// 自用提货
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 员工代下单单号
        /// </summary>
        public string DistributOrderNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 订单是否取消
        /// </summary>
        public bool IsCancel { get; set; }

        /// <summary>
        /// 是否创建钱包任务
        /// </summary>
        public bool CreateVaultTask { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpOrderCreateTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            Type = 1;
            Items = new List<DrpOrderCreateTaskItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="uid"></param>
        /// <param name="selfBuy"></param>
        public DrpOrderCreateTask(long mallID, long orderTradeID, long uid,bool selfBuy)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            UID = uid;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            SelfBuy = selfBuy;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            Type = 1;
            Items = new List<DrpOrderCreateTaskItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="isCancel"></param>
        public DrpOrderCreateTask(long mallID, long orderTradeID, bool isCancel)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            IsCancel = isCancel;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            Items = new List<DrpOrderCreateTaskItem>();
        }
    }

    /// <summary>
    /// 任务明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpOrderCreateTaskItem
    {

        /// <summary>
        ///分销商品规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 电商skuID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 电商商户ID
        /// </summary>

        public long RefShopID { get; set; }

        /// <summary>
        ///经销商收款对应商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单No
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单类型：1-物流订单 | 2-寄存订单
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        ///明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        ///库存批次ID
        /// </summary>
        public long StockItemID { get; set; }

        /// <summary>
        ///数量
        /// </summary>
        public int Quantity { get; set; }


        /// <summary>
        ///单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        ///订单金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 订单积分
        /// </summary>
        public decimal Bonus { get; set; }


        /// <summary>
        ///分享人
        /// </summary>
        public long ShareID { get; set; }


        /// <summary>
        /// 分享人用户类型  见DrpUserType 枚举
        /// </summary>
        public int SharerType { get; set; }

        /// <summary>
        /// 经销商UserID
        /// </summary>
        public long AgentID { get; set; }

        #region 平台

        /// <summary>
        /// 平台收款账户对应商户ID
        /// </summary>
        public long PlatformShopID { get; set; }

        /// <summary>
        /// 平台账号uid
        /// </summary>
        public long PlatformUserID { get; set; }

        /// <summary>
        /// 下单抽成(百分比) 如 10%即 10
        /// </summary>
        public decimal PkgBkgeRate { get; set; }

        /// <summary>
        /// 包装服务费(百分比)
        /// </summary>
        public decimal PkgSvcRate { get; set; }

        /// <summary>
        /// 客户复购抽成(百分比)
        /// </summary>
        public decimal ReBkgeRate { get; set; }
        #endregion


        #region 分销员
        /// <summary>
        /// 佣金比例
        /// </summary>
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 支付账号ID
        /// </summary>
        public long PayID { get; set; }

        /// <summary>
        /// 分销员ID
        /// </summary>
        public long UserID { get; set; }

        #endregion



        #region 上级分销
        /// <summary>
        /// 佣金比例
        /// </summary>
        public decimal SuperiorBkgeRate { get; set; }

        /// <summary>
        /// 支付账号ID
        /// </summary>
        public long SuperiorPayID { get; set; }

        /// <summary>
        /// 分销员ID
        /// </summary>
        public long SuperiorUserID { get; set; }


        #endregion



        /// <summary>
        /// 寄存服务费
        /// </summary>
        public decimal ServiceFee { get; set; }

        /// <summary>
        /// 寄存服务费 积分
        /// </summary>
        public decimal ServiceBonus { get; set; }

        public DrpOrderCreateTaskItem()
        {
        }

        public DrpOrderCreateTaskItem(long skuID, string refSkuID, long refShopID, long shopID
            , long orderID, string orderNo, int orderType, long orderDetailID
            , long stockItemID, int quantity, decimal price, decimal amount)
        {
            SkuID = skuID;
            RefSkuID = refSkuID;
            RefShopID = refShopID;
            ShopID = shopID;
            OrderID = orderID;
            OrderNo = orderNo;
            OrderType = orderType;
            OrderDetailID = orderDetailID;
            StockItemID = stockItemID;
            Quantity = quantity;
            Price = price;
            Amount = amount;
        }
    }
}
