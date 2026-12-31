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
    /// 发券信息表(猫管家发券)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendCouponInfo : IEntity<string>
    {
        #region 常量

        /// <summary>
        /// 发券ID
        /// </summary>
        public const string SCIID = "SCIID";

        #endregion

        /// <summary>
        /// 发券ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 投放券模板ID
        /// </summary>
        [BsonElement(PutInCouponManage.PICMID)]
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        [BsonElement(PutInChannel.PICID)]
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信带参二维码唯一ID
        /// </summary>
        public string QrID { get; set; }

        /// <summary>
        /// 微信带参二维码内容
        /// </summary>
        public string QrString { get; set; }

        /// <summary>
        /// 扫码状态
        /// </summary>
        public ScanCodeState ScanCodeState { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        [BsonElement(CardVoucherInfo.CVIID)]
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 领取用户ID
        /// </summary>
        public long ReceiveUserID { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }       

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SendCouponInfo()
        {
            ScanCodeState = Mc.CardVoucher.Enum.ScanCodeState.NotScan;
            ReceiveState = Mc.CardVoucher.Enum.ReceiveState.NotReceive;
            CreateTime = DateTime.Now;
        }
    }
}
