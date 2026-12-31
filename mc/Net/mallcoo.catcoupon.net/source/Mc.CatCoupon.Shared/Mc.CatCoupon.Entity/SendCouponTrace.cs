using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 用户领券时的发券追踪表（用于防止重复发券）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendCouponTrace : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发券规则表ID(CatSendCoupon)
        /// </summary>
        public long CatSendID { get; set; }

        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long FreezeID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 发出去的券ID（有值就是发成功）
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 发放次数
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 发放code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 发放Code描述
        /// </summary>
        public string Msg { get; set; }
    }
}
