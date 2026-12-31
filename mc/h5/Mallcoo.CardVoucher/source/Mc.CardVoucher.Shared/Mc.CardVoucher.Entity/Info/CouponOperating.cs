using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券操作记录表
    /// </summary>
    //[Obsolete("暂时不能使用", true)]
    public class CouponOperating : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券模板ID（新增）
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        [BsonElement(CardVoucherInfo.CVIID)]
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 券名称(标题)（新增）
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 卡券类型（新增）
        /// </summary>
        public CardVoucherType Type { get; set; }

        #region  2017-05-27 add

        /// <summary>
        /// 券码(验证码)
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 变更类型Type ID
        /// </summary>
        public CouponChangeType ChangeTypeID { get; set; }

        #endregion  

        /// <summary>
        /// 变更类型 领取/核销/过期/撤销核销/退回/冻结/删除
        /// </summary>
        public string ChangeType { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ChangeTime { get; set; }

        /// <summary>
        /// 变更渠道
        /// </summary>
        public string ChangeChannel { get; set; }

        /// <summary>
        /// 变更人ID
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 变更平台 Web/IOS/Adnroid
        /// </summary>
        public string ChangePlatform { get; set; }
    }
}
