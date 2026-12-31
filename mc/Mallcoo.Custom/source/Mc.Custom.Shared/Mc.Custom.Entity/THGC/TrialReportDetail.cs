using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.THGC
{
    /// <summary>
    /// 试用报告
    /// </summary>
    public class TrialReportDetail : LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 试用商品id
        /// </summary>
        public long OnTrialProductId { get; set; }
        /// <summary>
        /// 试用品名
        /// </summary>
        [SubDisplayName("试用品名", 0)]
        public string OnTrialProductName { get; set; }

        /// <summary>
        /// 试用品编号
        /// </summary>
        [SubDisplayName("试用品编号", 1)]
        public string OnTrialProductNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [SubDisplayName("订单编号", 2)]
        public string OrderNO { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("兑换时间", 3)]
        public DateTime ExchangeTime { get; set; }
        public string txtExchangeTime
        {
            get
            {
                return ExchangeTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }
        /// <summary>
        /// 报告提交时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("报告提交时间", 4)]
        public DateTime SubmitTime { get; set; }


        /// <summary>
        /// 券奖励发放状态
        /// 0：无奖励
        /// 1：未发放
        /// 2：已发放
        /// </summary>
        public int CouponRewardStatus { get; set; }


        /// <summary>
        /// 积分奖励发放状态
        /// 0：无奖励
        /// 1：未发放
        /// 2：已发放
        /// </summary>
        public int PointRewardStatus { get; set; }
        [BsonIgnore]
        [SubDisplayName("奖励发放状态", 5)]
        public string txtRewardStatus
        {
            get
            {
                if(CouponRewardStatus==2|| PointRewardStatus == 2)
                {
                    return "已发放";
                }
                if(CouponRewardStatus == 1 || PointRewardStatus == 1)
                {
                    return "未发放";
                }
                if (CouponRewardStatus == 0 && PointRewardStatus == 0)
                {
                    return "无奖励";
                }
                return "";
            }
        }

        /// <summary>
        /// 是否展示
        /// </summary>
        public bool IsShow { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public double Weight { get; set; } = 0;
        /// <summary>
        /// 审核状态
        /// 0：未审核
        /// 1：已通过
        /// 2：审核不通过
        /// </summary>
        public int ApplyStatus { get; set; }
        [BsonIgnore]
        [SubDisplayName("审核状态", 6)]
        public string txtApplyStatus
        {
            get
            {
                switch (ApplyStatus)
                {
                    case 1:
                        return "已通过";
                    case 2:
                        return "审核不通过";
                    default:
                        return "未审核";
                }
            }
        }
        /// <summary>
        /// 标题
        /// </summary>
        [SubDisplayName("标题", 7)]
        public string Title { get; set; }
        /// <summary>
        /// 正文内容
        /// </summary>
        [SubDisplayName("内容", 8)]
        public string Content { get; set; }
        /// <summary>
        /// 用户上传的图片
        /// </summary>
        public List<string> Photos { get; set; }

        [BsonIgnore]
        [SubDisplayName("图片地址", 6)]
        public string txtPhotos{get;set;}
        /// <summary>
        /// 试用报告状态
        /// 0：保存
        /// 1：提交
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        [SubDisplayName("用户名称", 7)]
        [BsonIgnore]
        public string userName { get { return base.UserName; } }
        /// <summary>
        /// 会员卡
        /// </summary>
        [SubDisplayName("会员卡", 8)]
        [BsonIgnore]
        public string cardNo { get { return base.CardNo; } }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("手机号", 9)]
        [BsonIgnore]
        public string mobile { get { return base.Mobile; } }
    }


    public class ReadImgTrialReportDetail: TrialReportDetail
    {
        /// <summary>
        /// 图片集合
        /// </summary>
        public List<ImageAndOriginImg> Image { get; set; }
    }
    public class ImageAndOriginImg
    {
        public string Image { get; set; }
        public string originImg { get; set; }
    }
}
