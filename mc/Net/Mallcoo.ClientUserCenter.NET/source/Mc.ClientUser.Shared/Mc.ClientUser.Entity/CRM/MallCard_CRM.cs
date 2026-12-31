using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CRM
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCard_CRM : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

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
        // <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UserID { get; set; }
        #region 会员卡基础
        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public int CardLevel { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分(累计的)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否来自第三方
        /// </summary>
        public bool IsFromThird { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool IsBindUser { get; set; }
        #endregion
        public MallCard_CRM()
        {
            Status = 1;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            IsBindUser = true;
        }

    }
}
