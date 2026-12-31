using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 券投放信息实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponPutInInfo : IAutoIncr<long>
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
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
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

        /// <summary>
        /// 投放库存【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public int EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status? State { get; set; }

        public int origin { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public long OperatingID { get; set; }

        public string OperatingName { get; set; }
    }
}
