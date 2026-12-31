using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.TechTrans
{
    /// <summary>
    /// 获取会员基本信息
    /// </summary>
    public class GetOpenidOrCarNumberWebServiceRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public string MallId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 微信OpenId
        /// </summary>
        public string Openid { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CarNo { get; set; }
    }
    /// <summary>
    /// 获取会员基本信息
    /// </summary>
    public class GetOpenidOrCarNumberWebServiceResponse
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string VipCode { get; set; }
        /// <summary>
        /// 卡面号
        /// </summary>
        public string VipCardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 出生年份
        /// </summary>
        public string BirthdayYYYY { get; set; }
        /// <summary>
        /// 出生月份
        /// </summary>
        public string BirthdayMM { get; set; }
        /// <summary>
        /// 出生日
        /// </summary>
        public string BirthdayDD { get; set; }
        /// <summary>
        /// 性别（F:女 M:男 U:未知）
        /// </summary>
        public string Sex { get; set; }
        /// <summary>
        /// 加入日期 yyyy/MM/dd HH:mm:ss
        /// </summary>
        public string JoinDate { get; set; }
        /// <summary>
        /// 失效日期 yyyy/MM/dd HH:mm:ss
        /// </summary>
        public string ExpiryDate { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string Grade { get; set; }
        /// <summary>
        /// 是否白名单（0：否 1：是）
        /// </summary>
        public string Active { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
        public string VipId { get; set; }
        /// <summary>
        /// 会员有效积分
        /// </summary>
        public decimal Bonus { get; set; }
        /// <summary>
        /// 证件类型（0：身份证 1：军官证 2：驾驶证 3：其它证件）
        /// </summary>
        public string IdCardType { get; set; }
        /// <summary>
        /// 微信OpenId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 是否已冻结（0：否 1：是）
        /// </summary>
        public string IsFreeze { get; set; }
        /// <summary>
        /// 是否本商圈下的（0：否 1：是）
        /// </summary>
        public string IsThisCircle { get; set; }
        /// <summary>
        /// 开卡商场Id
        /// </summary>
        public string OpenCardMallId { get; set; }
        /// <summary>
        /// 商圈号
        /// </summary>
        public string CircleId { get; set; }
    }
}