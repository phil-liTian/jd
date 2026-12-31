using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 核销规则表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class VerificationRule : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 卡券券模板ID（各券模块自己的ID）
        /// </summary>
        public long PlatformID { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 参与商场集合（核销商场）
        /// </summary>
        public List<JoinMall> JoinMallList { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }
    }
}
