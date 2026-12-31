using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqltomongo
{
    [BsonIgnoreExtraElements]
    public class MallCard_CRM
    {
        public long _id { get; set; }
        public long SubGroupID { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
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
        public DateTime CreateTime { get; set; }
        public long UserID { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        public int Status { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool IsBindUser { get; set; }
    }
}
