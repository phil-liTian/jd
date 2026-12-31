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
    /// 小票二维码详情
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SmallTicketQrCodeInfo : IEntity<string>
    {
        #region 常量

        /// <summary>
        /// 小票二维码详情ID
        /// </summary>
        public const string STQCIID = "STQCIID";

        #endregion

        /// <summary>
        /// 小票二维码详情ID
        /// </summary>
        [BsonId]
        //[BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 小票二维码ID
        /// </summary>
        [BsonElement(SmallTicketQrCode.STQCID)]
        public long SmallTicketQrCodeID { get; set; }

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        [BsonElement(PutInChannel.PICID)]
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        [BsonElement(DeliveryPoint.DPID)]
        public long DeliveryPointID { get; set; }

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
        /// 是否已经生成PDF
        /// </summary>
        public bool IsGeneratePDF { get; set; }

        /// <summary>
        /// 生成顺序
        /// </summary>
        public int GenerateIndex { get; set; }

        /// <summary>
        /// 第三方ID【券ID、优惠ID、抽奖ID...】[由C端赋值]
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 扫码状态[由C端赋值]
        /// </summary>
        public ScanCodeState ScanCodeState { get; set; }
        
        /// <summary>
        /// 领取用户ID[由C端赋值]
        /// </summary>
        public long ReceiveUserID { get; set; }

        /// <summary>
        /// 领取状态[由C端赋值]
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 领取时间[由C端赋值]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 创建人ID[后台用户]
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称[后台用户]
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否锁定当前数据（true：表示已经被锁住）
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 锁创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        ///// <summary>
        ///// 唯一标识，一般用GUID表示，用来给领券、领积分等加订单号
        ///// 暂不需要，因为没有根据用户来标识，有可能前一个用户超时但实际领取了，第二个用户来时，提示成功却没有领取
        ///// </summary>
        //public string IdentityID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SmallTicketQrCodeInfo()
        {
            ScanCodeState = Mc.CardVoucher.Enum.ScanCodeState.NotScan;
            ReceiveState = Mc.CardVoucher.Enum.ReceiveState.NotReceive;
            CreateTime = DateTime.Now;
        }
    }
}
