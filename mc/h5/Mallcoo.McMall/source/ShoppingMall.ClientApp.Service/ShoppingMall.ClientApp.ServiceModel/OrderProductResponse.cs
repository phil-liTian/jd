using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 接受和返回订单提交的数据
    /// </summary>
    public class OrderProductResponse
    {

    }
    /// <summary>
    /// 接收订单提交的数据
    /// </summary>
    public class OrderProductSModel {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 规格值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long SeckillID { get; set; }

        /// <summary>
        /// 拼团活动ID，拼团时必传
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 拼团阶梯ID，拼团时必传
        /// </summary>
        public long GLadderID { get; set; }
        
        /// <summary>
        /// 拼团订单ID，传入时表示参团，不传表示开团
        /// </summary>
        public long GOrderID { get; set; }
        
        /// <summary>
        /// 商户备注（同时也是率属于该商户下的所有商品的备注，也是Order备注）
        /// </summary>
        public string ClientRemark { get; set; }

        /// <summary>
        /// 运输方式（1：快递、2：EMS、3：平邮）
        /// </summary>
        public TransportFormType? TransportFormType { get; set; }

        /// <summary>
        /// 发货方式方式（1：自提、2：物流）
        /// </summary>
        public DeliverType DeliverType { get; set; }

        #region 用户预定配送时间
        /// <summary>
        /// 用户预定配送开始时间
        /// SBD:Support Booking Delivery
        /// </summary>
        public DateTime? SBDTimeStart { get; set; }

        /// <summary>
        /// 用户预定配送结束时间
        /// SBD:Support Booking Delivery
        /// </summary>
        public DateTime? SBDTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 备用字段1
        /// </summary>
        public string BackupField1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public string BackupField2 { get; set; }

        #region 分销字段

        /// <summary>
        /// 分销员号
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        #endregion

        /// <summary>
        /// 商品来源渠道类型
        /// </summary>
        public ChannelTypeEnum ChannelType { get; set; }
        /// <summary>
        /// 渠道码
        /// </summary>
        public string ChannelCode { get; set; }

        /// <summary>
        ///  预约提货 时间
        /// </summary>
        public int PickUpDay { get; set; }

        /// <summary>
        /// 预约提货 初始时段
        /// </summary>
        public string PickUpStartTime { get; set; }

        /// <summary>
        ///  预约提货 结束时段
        /// </summary>
        public string PickUpEndTime { get; set; }

        /// <summary>
        ///  预约提货 自提点
        /// </summary>
        public long PickUpAddrID { get; set; }

    }
    /// <summary>
    /// 订单提交的数据返回
    /// </summary>
    public class OrderSubmitInfoSModel {
        public long OrderTradeID { get; set; }

        public string OrderTradeNo { get; set; }

        public string PayOrderID { get; set; }

        public double Price { get; set; }

        public PayType PayType { get; set; }

        public bool MemberPay { get; set; }

        public OrderPayStatus OrderPayStatus { get; set; }

        public DateTime CreateTime { get; set; }

        public string MD5Str { get; set; }


        ///// <summary>
        ///// 抖音小程序下单所需参数Json字符串
        ///// </summary>
        //public string TiktokOrderParam { get; set; }

    }
}
