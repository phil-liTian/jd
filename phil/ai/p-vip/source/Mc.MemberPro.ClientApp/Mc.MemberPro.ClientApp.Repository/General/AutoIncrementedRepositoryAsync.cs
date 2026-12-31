using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 流水号管理 - 异步仓储
    /// </summary>
    public class AutoIncrementedRepositoryAsync : MemberProBaseRepositoryAsync_Mongo<AutoIncremented, string>
    {
        /// <summary>
        /// 获取流水号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="collection">表名</param>
        /// <param name="field">列名</param>
        /// <param name="inc">增长刻度</param>
        /// <returns></returns>
        public async Task<string> GetSerialNumber(long mallID,string collection, string field, long inc = 1)
        {
            var filter = Filter.Where(x => x.CollectionName == collection && x.FieldName == field);
            var update = Update.SetOnInsert(x => x.CollectionName, collection).SetOnInsert(x => x.FieldName, field).Inc(x => x.IncrementID, inc);

            var autoInc = await base.FindOneAndUpdateAsync(filter, update, isUpsert: true);
            string serialNumber = string.Format("{0}{1}", mallID, autoInc.IncrementID.ToString().PadLeft(8, '0'));
            return serialNumber;
        }
    }
}
