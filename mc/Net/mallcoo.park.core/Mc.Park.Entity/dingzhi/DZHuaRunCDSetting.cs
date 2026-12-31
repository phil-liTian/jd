using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{

    [Serializable]
    [BsonIgnoreExtraElements]
    public class DZHuaRunCDSetting : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 当日优惠上限类型
        /// 0为有上限，1为无上限
        /// </summary>
        public int DayTopType { get; set; }

        /// <summary>
        /// 当日优惠上限XXX分钟
        /// 0为无上限
        /// </summary>
        public  int DayTopMin { get; set; }

        /// <summary>
        /// 非会员消费满XX元
        ///  DisountMinNotMember
        /// </summary>
        public int ConsumAmountNotMember { get; set; }
        
        /// <summary>
        /// 配合ConsumAmountNotMember使用
        /// 抵扣XX分钟优惠时长
        /// </summary>
        public int DisountMinNotMember { get; set; }


        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime Updatetime { get; set; }

        public DZHuaRunCDSetting()
        {
            DayTopType = 1;
            DayTopMin = 0;   
            Updatetime = DateTime.Now;
            ConsumAmountNotMember = 0;
            DisountMinNotMember = 0;
        }
    }
}
