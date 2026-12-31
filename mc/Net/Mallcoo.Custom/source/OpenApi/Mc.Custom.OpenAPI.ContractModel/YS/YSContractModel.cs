using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 悦商接口DTO对象
/// </summary>
namespace Mc.Custom.OpenAPI.ContractModel.YS
{
    /// <summary>
    /// 查询会员Request
    /// </summary>
    public class QueryUserRequest: CommonRequestModel
    {
        /// <summary>
        /// 商圈ID(必传)
        /// </summary>
        public int Bid { get; set; }

        /// <summary>
        /// 查询方式(必传) 1：会员卡号 2：手机号
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 会员卡类型 当type=1时必填
        /// </summary>
        public string CardType { get; set; }

        /// <summary>
        /// 会员卡号 当type=1时必填
        /// </summary>
        public string CardNumber { get; set; }

        /// <summary>
        /// 会员手机号 type为2时必填
        /// </summary>
        public string UserPhone { get; set; }
    }

    public class QueryUserResponse : ResponseModel
    {
        /// <summary>
        /// 商圈ID
        /// </summary>
        [DataMember]
        public int bid { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        [DataMember]
        public int id { get; set; }

        /// <summary>
        /// 会员等级
        /// </summary>
        [DataMember]
        public string cardLeve { get; set; }

        /// <summary>
        /// 会员等级名称
        /// </summary>
        [DataMember]
        public string cardLeveName { get; set; }

        /// <summary>
        /// 会员真实姓名
        /// </summary>
        [DataMember]
        public string userTrueName { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        [DataMember]
        public string userPhone { get; set; }

        /// <summary>
        /// 会员积分
        /// </summary>
        [DataMember]
        public string integral { get; set; }

        /// <summary>
        /// 外部会员唯一标志
        /// </summary>
        [DataMember]
        public string openId { get; set; }

        /// <summary>
        /// 证件类型
        /// </summary>
        [DataMember]
        public string cardType { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>
        [DataMember]
        public string cardId { get; set; }

        /// <summary>
        /// 所属门店
        /// </summary>
        [DataMember]
        public string belongStore { get; set; }

        /// <summary>
        /// 性别 1 男 2女 0未知
        /// </summary>
        [DataMember]
        public int sex { get; set; }

        /// <summary>
        /// 状态 1 正常  2冻结
        /// </summary>
        [DataMember]
        public int status { get; set; }

        /// <summary>
        /// 会员注册时间戳
        /// </summary>
        [DataMember]
        public long intime { get; set; }

        /// <summary>
        /// 会员注册日期
        /// </summary>
        [DataMember]
        public DateTime indate { get; set; }

        [DataMember]
        public List<YSCardModel> cardList { get; set; }
    }

    public class YSCardModel
    {
        public string cardName { get; set; }
        public string cardNumber { get; set; }

        public string cardType { get; set; }

        public string cardTypeName { get; set; }

        public string cardChannel { get; set; }

        public DateTime openDate { get; set; }

        public DateTime endDate { get; set; }

        /// <summary>
        /// 1正常 2冻结
        /// </summary>
        public int cardState { get; set; }
    }



    public class ConsumeBonusRequest : CommonRequestModel
    {
        /// <summary>
        /// 商圈ID
        /// </summary>
        public int Bid { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserPhone { get; set; }
        /// <summary>
        /// 商铺号
        /// </summary>
        public string StoreNo { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string TerminalId { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 小票号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    public class ConsumeBonusResponse : ResponseModel
    {
        /// <summary>
        /// 总积分
        /// </summary>
        [DataMember]
        public double totalScore { get; set; }

        /// <summary>
        /// 本次积分
        /// </summary>
        [DataMember]
        public double currScore { get; set; }

        /// <summary>
        /// 会员卡列表
        /// </summary>
        [DataMember]
        public List<YSCardModel> cardList { get; set; }
    }


    public class UpdateCardRequest : CommonRequestModel {
        /// <summary>
        /// 商圈ID(必传)
        /// </summary>
        public int Bid { get; set; }

        /// <summary>
        /// 查询方式(必传) 1：会员卡号 2：手机号
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNumber { get; set; }

        /// <summary>
        /// 会员真实姓名
        /// </summary>
        public string userTrueName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string userPhone { get; set; }

        /// <summary>
        /// 会员昵称
        /// </summary>
        public string nickname { get; set; }

        /// <summary>
        /// 会员积分
        /// </summary>
        public string integral { get; set; }

        /// <summary>
        /// 外部会员唯一标志
        /// </summary>
        public string openId { get; set; }

        /// <summary>
        /// 证件类型
        /// </summary>
        public string cardType { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>
        public string cardId { get; set; }

        /// <summary>
        /// 所属门店
        /// </summary>
        public string belongStore { get; set; }

        /// <summary>
        /// 性别 1 男 2女 0未知
        /// </summary>
        public int sex { get; set; }

        /// <summary>
        /// 状态 1 正常  2冻结
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 会员等级
        /// </summary>
        public string cardLeve { get; set; }

        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string cardLeveName { get; set; }

        /// <summary>
        /// 生日yyyy-mm-DD
        /// </summary>
        public string birthDay { get; set; }
    }


    public class UpdateCardResponse : QueryUserResponse
    {
        public string birthDay { get; set; }
    }
}
