using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XYTGH;
using Mc.Custom.Enum.XYTGH;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.XYTGH
{
    /// <summary>
    /// 
    /// </summary>
    public class XiaoJuRightRepository: MLong_CustomRepostory<XiaoJuRight>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.XYTGH.XiaoJuRight")]
        public async Task<bool> UpdateRightAsync(long id, UpdateDefinition<XiaoJuRight> update)
        {
            return (await FindOneAndUpdateAsync(e => e.ID == id, update)) != null;
        }
        /// <summary>
        ///获取小桔权益列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<XiaoJuRight>, long>> GetXiaoJuRightList(long mallid,string CarNo, UseStatus? UseStatus, int pageIndex, int pageSize) {
            var filter = Builders<XiaoJuRight>.Filter.Where(x => x.MallID == mallid);
            if (UseStatus.HasValue)
            {
                filter = Builders<XiaoJuRight>.Filter.And(filter, Builders<XiaoJuRight>.Filter.Where(x => x.UseStatus == UseStatus));
            }
            if (!string.IsNullOrEmpty(CarNo))
            {
                filter = Builders<XiaoJuRight>.Filter.And(filter, Builders<XiaoJuRight>.Filter.Where(x => x.CarNo== CarNo));
            }
            var sort = Builders<XiaoJuRight>.Sort.Descending(x => x.CreateTime);
            return await base.TupleList(filter, sort, pageIndex, pageSize);
        }
    }

    /// <summary>
    /// 小桔权益配置
    /// </summary>
    public class XiaoJuRightConfigRepository : MLong_CustomRepostory<XiaoJuRightConfig>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.XYTGH.XiaoJuRightConfig")]
        public async Task<bool> UpdateRightAsync(long id, UpdateDefinition<XiaoJuRightConfig> update)
        {
            return (await FindOneAndUpdateAsync(e => e.ID == id, update)) != null;
        }
    }
}
