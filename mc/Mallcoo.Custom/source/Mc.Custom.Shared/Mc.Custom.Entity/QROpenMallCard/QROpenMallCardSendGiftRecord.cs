using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.QROpenMallCard
{
    /// <summary>
    /// 二维码开卡送礼 - 记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QROpenMallCardSendGiftRecord : LIDEntity
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [ExcelExportElement("ID", 1)]
        [BsonIgnore]
        public new long ID { get { return base.ID; } set { base.ID = value; } }
        /// <summary>
        /// 活动配置ID
        /// </summary>
        public long ConfigID { get; set; }
        /// <summary>
        /// 验证码(活动下唯一)
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        [ExcelExportElement("手机号", 2)]
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        [ExcelExportElement("会员卡号", 2)]
        public string CardNo { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        [ExcelExportElement("开卡时间", 5)]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OpenTime { get; set; }
        /// <summary>
        /// 奖励领取时间
        /// </summary>
        [ExcelExportElement("领取时间", 6)]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RewardTime { get; set; }
        /// <summary>
        /// 二维码内容
        /// </summary>
        public string QRData { get; set; }
        /// <summary>
        /// des
        /// </summary>
        public string Salt1 { get; set; }
        ///// <summary>
        ///// SHA1
        ///// </summary>
        //public string Salt2 { get; set; }
        /// <summary>
        /// 是否被使用
        /// </summary>
        [ExcelExportBoolean("是否被使用", 4)]
        public bool IsUse { get; set; }
        /// <summary>
        /// 积分发放成功？
        /// </summary>
        [ExcelExportBoolean("积分领取状态", 7)]
        public bool? IsRewardBonusSuccess { get; set; }
        /// <summary>
        /// 奖励积分数
        /// </summary>
        public double RewardBonus { get; set; }
        /// <summary>
        /// 券发放成功？
        /// </summary>
        [ExcelExportBoolean("券领取状态", 8)]
        public bool? IsRewardCouponSuccess { get; set; }
        /// <summary>
        /// 成功发放的券列表
        /// </summary>
        public List<RewardedCoupon> RewardCouponList { get; set; }
        /// <summary>
        /// 抽奖机会发放成功？
        /// </summary>
        [ExcelExportBoolean("抽奖机会领取状态", 9)]
        public bool? IsRewardGameSuccess { get; set; }
        /// <summary>
        /// 成功发放的奖励游戏
        /// </summary>
        public List<RewardedGame> RewardGameList { get; set; }

    }
}
