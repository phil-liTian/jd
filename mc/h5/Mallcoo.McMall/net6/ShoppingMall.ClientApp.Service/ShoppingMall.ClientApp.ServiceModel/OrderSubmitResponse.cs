using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class OrderSubmitResponse
    {
    }

    public class OrderSubmitRequest : RequestModel
    {
        public string shoppingCartIds { get; set; }

        public long? addrId { get; set; }

        public string itemsStr { get; set; }

        public string guid { get; set; }

        public string identityName { get; set; }

        public string identityNo { get; set; }

        public DataSource dataSource { get; set; }

        /// <summary>
        /// 优惠组件信息
        /// </summary>
        public string promotionData { get; set; }


        /// <summary>
        /// 用户发票信息Id
        /// </summary>
        public long userInvoiceId { get; set; }

        /// <summary>
        /// 订阅消息 用户授权Id
        /// </summary>
        public string MsgAuthApplyId { get; set; }

        /// <summary>
        /// 腾讯广告 标识(昂捷定制)
        /// </summary>
        public string GdtVid { get; set; }
        /// <summary>
        /// 京东融合收银台 微信小程序设备token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 充值手机号
        /// </summary>
        public string RechargeMobile { get; set; }

        /// <summary>
        /// 授权协议类型  1 西瓜券协议
        /// </summary>
        public int AgreementType { get; set; }


        /// <summary>
        /// 配送信息--餐饮专享
        /// </summary>
        public DeliveryMode DeliveryInfo { get; set; }

        /// <summary>
        /// 充值信息集合
        /// </summary>
        public List<RechargeItem> RechargeList { get; set; }

        /// <summary>
        /// 使用积分抵现 积分数
        /// </summary>
        public decimal UseBonus { get; set; }
    }

    /// <summary>
    /// 福禄充值信息
    /// </summary>
    public class RechargeItem { 
    
        /// <summary>
        /// 字段描述
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 字段名
        /// </summary>
        public string Code { get; set; }
    

        /// <summary>
        /// 字段值
        /// </summary>
        public string Value { get; set; }
    }

    ///// <summary>
    ///// 充值信息
    ///// </summary>
    //public class RechargeInfo {
       

    //    /// <summary>
    //    /// 充值账号
    //    /// </summary>
    //    public string ChargeAccount { get; set; }

    //    /// <summary>
    //    /// 充值密码（非必填）
    //    /// </summary>
    //    public string ChargePwd { get; set; }

    //    /// <summary>
    //    /// 充值游戏名称（非必填）
    //    /// </summary>
    //    public string ChargeGameName { get; set; }

    //    /// <summary>
    //    /// 充值游戏区（非必填）
    //    /// </summary>
    //    public string ChargeGameRegion { get; set; }

    //    /// <summary>
    //    /// 充值游戏服（非必填）
    //    /// </summary>
    //    public string ChargeGameSrv { get; set; }

    //    /// <summary>
    //    /// 充值类型（非必填）
    //    /// </summary>
    //    public string ChargeType { get; set; }

    //    /// <summary>
    //    /// 联系类型（非必填）
    //    /// </summary>
    //    public string ContactType { get; set; }

    //    /// <summary>
    //    /// 免责联系人（非必填）
    //    /// </summary>
    //    public string ChargeContacts { get; set; }

    //    /// <summary>
    //    /// 充值密码，部分游戏需要传（非必填）
    //    /// </summary>
    //    public string ChargePassword { get; set; }


    //    /// <summary>
    //    /// 联系QQ（非必填）
    //    /// </summary>
    //    public string ContactQQ { get; set; }

    //    /// <summary>
    //    /// 联系电话（非必填）
    //    /// </summary>
    //    public string ContactTel { get; set; }

    //    /// <summary>
    //    /// 剩余数量（非必填）
    //    /// </summary>
    //    public string RemainingNumber { get; set; }

    //    /// <summary>
    //    /// 充值游戏角色（非必填）
    //    /// </summary>
    //    public string ChargeGameRole { get; set; }
    //}

    /// <summary>
    /// 配送信息
    /// </summary>
    public class DeliveryMode
    {
        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportForm { get; set; }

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
}
