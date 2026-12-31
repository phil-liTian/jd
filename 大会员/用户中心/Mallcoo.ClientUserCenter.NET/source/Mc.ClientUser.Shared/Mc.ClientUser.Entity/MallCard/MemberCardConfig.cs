#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 商场/商家会员卡配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberCardConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 卡类别代码 （有的商场只返回代码，不返回名称，第三方CRM卡等级关联使用）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 会员卡字体颜色
        /// </summary>
        public string FontColor { get; set; }

        /// <summary>
        /// 会员卡背景颜色
        /// </summary>
        public string BgColor { get; set; }

        /// <summary>
        /// 会员卡图片
        /// </summary>
        public string Photo { get; set; }

        #region 暂时无用字段

        ///// <summary>
        ///// 开卡时间限制
        ///// </summary>
        //public ApplyTime ApplyTime;

        /// <summary>
        /// 开卡累计积分限制
        /// </summary>
        //public double? TotalPoints { get; set; }

        /// <summary>
        /// 开卡单次消费金额限制
        /// </summary>
        //public double? OnceAmount { get; set; }

        /// <summary>
        /// 开卡累计消费金额限制
        /// </summary>
        //public double? TotalAmount { get; set; }

        /// <summary>
        /// 开卡单次充值金额限制
        /// </summary>
        //public double? OnceRecharge { get; set; }

        /// <summary>
        /// 开卡其他条件限制
        /// </summary>
        //public string OtherLimit { get; set; }

        /// <summary>
        /// 会员卡消费折扣(%)
        /// </summary>
        //public int? Discount { get; set; }

        /// <summary>
        /// 会员卡权利
        /// </summary>
        //public string CardOtherRights { get; set; }

        /// <summary>
        /// 会员卡使用规则
        /// </summary>
        //public string CardRules { get; set; }

        /// <summary>
        /// 1积分兑换多少元软妹币
        /// </summary>
        //public double? Money { get; set; }

        ///// <summary>
        ///// 积分过期时间限制
        ///// </summary>
        //public PointExpired PointExpired;

        /// <summary>
        /// 是否开启积分到期提醒
        /// </summary>
        //public bool PointExpiredRemind { get; set; }

        ///// <summary>
        ///// 过期提醒时间
        ///// </summary>
        //public RemindDate RemindDate;

        /// <summary>   
        /// 积分其他权利
        /// </summary>
        //public string PointOtherRights { get; set; }

        /// <summary>
        /// 积分使用规则
        /// </summary>
        //public string PointRules { get; set; }
        /// <summary>
        /// 积分倍数
        /// </summary>
        //public double BonusMultiple { get; set; }

        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? MallGroupID { get; set; }

        #endregion

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        
        /// <summary>
        /// 设为新会员等级
        /// </summary>
        public bool IsDefault { get; set; }
        /// <summary>
        /// 是否支付宝联名卡专用
        /// </summary>
        //public bool IsAlipay { get; set; }

        /// <summary>
        /// 是否来自第三方
        /// </summary>
        public bool IsFromThird { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MemberCardConfig()
        {
            //ApplyTime = Shop.ApplyTime.None;
            //PointExpired = Enum.Shop.PointExpired.None;
            //RemindDate = Enum.Shop.RemindDate.Day7;
            Status = Status.Normal;
            //PointExpiredRemind = false;
            CreateTime = UpdateTime = DateTime.Now;
            IsDefault = false;
            BgColor = "#71AE23";
            FontColor = "#FFFFFF";

            //BonusMultiple = 1;
        }
    }
}
