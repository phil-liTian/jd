using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 定制订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrder : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        ///// <summary>
        ///// 活动Id
        ///// </summary>
        //public long ActID { get; set; }

        /// <summary>
        /// 原订单ID（Order表）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 原订单编号  （Order表）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 原交易单ID  （OrderTrade表）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public double PostFee { get; set; }

        /// <summary>
        /// 服务费-寄存总费用
        /// </summary>
        public double ServiceFee { get; set; }


        /// <summary>
        /// 服务费 目前酒鬼酒寄存服务费-积分
        /// </summary>
        public decimal ServiceBonus { get; set; }

        /// <summary>
        /// 退服务费-寄存总费用
        /// </summary>
        public double BackServiceFee { get; set; }


        /// <summary>
        /// 退服务费 目前酒鬼酒寄存服务费-积分
        /// </summary>
        public decimal BackServiceBonus { get; set; }

        /// <summary>
        /// 订单退款总金额
        /// </summary>
        public double BackTotalPrice { get; set; }

        /// <summary>
        /// 订单退款总积分
        /// </summary>
        public double BackPoints { get; set; }

        /// <summary>
        /// 退运费
        /// </summary>
        public double BackPostFee { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }
        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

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


        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 定制开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 定制结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 收货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 订单完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CompleteTime { get; set; }


        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 下单人会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 会员卡等级名称
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 是否续费
        /// </summary>
        public bool IsRenew { get; set; }

        /// <summary>
        /// 订单类型 0、1 普通订单  2 经销商自用提货订单  
        /// </summary>
        public CustomOrderType OrderType { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public COrderStatus COrderStatus { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }


        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }


        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }


        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 是否已打印 1 已打印
        /// </summary>
        public int Reprint { get; set; }

        /// <summary>
        /// 线下汇款状态
        /// </summary>
        public RemitStatusEnum RemitStatus { get; set; }

        /// <summary>
        /// 下单人 用户类型
        /// </summary>
        public DrpUserType UserType { get; set; }

        /// <summary>
        /// 绑定上级ID
        /// </summary>
        public long BindUserID { get; set; }

        /// <summary>
        /// 绑定上级 用户类型
        /// </summary>
        public DrpUserType BindUserType { get; set; }

        /// <summary>
        /// 绑定上级 用户二级类型
        /// </summary>
        public DrpUserType BindUserSecType { get; set; }

        /// <summary>
        /// 绑定上级用户等级：0-无 | 1-一级 | 2-二级
        /// </summary>
        public int BindUserLevel { get; set; }

        /// <summary>
        /// 绑定上级姓名
        /// </summary>
        public string BindUserName { get; set; }

        /// <summary>
        /// 绑定上级手机号
        /// </summary>
        public string BindUserMobile { get; set; }

        /// <summary>
        /// 绑定平台用户
        /// </summary>
        public string PlatformUserName { get; set; }

        /// <summary>
        /// 绑定平台用户手机号
        /// </summary>
        public string PlatformUserMobile { get;set; }

        /// <summary>
        /// 所属上级分享官名称
        /// </summary>
        public string ParentDistributorName { get; set; }

        /// <summary>
        /// 所属上级分享官手机号
        /// </summary>
        public string ParentDistributorMobile { get; set; }

        /// <summary>
        /// 绑定上级 员工分享官类型 
        /// 若为 BindUserType=2 并且是yod excel中导入的 则为员工分享官 
        /// 若为 BindUserType=7 并且是yod excel中导入的 则为员工 
        /// </summary>
        public DrpUserType BindDistrType { get; set; }

        /// <summary>
        /// 订单来源 
        /// </summary>
        public CustomSourceType SourceType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        /// <returns></returns>
        public string Address()
        {
            if (this.DeliverType == CDeliverTypeEnum.Logistics)
            {
                var arr = new List<string>();
                if (!string.IsNullOrWhiteSpace(this.Province))
                {
                    arr.Add(this.Province);
                }
                if (!string.IsNullOrWhiteSpace(this.City))
                {
                    arr.Add(this.City);
                }
                if (!string.IsNullOrWhiteSpace(this.District))
                {
                    arr.Add(this.District);
                }
                if (!string.IsNullOrWhiteSpace(this.Town))
                {
                    arr.Add(this.Town);
                }
                if (!string.IsNullOrWhiteSpace(this.ReceiveAddress))
                {
                    arr.Add(this.ReceiveAddress);
                }
                return string.Join(",", arr);
            }
            else
            {
                return "";
            }
        }

        #region erp 状态

        /// <summary>
        /// 邮寄单状态  默认 1 待制标
        /// </summary>
        public OrderPostStatusEnum OrderPostStatus { get; set; }

        /// <summary>
        /// 寄存单状态 默认 1 待制标
        /// </summary>
        public OrderDepositStatusEnum OrderDepositStatus { get; set; }
        #endregion

        /// <summary>
        /// 支付交易单号
        /// </summary>
        public List<string> TransactionIds { get; set; }

        /// <summary>
        /// 批量定制单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量定制单No
        /// </summary>
        public string BCOrderNo { get; set; }


        /// <summary>
        /// 快递面单重新打印【1、需重新打印】
        /// </summary>
        public int ExpressReprint { get; set; } = 0;


        /// <summary>
        /// 订单备注，
        /// </summary>
        public string Note { get; set; }


        /// <summary>
        /// 发票开具方式
        /// </summary>
        public InvoiceIssuedType InvoiceType { get; set; }

        /// <summary>
        /// 所属渠道 0 无 1 酉无忌自拓 2 酒鬼酒（厂家） 3 服务商（名庄荟）
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 所属渠道描述
        /// </summary>
        public string ChannelDesc { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomOrder()
        {
            Status = Status.Normal;
            OrderPostStatus = OrderPostStatusEnum.MakeTag;
            OrderDepositStatus = OrderDepositStatusEnum.MakeTag;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            OrderType = CustomOrderType.Normal;
            RemitStatus = RemitStatusEnum.None;
        }
    }
}
