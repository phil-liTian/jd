using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_Sub_MallCard
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNO { get; set; }
        /// <summary>
        /// 卡样类型ID
        /// </summary>
        public long MemberCardTypeID { get; set; }
        /// <summary>
        /// 会员积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 会员状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 是否绑卡
        /// </summary>
        //public bool IsBindCard { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool IsBindUser { get; set; }
        /// <summary>
        ///数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }
        /// <summary>
        /// 用户资料
        /// </summary>
        public MQ_Sub_UserInfoModel UserInfo { get; set; }
    }
}