using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分账信息 明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpSubAccountItem : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分账信息主表ID
        /// </summary>
        public long DrpSubAccountID { get; set; }

        /// <summary>
        /// 商户账号
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        /// 分帐方商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账单号
        /// </summary>
        public string ShareOrderNo { get; set; }

        /// <summary>
        /// 分账支付单ID
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 1 分销员 2 上级分销员 3 平台
        /// </summary>
        public DrpSubAccountType Type { get; set; }


        /// <summary>
        /// 分账状态
        /// </summary>
        public SubAccountStatusEnum SubAccountStatus { get; set; }

        /// <summary>
        ///  付款中心订单号
        /// </summary>
        public string TransferOrderId
        {
            get;
            set;
        }


        /// <summary>
        /// 提现时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? WithdrawTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        public DrpSubAccountItem()
        {
            CreateTime = DateTime.Now;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="drpSubAccountID"></param>
        /// <param name="shopID"></param>
        /// <param name="mchId"></param>
        /// <param name="shareOrderNo"></param>
        /// <param name="type"></param>
        /// <param name="subAccountStatus"></param>
        public DrpSubAccountItem(long drpSubAccountID, long shopID, long mchId, string shareOrderNo, DrpSubAccountType type, SubAccountStatusEnum subAccountStatus)
        {
            DrpSubAccountID = drpSubAccountID;
            ShopID = shopID;
            MchId = mchId;
            ShareOrderNo = shareOrderNo;
            Type = type;
            CreateTime = DateTime.Now;
            SubAccountStatus = subAccountStatus;
        }
    }
}
