
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车费退款单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkFeeRefundOrder : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 第三方车场编码
        /// </summary>
        public string ThirdParkCode { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 交易编号
        /// </summary>
        public string RefundOrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台交易编号
        /// </summary>
        public string RefundPaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付中心退款单ID
        /// </summary>
        public string PayCenterRefundOrderID { get; set; }

        /// <summary>
        /// 车场订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public double OrderPrice { get; set; }

        /// <summary>
        /// 可退金额
        /// </summary>
        public double RefundPrice { get; set; }

        /// <summary>
        /// 已申请退款金额
        /// </summary>
        public double RefundApplyPrice { get; set; }

        /// <summary>
        /// 已退金额
        /// </summary>
        public double RefundedPrice { get; set; }

        /// <summary>
        /// 抵扣明细
        /// </summary>
        public List<DeductionDetail> DeductionDetails { get; set; }

        /// <summary>
        /// 退款标识
        /// </summary>
        public List<int> RefundFlag { get; set; }

        /// <summary>
        /// 已退标识
        /// </summary>
        public List<int> RefundedFlag { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public Enum.RefundStatus RefundStatus { get; set; }

        /// <summary>
        /// 退款申请ID（系统为0）
        /// </summary>
        public long RefundApplyID { get; set; }

        /// <summary>
        /// 退款申请名称
        /// </summary>
        public string RefundApplyName { get; set; }

        /// <summary>
        /// 退款申请备注
        /// </summary>
        public string RefundApplyMemo { get; set; }

        /// <summary>
        /// 执行回滚次数
        /// </summary>
        public int RefundTryTimes { get; set; }

        /// <summary>
        /// 订单生成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 订单最后一次更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        /// <summary>
        /// 重试时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReTryTime { get; set; }

        /// <summary>
        /// 新版退款标识
        /// </summary>
        public List<string> RefundOrderRecordList { get; set; }

        /// <summary>
        /// 新版已退标识
        /// </summary>
        public List<string> RefundedOrderRecordList { get; set; }

        /// <summary>
        /// job执行状态 false|可执行，true|已执行
        /// </summary>
        public bool? Executed { get; set; }

        public ParkFeeRefundOrder()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public ParkFeeRefundOrder(ParkFeeOrder order, long applyId = 0, string applyName = "业务系统", string memo = "")
        {
            MallID = order.MallID;
            ParkID = order.ParkID;
            ThirdParkCode = order.ThirdParkCode;
            OrderID = order.ID;
            OrderTradeNo = order.OrderTradeNo;
            OrderPrice = order.OrderPrice;
            RefundStatus = Enum.RefundStatus.WaitRefundAuto;
            DeductionDetails = order.DeductionDetails;

            RefundFlag = new List<int>();
            foreach (var item in DeductionDetails)
            {
                if (item.Amount > 0 || item.Minutes > 0)
                    RefundFlag.Add((int)item.Type);
            }

            switch (order.VerifyStatus)
            {
                case VerifyStatus.BounsVerifyFail:
                    RefundFlag.Remove((int)DeductionType.Bonus);
                    break;
                case VerifyStatus.CouponVerifyFail:
                    RefundFlag.Remove((int)DeductionType.Coupon);
                    break;
                case VerifyStatus.RightVerifyFail:
                    RefundFlag.Remove((int)DeductionType.Right);
                    break;
                case VerifyStatus.ThirdPrivilegeVerifyFail:
                    RefundFlag.Remove((int)DeductionType.ThirdPrivilege);
                    break;                                                                                                                                                                                                                                                                                                                                                                                                                                   
                case VerifyStatus.AllowanceVerifyFail:
                    RefundFlag.Remove((int)DeductionType.Allowance);
                    break;
                default:
                    break;
            }
            //新版优惠 add by zh 2018.8.3
            RefundOrderRecordList = new List<string>();
            RefundedOrderRecordList = new List<string>();
            var listFailRecord = !string.IsNullOrWhiteSpace(order.VerifyFailRecord) ? order.VerifyFailRecord.Split(',').ToList() : new List<string>();
            foreach (var item in DeductionDetails)
            {
                if (!string.IsNullOrEmpty(item.OrderRecord) && (item.Amount > 0 || item.Minutes > 0))
                {
                    if (listFailRecord.Contains(item.OrderRecord))
                    {
                        continue;
                    }
                    RefundOrderRecordList.Add(item.OrderRecord);
                }
            }

            //var verifyFailed = RefundOrderRecordList.Find(x => x == order.VerifyFailRecord);
            //if (verifyFailed != null)
            //{
            //    RefundOrderRecordList.Remove(verifyFailed);
            //}


            RefundedFlag = new List<int>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;

            RefundApplyID = applyId;
            RefundApplyName = applyName;
            RefundApplyMemo = memo;
            Executed = false;
        }
    }
}
