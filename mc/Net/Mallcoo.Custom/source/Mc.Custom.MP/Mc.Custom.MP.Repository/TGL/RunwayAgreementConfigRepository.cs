using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TGL;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.TGL
{
    public class RunwayAgreementConfigRepository : MLong_CustomRepostory<RunwayAgreementConfig>
    {

        [BzLogAdviceAsync(
          BzType = 37,
          ConnName = "MongoDB_SP_Mall",
          DBName = "SP_Custom",
          EntityName = "Mc.Custom.Entity.XTD.RunwayAgreementConfig")]
        public async Task<bool> UpdateAgreement(long id, UpdateDefinition<RunwayAgreementConfig> update)
        {
            return (await FindOneAndUpdateAsync(e => e.ID == id, update)) != null;
        }

        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<RunwayAgreementConfig>,long>> GetTupleList(long mallID, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(o => o.MallID == mallID && !o.IsDel);
            return await TupleList(filter, Builders<RunwayAgreementConfig>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }
    }
}
