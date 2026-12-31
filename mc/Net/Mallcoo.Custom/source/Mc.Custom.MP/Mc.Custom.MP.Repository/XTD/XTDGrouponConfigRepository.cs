using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.XTD
{
    public class XTDGrouponConfigRepository: CustomBaseRepository_Mongo<XTDGrouponConfig, long>
    {
            #region 构造函数
            /// <summary>
            /// 构造函数 使用标准版
            /// </summary>
            public XTDGrouponConfigRepository() : base()
            {

            }
            #endregion
            [BzLogAdviceAsync(
                BzType = 37,
                ConnName = "MongoDB_SP_Mall",
                DBName = "SP_Custom",
                EntityName = "Mc.Custom.Entity.XTD.XTDTuanConfig")]
            public async Task UpdateAsync(long id, XTDGrouponConfig model)
            {
                await FindOneAndUpdateAsync(e => e.ID == id, model);
            }
        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<XTDGrouponConfig>, long>> GetXTDTuanConfigList(long mallID, int pageIndex, int pageSize, string name)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.IsDel == false);
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Name.Contains(name)));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<XTDGrouponConfig>, long>(list, count);
        }
    }
}
