using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    public class MallCard : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }

        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? MallGroupID { get; set; }
    }
}
