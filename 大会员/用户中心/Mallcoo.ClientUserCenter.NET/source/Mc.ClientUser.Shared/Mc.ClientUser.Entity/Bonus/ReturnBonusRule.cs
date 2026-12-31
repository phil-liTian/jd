using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Entity.Bonus
{
    /// <summary>
    /// 退货退积分规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReturnBonusRule:IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 可退积分时间（天）
        /// </summary>
        public int CanByReturnDay { get; set; }

        /// <summary>
        /// 积分下线
        /// </summary>
        public double LowerLimitBonus { get; set; }
        /// <summary>
        /// 是否开启退券
        /// </summary>
        public bool IsOpenReturnCoupon { get; set; }
        /// <summary>
        /// 是否开启第三方CRM退货(线下CRM)
        /// </summary>
        public bool IsOpenThirdCRMReturn { get; set; }
        /// <summary>
        /// 强制退货退积分渠道配置（退货退积分不足时扣到0）
        /// </summary>
        public List<Mc.ClientUser.Enum.ReturnChannelType> ForceReturnChannelList { get; set; }
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion

        public ReturnBonusRule()
        {
            CanByReturnDay = 30;
            LowerLimitBonus = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ForceReturnChannelList = new List<Enum.ReturnChannelType>()
            {
                Enum.ReturnChannelType.AliPay,
                Enum.ReturnChannelType.TMallCloudMall,
                Enum.ReturnChannelType.WeiXinMall,
                Enum.ReturnChannelType.PayBill,
                Enum.ReturnChannelType.Yunshanfu,
                Enum.ReturnChannelType.MeiTuanByMT,
                Enum.ReturnChannelType.MeiTuanByDP,
                Enum.ReturnChannelType.DouYinTuan,
                Enum.ReturnChannelType.DouYinLaiKe,
            };
        }
    }
}
