using Mc.Custom.Entity.THGC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.THGC
{
    /// <summary>
    /// 试用申请
    /// </summary>
    public class OnTrialProductApplyResponse
    {
        /// <summary>
        /// 试用品ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 限购数量
        /// </summary>
        public int Limit { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 试用品名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 所需积分值
        /// </summary>
        public double Points { get; set; }
        /// <summary>
        /// 略缩图
        /// </summary>
        public string Sketch { get; set; }
        /// <summary>
        /// 当前用户是否有试用报告
        /// </summary>
        public bool UserHasReport { get; set; }
        /// <summary>
        /// 当前用户积分值
        /// </summary>
        public double UserBonus { get; set; }
    }
    /// <summary>
    /// 试用商品详情
    /// </summary>
    public class OnTrialProductDetailResponse : OnTrialProductApplyResponse
    {
        /// <summary>
        /// 全局已申请数量
        /// </summary>
        public long ApplyNum { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 状态说明
        /// </summary>
        public string txtStatus { get; set; }
        /// <summary>
        /// 申请条件
        /// </summary>
        public ApplyCondition Condition { get; set; }
        /// <summary>
        /// 试用报告配置
        /// </summary>
        public TrialReportConf TrialReport { get; set; }

        /// <summary>
        /// 奖励文案
        /// </summary>
        public string txtReward{get;set;}
        /// <summary>
        /// 是否可以使用
        /// </summary>
        public bool CanTrial { get; set; }
        /// <summary>
        /// 不可使用的原因
        /// </summary>
        public string CanotMsg { get; set; }
        /// <summary>
        /// 是否退货
        /// </summary>
        public bool IsReturn { get; set; }

    }
    /// <summary>
    /// 试用报告
    /// </summary>
    public class TrialReport
    {

    }

    /// <summary>
    /// 试用列表
    /// </summary>
    public class OnTrialProductListResponse
    {
        /// <summary>
        /// 试用商品id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 当前状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 状态对应的解释
        /// </summary>
        public string txtStatus { get; set; }
        /// <summary>
        /// 申请人数
        /// </summary>
        public long ApplyNum { get; set; }

    }

    public class TrialReportListResponse
    {
        /// <summary>
        /// 报告id
        /// </summary>
        public long TrialReportId { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get;set;}
        /// <summary>
        /// 评价人名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 评价图片
        /// </summary>
        public string Photo { get; set; }
    }

    public class TrialReportDetailResponse: TrialReportListResponse
    {
        /// <summary>
        /// 试用品名
        /// </summary>
        public string OnTrialName { get; set; }
        /// <summary>
        /// 所有用户上传的图片
        /// </summary>
        public List<string> Photos { get; set; } 
        /// <summary>
        /// 试用品图片
        /// </summary>
        public string OnTrialImg { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string Sketch { get; set; }
        /// <summary>
        /// 评价内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 用户卡等级
        /// </summary>
        public string CardLevelTitle { get; set; }
        /// <summary>
        /// 消耗的积分值
        /// </summary>
        public double Points { get; set; }
        /// <summary>
        /// 报告提交时间
        /// </summary>
        public DateTime SubmitTime { get; set; }
        /// <summary>
        /// 是否是当前用户
        /// </summary>
        public bool IsCsurrentUser { get; set; }
        /// <summary>
        /// 是否可以分享
        /// </summary>
        public bool CanShare { get; set; }
    }

    public class TrialOrderListResponse
    {
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 略缩图
        /// </summary>
        public string Sketch { get; set; }
        /// <summary>
        /// 试用商品名称
        /// </summary>
        public string OnTrialProductName { get; set; }
        /// <summary>
        /// 消耗积分
        /// </summary>
        public double Points { get; set; }
        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime ExchangeTime { get; set; }
        /// <summary>
        /// 订单状态
        /// -1：已退货
        /// 1：已完成
        /// 2：待评价
        /// 3：已评价
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// Status状态说明
        /// </summary>
        public string txtStatus
        {
            get
            {
                switch (Status)
                {
                    case -1:
                        return "已退货";
                    case 1:
                        return "待使用";
                    case 2:
                        return "待评价";
                    case 3:
                        return "已完成";
                    case 4:
                        return "已完成";
                }
                return null;
            }
        }

        public string remark
        {
            get
            {
                if(Status == 4)
                {
                    return "已过期";
                }
                return "";
            }
        }
        /// <summary>
        /// 试用报告id
        /// </summary>
        public long? TrialReportId { get; set; }
        /// <summary>
        /// 试用品ID
        /// </summary>
        public long OnTrialProductId { get; set; }
        /// <summary>
        /// 是否可以提交试用报告
        /// </summary>
        public bool CanTrialRepor { get; set; }
    }

    public class TrialOrderDetailResponse: TrialOrderListResponse
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 试用数量
        /// </summary>
        public int Number { get; set; }
        /// <summary>
        /// 券码业务编码
        /// </summary>
        public List<string> CouponDetailUseStatuses { get; set; }
        /// <summary>
        /// 券试用状态
        /// 1:已使用
        /// 0：未使用
        /// </summary>
        public int UseStatus { get; set; }

        public string txtUseStatus
        {
            get
            {
                if (UseStatus == 1)
                {
                    return "已使用";
                }
                else
                {
                    return "未使用";
                }
            }
        }
        public class CouponDetailUseStatus
        {
            /// <summary>
            /// 券码
            /// </summary>
            public string VCode { get; set; }
            /// <summary>
            /// 券业务编号
            /// </summary>
            public string BussinessID { get; set; }
            /// <summary>
            /// 使用状态
            /// </summary>
            public int UseStatus { get; set; }
            public string txtUseStatus
            {
                get
                {
                    switch (UseStatus)
                    {
                        case 1:
                            return "已使用";
                        case 2:
                            return "已过期";
                        case 3:
                            return "未使用";
                        case 4:
                            return "转赠";
                        case 5:
                            return "领取撤销（券作废）";
                        case 6:
                            return "废弃";
                        default:
                            return "";
                    }
                }
            }
        }
    }
}
