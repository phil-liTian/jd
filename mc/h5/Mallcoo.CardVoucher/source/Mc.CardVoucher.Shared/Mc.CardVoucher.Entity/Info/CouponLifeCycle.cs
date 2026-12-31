using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券生命周期表（V2版）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponLifeCycle : IEntity<string>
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
        /// 操作商场ID【变更券生命的商场ID】
        /// </summary>
        public long OperatMallID { get; set; }

        /// <summary>
        /// 操作商场名称【变更券生命的商场名称】
        /// 注：核销时此列一定要传值
        /// </summary>
        public string OperatMallName { get; set; }

        /// <summary>
        /// 集团ID【集团发券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商户ID（没值是0）
        /// 根据ChangeType来，比如核销时，此处是核销商户ID，撤销核销时，此处是核销方商户ID（即使撤销核销方是“商场”也一样）
        /// 注：商户核销的券只能被此商户或此商场撤销核销，不能被其它商户撤销核销
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 操作方
        /// 根据ChangeType来，比如核销时，此处是核销方，撤销核销时，此处是撤销核销方
        /// </summary>
        public OperationMethod OperationType { get; set; }

        /// <summary>
        /// 卡券模板ID（新增）
        /// </summary>
        //[Number(Name = "CVRID")]
        [JsonProperty(CardVoucherRule.CVRID)]
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        //[Number(Name = "CVIID")]
        [JsonProperty(CardVoucherInfo.CVIID)]
        [BsonElement(CardVoucherInfo.CVIID)]
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 之前的用户ID
        /// </summary>
        public long UserIDOld { get; set; }

        /// <summary>
        /// 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 变更类型 领取/核销/过期/撤销核销/退回/冻结/删除
        /// </summary>
        public CouponChangeType ChangeType { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ChangeTime { get; set; }

        /// <summary>
        /// 变更渠道
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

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
        public CouponChangePlatformV2 ChangePlatform { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CouponLifeCycle()
        {
            ShopID = 0;
            OperationType = OperationMethod.None;
        }
    }
}
