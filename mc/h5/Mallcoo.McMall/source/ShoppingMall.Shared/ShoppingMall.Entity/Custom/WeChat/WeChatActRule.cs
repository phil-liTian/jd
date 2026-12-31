using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.WeChat
{
    /// <summary>
    /// 加企业微信活动规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeChatActRule : BaseEntity, IEntity<string>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动规则参与人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 活动规则参与人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 活动规则参与人手机号
        /// </summary>
        public string Mobile { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WeChatActRule()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uID"></param>
        /// <param name="nickName"></param>
        /// <param name="mobile"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        public WeChatActRule(long mallID, long uID, string nickName, string mobile, long operatorID, string operatorName)
        {
            MallID = mallID;
            UID = uID;
            NickName = nickName;
            Mobile = mobile;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            Creator = operatorName;
            CreatorID=operatorID;
            UpdateTime = DateTime.Now;
            Updator = operatorName;
            UpdatorID=operatorID;
        }
    }
}
