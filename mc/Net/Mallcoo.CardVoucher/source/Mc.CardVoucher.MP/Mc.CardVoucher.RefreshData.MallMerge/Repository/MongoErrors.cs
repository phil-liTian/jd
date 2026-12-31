using System;
using System.Linq;
using MongoDB.Driver;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>Mongo 异常判定辅助。</summary>
    public static class MongoErrors
    {
        /// <summary>是否唯一索引冲突（code 11000）。</summary>
        public static bool IsDuplicateKey(Exception ex)
        {
            if (ex is MongoWriteException mwe && mwe.WriteError?.Code == 11000) return true;
            if (ex is MongoBulkWriteException mbwe && mbwe.WriteErrors.Any(e => e.Code == 11000)) return true;
            return false;
        }
    }
}
