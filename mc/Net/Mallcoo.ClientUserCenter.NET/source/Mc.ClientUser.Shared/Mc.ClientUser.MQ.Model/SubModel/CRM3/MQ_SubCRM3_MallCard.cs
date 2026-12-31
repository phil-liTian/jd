using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_MallCard
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        ///项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        public long memberId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        ///  会员卡类型id
        /// </summary>
        public string cardTypeId { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string cardTypeTitle { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime createTime { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource? dataSource { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal bonus { get; set; }
        /// <summary>
        /// 用户资料
        /// </summary>
        public MQ_SubRM3_UserInfoModel userInfo { get; set; }
    }
}