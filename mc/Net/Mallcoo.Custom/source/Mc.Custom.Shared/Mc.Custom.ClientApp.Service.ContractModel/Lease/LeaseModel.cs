using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Lease
{
    #region 租借配置
    public class LeaseConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
    }

    public class LeaseConfigResponse : ResponseModel<LeaseConfigModel>
    {

    }

    public class LeaseConfigModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 仅预约
        /// </summary>
        public bool IsOnlyReservation { get; set; }

        /// <summary>
        /// 单人租借物品总数
        /// </summary>
        public int LeaseCountLimit { get; set; }

        /// <summary>
        /// 提货期限(小时)
        /// </summary>
        public double DeliveryDeadline { get; set; }

        /// <summary>
        /// 租借物品库存提醒
        /// </summary>
        public bool IsInventoryReminder { get; set; }

        /// <summary>
        /// 低库存数
        /// </summary>
        public int InventoryLowNum { get; set; }

        /// <summary>
        /// 领取地点
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 租借须知
        /// </summary>
        public string Info { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ServiceTel { get; set; }

        /// <summary>
        /// 是否开启必读
        /// </summary>
        public bool IsOpenProtocol { get; set; }
        /// <summary>
        /// 物品租借协议
        /// </summary>
        public string LeaseProtocol { get; set; }
        /// <summary>
        /// 积分兑换现金比例 1元=100积分默认
        /// </summary>
        public int BonusExchange { get; set; } = 100;

        /// <summary>
        /// 预约成功提醒文案
        /// </summary>
        public string SuccessfullyBooked { get; set; }
    }
    #endregion

    #region 租借物品
    public class LeaseItemsRequest : RequestModel
    {
        public long MallID { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 租借物品信息（内部服务调用，UID 由入参传入，不依赖登录 Token）
    /// </summary>
    public class LeaseItemsByUIDRequest : LeaseItemsRequest
    {
        public long UID { get; set; }
        
        /// <summary>
        /// 物品ID列表（可选），用于批量查询指定物品
        /// </summary>
        public List<long> ItemIDs { get; set; }
    }
    public class LeaseItemRequest : RequestModel
    {
        public long ID { get; set; }
        public long MallID { get; set; }
    }

    public class LeaseTotalItemsResponse: ResponseModel<LeaseTotalItemModel>
    {

    }

    public class LeaseTotalItemModel
    {
        public long TotalCount { get; set; }
        public List<LeaseItemModel> LeaseItems { get; set; }
    }

    public class LeaseItemsResponse : ResponseModel<List<LeaseItemModel>>
    {

    }
    public class PayLeaseItemInfoResponse : ResponseModel<PayLeaseItemInfoModel>
    { 
    
    }
    public class LeaseItemResponse : ResponseModel<LeaseItemModel>
    {

    }

    public class LeaseItemModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 物品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 押金金额
        /// </summary>
        public double Amount { get; set; }

        ///// <summary>
        ///// 不同卡级押金金额
        ///// </summary>
        //public List<CardLevelMoney> CardLevelAmountList { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// 单人重复租借数
        /// </summary>
        public int LeaseLimit { get; set; }

        /// <summary>
        /// 租借期限-天
        /// </summary>
        public int LeaseDateLimit { get; set; }
        /// <summary>
        /// 租借期限-时间
        /// </summary>
        public TimeSpan LeaseTimeLimit { get; set; }
        /// <summary>
        /// 该用户借了多少个
        /// </summary>
        public int count { get; set; }
        public LeaseItemModelStatus Status { get; set; }
        public string NearTime { get; set; }

        /// <summary>
        /// 提醒文案
        /// 1. 固定时段当天可租借时段提醒："可租借时段：每日XX:XX前"
        /// 2. 库存为0提醒："已租完"
        /// 3. 租借上限提醒："该物品租借次数已达上限（X/X）"
        /// </summary>
        public string RemindTip { get; set; }
        /// <summary>
        /// 不可用 置灰
        /// </summary>
        public bool DisableLease { get; set; }

        /// <summary>
        /// 物品租借期限
        /// </summary>
        public LeaseDateLimitType DateLimitType { get; set; } = LeaseDateLimitType.FixedTimeInterval;
        /// <summary>
        /// 物品租借期限
        /// </summary>
        public double? LeaseTimeLimitEF { get; set; }
        public LeaseItemModel()
        {
            Status = LeaseItemModelStatus.Normal;
        }
        public bool IsOpenBonusExchange { get; set; }
        /// <summary>
        /// 使用费配置
        /// </summary>
        public ServiceCharge ServiceCharge { get; set; }

        /// <summary>
        /// 会员卡样ID
        /// </summary>
        public long CardTypeID { get; set; }
        public int BonusExchange { get; set; } = 100;
        public string ItemRemark { get; set; }
        /// <summary>
        /// 元/小时， 不足半小时不收费
        /// </summary>
        public decimal OverTimeMoney { get; set; }
        /// <summary>
        /// 超时费上限
        /// </summary>
        public decimal? OverTimeMoneyLimit { get; set; }
        /// <summary>
        /// 库存分配
        /// </summary>
        public List<StockAddress> StockAddressList { get; set; }

        /// <summary>
        /// 判断当前会员是否可以专享
        /// </summary>
        public bool IsForVIP { get; set; }
        /// <summary>
        /// 是否开启会员专享配置
        /// </summary>
        public bool IsOpenMemberCardConfig { get; set; }

        /// <summary>
        /// 会员专享 卡等级配置
        /// </summary>
        public List<MemberCardConfig> MemberCardConfigList { get; set; }

        /// <summary>
        /// 引导升级页地址
        /// </summary>
        public string UpgradeUrl { get; set; }

        /// <summary>
        /// 押金 使用费 卡级名称
        /// </summary>
        public List<CardLevelCost> CardLevelCostList { get; set; }

        /// <summary>
        /// 物品报失退货租借机会
        /// </summary>
        public bool IsLossReturned { get; set; }
        /// <summary>
        /// 归还和领取是否同一点  
        /// </summary>
        public bool IsSameAddress { get; set; }
    }

    /// <summary>
    /// 不同卡级金额
    /// </summary>
    public class CardLevelCost
    {

        //摘要:
        //     会员卡名称
        public string Title { get; set; }
        public long CardID { get; set; }
        public double Amount { get; set; }
        public double Money { get; set; }


    }
    public class LeaseItemDetailModel : LeaseItemModel
    {
        public ServiceCharge ServiceCharge { get; set; }
        public bool IsOpenBonusExchange { get; set; }
        public int BonusExchange { get; set; } 
        /// <summary>
        /// 使用时间
        /// </summary>
        public TimeSpan UseTime { get; set; }
        /// <summary>
        /// 超时时间
        /// </summary>
        public TimeSpan OverTime { get; set; }
            
    }
    #endregion

    #region 预约
    public class BookLeaseRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 数量默认是1
        /// </summary>
        public int Count { get; set; } = 1;

        /// <summary>
        /// 货物ID
        /// </summary>
        public long LID { get; set; }
        /// <summary>
        /// 领取地点
        /// </summary>
        public string AddressId { get; set; }

        /// <summary>
        /// 支付成功URL
        /// </summary>
        public string CallbackUrl { get; set; }
    }
    public class PayUseFeeRequest : RequestModel
    {
        public long MallID { get; set; }
        public string AddressId { get; set; }
        public decimal UseMoney { get; set; }
        public decimal OverMoney { get; set; }
        public double UseBonus { get; set; }
        public string OrderNo { get; set; }

        public decimal Bous2Money { get; set; }
        public long LID { get; set; }
        public int Count { get; set; }
        public string CallbackUrl { get; set; }
    }
    public class GetPayLeaseInfoRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        public string OrderNo { get; set; }

        /// <summary>
        /// 货物ID
        /// </summary>
        public long LID { get; set; }

    }
    public class PayLeaseItemInfoModel
    {
        public ServiceCharge ServiceCharge { get; set; }
        public decimal OverMoney { get; set; }

        public decimal UseMoney { get; set; }
        public decimal AvailableMoney { get; set; }
        public double AvailableBonus { get; set; }
        public bool IsOpenBonusExchange { get; set; }
        public int BonusExchange { get; set; }
        public LeaseOrderStatus Status { get; set; }
        /// <summary>
        /// 使用时间
        /// </summary>
        public decimal UseTime { get; set; }
        /// <summary>
        /// 超时时间
        /// </summary>
        public decimal OverTime { get; set; }
        /// <summary>
        /// 元/半小时， 不足半小时不收费
        /// </summary>
        public decimal OverTimeMoney { get; set; }
        public decimal? OverTimeMoneyLimit { get; set; }

        public double TotleBonus { get; set; }
        public DateTime UseStartTime { get; set; }

        public DateTime UseEndTime { get; set; }
        public long LID { get; set; }

        public double Amount { get; set; }
        public int Num { get; set; }

        public decimal TotalMoney { get; set; }

        #region 新增字段20230620
        /// <summary>
        /// 总费用：可用积分
        /// </summary>
        public double TotalUseBonus { get; set; }
        /// <summary>
        /// 总费用：扣除积分后 费用
        /// </summary>
        public decimal TotalUseMoney { get; set; }
        /// <summary>
        /// 物品名称
        /// </summary>
        public string LName { get; set; }
        /// <summary>
        /// 物品图片
        /// </summary>
        public string LImage { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 领取点配置
        /// </summary>
        public StockAddress ReceivekAddress { get; set; }
        /// <summary>
        /// 限制归还时间
        /// </summary>
        public DateTime? RemandLimitTime { get; set; }
        /// <summary>
        /// 租借时间
        /// </summary>
        public DateTime? LeaseTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 租借物品说明
        /// </summary>
        public string ItemRemark { get; set; }
        /// <summary>
        /// 支付单状态
        /// </summary>
        public LeaseOrderStatus UFStatus { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        #endregion

    }
    public class BookLeaseModel
    {

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 租借地点
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime TakeTime { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 1 无需支付
        /// 0 需要支付
        /// </summary>

        public int PaySuccess { get; set; }
    }
    #endregion

    #region 租借页面需要的配置
    public class LeaseItemsConfigRequest : RequestModel
    {

        public long MallID { get; set; }
    }
    public class LeaseItemsConfigResponse : ResponseModel<LeaseItemsConfigModel>
    {

    }
    public class LeaseItemsConfigModel
    {
        /// <summary>
        /// 预约总数
        /// </summary>
        public int BookStatisticsCount { get; set; }
        /// <summary>
        /// 仅预约
        /// </summary>
        public bool IsOnlyReservation { get; set; }
        /// <summary>
        ///  单人租借物品总数
        /// </summary>
        public int LeaseCountLimit { get; set; }

    }
    #endregion

    #region 订单
    public class LeaseOrdersRequest : RequestModel
    {
        public long MallID { get; set; }
        public LeaseOrderStatus? Status { get; set; }
        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;

    }
    public class LeaseOrdersResponse : ResponseModel<List<LeaseOrdersModel>>
    {

    }
    public class LeaseOrdersModel
    { /// <summary>
      /// 主键
      /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 物品ID
        /// </summary>
        public long LID { get; set; }

        /// <summary>
        /// 物品名称
        /// </summary>
        public string LName { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 租借数量
        /// </summary>
        public int Num { get; set; }
        /// <summary>
        /// 押金金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 预约时间
        /// </summary>
        public DateTime? ReservationTime { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? PayTime { get; set; }
        /// <summary>
        /// 租借时间
        /// </summary>
        public DateTime? LeaseTime { get; set; }
        /// <summary>
        /// 归还时间
        /// </summary>
        public DateTime? RemandTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public LeaseOrderStatus Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? PayEndTime
        {
            get
            {
                if (this.Status == LeaseOrderStatus.WaitPay)
                {
                    return this.CreateTime.AddMinutes(20);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// 逾期提示信息
        /// </summary>
        public string OverdueInfo { get; set; }

        /// <summary>
        /// 限制归还时间
        /// </summary>
        public DateTime? RemandLimitTime { get; set; }
        /// <summary>
        /// 使用费配置
        /// </summary>
        public ServiceCharge ServiceCharge { get; set; }
        /// <summary>
        /// 领取点配置
        /// </summary>
        public StockAddress ReceivekAddress { get; set; }
        /// <summary>
        /// 是否开启积分支付
        /// </summary>
        public bool IsOpenBonusExchange { get; set; }
        public decimal OverTimeMoney { get; set; }
        public decimal? OverTimeMoneyLimit { get; set; }

        #region 新增字段20230620
        /// <summary>
        /// 使用费抵扣积分
        /// </summary>
        public double? UFUseBonus { get; set; }
        /// <summary>
        /// 使用费 
        /// </summary>
        public double? UFAmount { get; set; }
        /// <summary>
        /// 物品图片
        /// </summary>
        public string LImage { get; set; }
        /// <summary>
        /// 总费用 使用费+超时费
        /// </summary>
        public decimal TotalMoney { get; set; }
        /// <summary>
        /// 总费用：可用积分
        /// </summary>
        public double TotalUseBonus { get; set; }
        /// <summary>
        /// 总费用：扣除积分后 费用
        /// </summary>
        public decimal TotalUseMoney { get; set; }
        /// <summary>
        /// 使用费
        /// </summary>
        public decimal UseMoney { get; set; }
        /// <summary>
        /// 超时费
        /// </summary>
        public decimal OverMoney { get; set; }
        /// <summary>
        /// 用户可用积分
        /// </summary>
        //public double TotalBonus { get; set; }
        /// <summary>
        /// 使用时长
        /// </summary>
        public decimal UseTime { get; set; }
        /// <summary>
        /// 超时时长
        /// </summary>
        public decimal OverTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? UFCreateTime { get; set; }
        /// <summary>
        /// 使用费 支付单状态
        /// </summary>
        public LeaseOrderStatus UFStatus { get; set; }

        /// <summary>
        /// 使用费 支付单ID
        /// </summary>
        public string UFPayOrderID { get; set; }
        /// <summary>
        /// 使用费 支付结束时间
        /// </summary>
        public DateTime? UFPayEndTime
        {
            get
            {
                if (this.UFStatus == LeaseOrderStatus.WaitPay)
                {
                    if (this.UFCreateTime.HasValue)
                    {
                        return this.UFCreateTime.Value.AddMinutes(20);
                    }
                    return null;
                }
                else
                {
                    return null;
                }
            }
        }
        #endregion

        #region 20230831增加已归还待支付状态
        /// <summary>
        /// 归还地点
        /// 已归还待支付，需要用到归还点信息
        /// </summary>
        public StockAddress RemandAddress { get; set; }
        #endregion
    }

    public class LeaseResultRequest : RequestModel
    {
        public long MallID { get; set; }

        public string OrderNo { get; set; }
    }
    /// <summary>
    /// 查询订单待支付状态返回值
    /// </summary>
    public class LeaseStatusModel
    {

        /// <summary>
        /// 租借地点
        /// </summary>
        public string Address { get; set; }
        public string AddressId { get; set; }


        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
      
        /// <summary>
        /// 订单状态
        /// </summary>
        public LeaseOrderStatus Status { get; set; }
    }

    /// <summary>
    /// 查询订单信息接口返回
    /// </summary>

    public class LeaseResultModel : LeaseStatusModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime TakeTime { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ServiceTel { get; set; }

        /// <summary>
        /// 预约成功提醒文案
        /// </summary>
        public string SuccessfullyBooked { get; set; }

    }
    public class cancelOrderRequest : RequestModel
    {
        public long MallID { get; set; }

        public string OrderNo { get; set; }
    }
    public class UpdateOrderRequest : RequestModel
    {
        public long MallID { get; set; }

        public string FileUrl { get; set; }
    }
    #endregion
}
