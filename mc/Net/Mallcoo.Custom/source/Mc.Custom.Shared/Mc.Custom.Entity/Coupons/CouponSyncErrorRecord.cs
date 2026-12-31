using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 券同步错误记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponSyncErrorRecord : CouponSyncErrorRecord<CouponSyncTaskBaseFuncParam>
    {

    }
    /// <summary>
    /// 券同步错误记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponSyncErrorRecord<T> : CouponSyncTask<T>
    {

    }
}
