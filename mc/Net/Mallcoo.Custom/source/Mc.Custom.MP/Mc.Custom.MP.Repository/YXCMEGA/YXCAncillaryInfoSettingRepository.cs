using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.YXCMEGA
{
    public class YXCAncillaryInfoSettingRepository : CustomBaseRepository_Mongo<YXCAncillaryInfoSetting, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public YXCAncillaryInfoSettingRepository() : base()
        {

        }
        #endregion
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.YXCMEGA.YXCAncillaryInfoSetting")]
        public async Task UpdateSettingAsync(long id, YXCAncillaryInfoSetting model)
        {
            await UpdateOneAsync(e => e.ID == id, model);
        }

        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<YXCAncillaryInfoSetting>, long>> GetInfoSettingList(long mallID, int pageIndex, int pageSize, string title)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.IsDel == false);
            if (!string.IsNullOrEmpty(title))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Title.Contains(title)));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<YXCAncillaryInfoSetting>, long>(list, count);
        }
    }
}
