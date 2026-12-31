using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqltomongo
{
    [BsonIgnoreExtraElements]
    public class User_CRM
    {
        public long _id { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
    }
}
