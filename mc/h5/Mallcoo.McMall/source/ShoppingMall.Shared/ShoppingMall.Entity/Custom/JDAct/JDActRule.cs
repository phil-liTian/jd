using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.JDAct
{
    /// <summary>
    /// 京东外呼名单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDActRule : BaseEntity, IEntity<string>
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
        /// 活动规则参与人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public JDActRule()
        {
            CreateTime = DateTime.Now;
            UpdateTime= DateTime.Now;
            Status = Status.Normal;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public JDActRule(long mallID, string mobile,long userId,string userName)
            :this()
        {
            MallID = mallID;
            Mobile = mobile;
            Creator = userName;
            CreatorID = userId;
        }
    }
}
