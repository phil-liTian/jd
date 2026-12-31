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
    /// 券转赠记录信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponDonationInfo : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 转赠标识号（全表唯一，GUID）
        /// </summary>
        public string DonationNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID[CardVoucherInfo.CVRID]
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券ID[CardVoucherInfo.ID]
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 卡券类型[CardVoucherInfo.Type]
        /// </summary>
        public CardVoucherType Type { get; set; }
        
        #region 用户相关信息

        #region 赠与人
        /// <summary>
        /// 赠与人UID
        /// </summary>
        public long BestowUserID { get; set; }

        /// <summary>
        /// 赠与人姓名[CardVoucherInfo.UserName]
        /// </summary>
        public string BestowName { get; set; }

        /// <summary>
        /// 赠与人手机号[CardVoucherInfo.Mobile]
        /// </summary>
        public string BestowMobile { get; set; }
        #endregion

        #region 受赠人
        /// <summary>
        /// 受赠人UID
        /// </summary>
        public long AcceptUserID { get; set; }

        /// <summary>
        /// 受赠人姓名
        /// </summary>
        public string AcceptName { get; set; }

        /// <summary>
        /// 受赠人手机号
        /// </summary>
        public string AcceptMobile { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 受赠领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AcceptTime { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        public DonationState DonationState { get; set; }

        /// <summary>
        /// 券平台类别（1：猫酷券）
        /// </summary>
        public int PlatformType { get; set; }

        #region 层级
        /// <summary>
        /// 集团ID【集团券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID【集团券有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 券所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券层级创建类别【冗余券】
        /// </summary>
        public CreateLevelType CreateLevelType { get; set; }
        #endregion

        #region 基础属性
        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponDonationInfo()
        {
            this.State = State.Normal;
            this.CreateTime = this.UpdateTime = DateTime.Now;
        }
    }
}
