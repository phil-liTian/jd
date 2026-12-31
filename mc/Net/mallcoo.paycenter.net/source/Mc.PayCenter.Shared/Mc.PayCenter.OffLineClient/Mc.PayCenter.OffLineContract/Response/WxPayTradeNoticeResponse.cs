using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.OffLineContract.Response
{
    public class WxPayTradeNotice
    {
        /// <summary>
        /// 通知ID，通知的唯一ID
        /// </summary>
        [HttpParameter("id")]
        public string Id { get; set; }

        /// <summary>
        /// create_time
        /// </summary>
        [HttpParameter("create_time")]
        public string Create_Time { get; set; }

        /// <summary>
        /// 通知类型，通知的类型，支付成功通知的类型为TRANSACTION.SUCCESS
        /// </summary>event_type
        [HttpParameter("event_type")]
        public string Event_Type { get; set; }

        /// <summary>
        /// 通知数据类型，通知的资源数据类型，支付成功通知为encrypt-resource
        /// </summary>  resource_type
        [HttpParameter("resource_type")]
        public string Resource_Type { get; set; }

        /// <summary>
        ///回调摘要
        /// </summary>
        [HttpParameter("summary")]
        public string Summary { get; set; }
        /// <summary>
        /// 通知数据，通知资源数据
        /// </summary>
        [HttpParameter("resource")]
        public ResorceEntity Resource { get; set; }
    }


    /// <summary>
    /// 通知资源数据
    /// </summary>
    public class ResorceEntity
    {
        /// <summary>
        /// 加密算法类型,目前只支持AEAD_AES_256_GCM
        /// </summary>
        [HttpParameter("algorithm")]
        public string Algorithm { get; set; }
        /// <summary>
        /// 数据密文，Base64编码后的支付结果数据密文
        /// </summary>
        [HttpParameter("ciphertext")]
        public string Ciphertext { get; set; }
        /// <summary>
        ///原始回调类型
        /// </summary>
        [HttpParameter("original_type")]
        public string Original_Type { get; set; }
        /// <summary>
        /// 附加数据
        /// </summary>
        [HttpParameter("associated_data")]
        public string Associated_Data { get; set; }
        /// <summary>
        /// 随机串，加密使用的随机串
        /// </summary>
        [HttpParameter("nonce")]
        public string Nonce { get; set; }
    }

    /// <summary>
    /// 数据密文，Base64编码后的支付结果数据密文
    /// </summary>
    public class WxTradeNoticeData
    {
        /// <summary>
        /// 商圈商户号
        /// </summary>
        [HttpParameter("mchid")]
        public string Mchid { get; set; }

        /// <summary>
        /// 商圈商户名称
        /// </summary>
        [HttpParameter("merchant_name")]
        public string Merchant_Name { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        [HttpParameter("shop_name")]
        public string Shop_Name { get; set; }

        /// <summary>
        /// 门店编号
        /// </summary>
        [HttpParameter("shop_number")]
        public string Shop_Number { get; set; }
        /// <summary>
        /// 用户openid
        /// </summary>
        [HttpParameter("openid")]
        public string Openid { get; set; }
        /// <summary>
        /// 微信会员卡code
        /// </summary>
        [HttpParameter("code")]
        public string Code { get; set; }

        /// <summary>
        /// 小程序appid，顾客授权时使用的小程序的appid
        /// </summary>
        [HttpParameter("appid")]
        public string Appid { get; set; }

        /// <summary>
        /// 交易完成时间
        /// </summary>
        [HttpParameter("time_end")]
        public string Time_End { get; set; }

        /// <summary>
        /// 用户实际消费金额（分）
        /// </summary>
        [HttpParameter("amount")]
        public string Amount { get; set; }
        /// <summary>
        /// 微信支付订单号
        /// </summary>
        [HttpParameter("transaction_id")]
        public string Transaction_Id { get; set; }
        /// <summary>
        /// 手动提交积分标记
        /// </summary>
        [HttpParameter("commit_tag")]
        public string Commit_Tag { get; set; }
    }

    /// <summary>
    /// 退款数据密文，Base64编码后的支付结果数据密文
    /// </summary>
    public class WxMallRefundNoticeData
    {
        /// <summary>
        /// 商圈商户号
        /// </summary>
        [HttpParameter("mchid")]
        public string Mchid { get; set; }

        /// <summary>
        /// 商圈商户名称
        /// </summary>
        [HttpParameter("merchant_name")]
        public string Merchant_Name { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        [HttpParameter("shop_name")]
        public string Shop_Name { get; set; }

        /// <summary>
        /// 门店编号
        /// </summary>
        [HttpParameter("shop_number")]
        public string Shop_Number { get; set; }
        /// <summary>
        /// 用户openid
        /// </summary>
        [HttpParameter("openid")]
        public string Openid { get; set; }

        /// <summary>
        /// 小程序appid，顾客授权时使用的小程序的appid
        /// </summary>
        [HttpParameter("appid")]
        public string Appid { get; set; }

        /// <summary>
        /// 退款完成时间
        /// </summary>
        [HttpParameter("refund_time")]
        public string Refund_Time { get; set; }

        /// <summary>
        /// 用户实际消费金额（分）
        /// </summary>
        [HttpParameter("pay_amount")]
        public string Pay_Amount { get; set; }

        /// <summary>
        /// 用户退款金额（分）
        /// </summary>
        [HttpParameter("refund_amount")]
        public string Refund_Amount { get; set; }
        /// <summary>
        /// 微信支付订单号
        /// </summary>
        [HttpParameter("transaction_id")]
        public string Transaction_Id { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        [HttpParameter("refund_id")]
        public string Refund_Id { get; set; }
    }

    /// <summary>
    /// 授权通知数据密文，Base64编码后的支付结果数据密文
    /// </summary>
    public class WxMallAuthNoticeData
    {
        /// <summary>
        /// 商圈商户号
        /// </summary>
        [HttpParameter("mchid")]
        public string MchId { get; set; }
        /// <summary>
        /// 用户openid
        /// </summary>
        [HttpParameter("openid")]
        public string OpenId { get; set; }

        /// <summary>
        /// 会员卡code
        /// </summary>
        [HttpParameter("code")]
        public string Code { get; set; }

        /// <summary>
        /// 授权类型，用户授权类型
        /// REGISTERED_MODE ：会员开卡(进卡包) + 未授权会员积分服务
        /// REGISTERED_AND_AUTHORIZATION_MODE：会员开卡(进卡包）+授权会员积分服务
        /// </summary>
        [HttpParameter("auth_type")]
        public string Auth_Type { get; set; }

        /// <summary>
        /// 活动ID（积分授权结果通知新增，商圈据此完成积分赠送）
        /// </summary>
        [HttpParameter("activity_id")]
        public string Activity_Id { get; set; }

        /// <summary>
        /// 奖励积分（积分授权结果通知新增）
        /// </summary>
        [HttpParameter("reward_points")]
        public int Reward_Points { get; set; }
    }

    /// <summary>
    /// 会员卡激活通知解密后数据
    /// </summary>
    public class WxMemberCardActivateNoticeData
    {
        /// <summary>事件类型，值为 MEMBER_CARD_ACTIVATE</summary>
        [HttpParameter("event_type")]
        public string Event_Type { get; set; }

        /// <summary>会员卡模板ID</summary>
        [HttpParameter("card_id")]
        public string Card_Id { get; set; }

        /// <summary>会员卡code</summary>
        [HttpParameter("code")]
        public string Code { get; set; }

        /// <summary>激活时间，rfc3339格式</summary>
        [HttpParameter("event_time")]
        public string Event_Time { get; set; }

        /// <summary>激活场景：NEW_ACTIVATE 新开卡 / RECOVER 重新激活</summary>
        [HttpParameter("activate_scene")]
        public string Activate_Scene { get; set; }

        /// <summary>用户标识</summary>
        [HttpParameter("openid")]
        public string OpenId { get; set; }

        /// <summary>用户统一标识</summary>
        [HttpParameter("unionid")]
        public string UnionId { get; set; }

        /// <summary>自定义场景值</summary>
        [HttpParameter("outer_str")]
        public string Outer_Str { get; set; }

        /// <summary>入会来源商户号（支付完成页半屏开卡的曝光交易子商圈商户号）</summary>
        [HttpParameter("member_source_mchid")]
        public string Member_Source_MchId { get; set; }

        /// <summary>入会来源AppID（积分小程序appid）</summary>
        [HttpParameter("member_source_appid")]
        public string Member_Source_AppId { get; set; }

        /// <summary>入会来源openid（积分推送用的openid）</summary>
        [HttpParameter("member_source_openid")]
        public string Member_Source_OpenId { get; set; }
    }

}
