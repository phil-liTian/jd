using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity._201704
{
    /// <summary>
    /// 2017年4月临时满赠券投放信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponPutInInfo_201704 : IAutoIncr<long>
    {
        /// <summary>
        /// 券投放信息ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 临时满赠规则ID
        /// </summary>
        public long IRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则名称【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券规则编号【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 卡券类型【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public int CouponType { get; set; }
    }
}
