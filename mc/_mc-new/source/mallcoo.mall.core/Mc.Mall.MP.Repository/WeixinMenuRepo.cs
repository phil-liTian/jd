using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace Mc.Mall.MP.Repository
{
    public class WeixinMenuRepo : MallBase_OPLog_Repository_Mongo<WeixinMenu, long>
    {
        public Task<List<WeixinMenu>> GetList(long mallID, string name, WeixinMenuPubStatus? pubStatus, DateTime? pubStartTime, DateTime? pubEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, name, pubStatus, pubStartTime, pubEndTime);

            SortDefinition<WeixinMenu> sort = Sort.Descending(t=>t.IsUsing).Descending(t=>t.UpdateTime);
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        public Task<long> GetCount(long mallID, string name, WeixinMenuPubStatus? pubStatus, DateTime? pubStartTime, DateTime? pubEndTime)
        {
            var filter = GetListFilter(mallID, name, pubStatus, pubStartTime, pubEndTime);

            return CountAsync(filter);
        }

        public FilterDefinition<WeixinMenu> GetListFilter(long mallID, string name, WeixinMenuPubStatus? pubStatus, DateTime? pubStartTime, DateTime? pubEndTime)
        {
            List<FilterDefinition<WeixinMenu>> filterList = new List<FilterDefinition<WeixinMenu>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())));
            }
            if (pubStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PubStatus, pubStatus.Value));
            }
            if (pubStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.PubTime, pubStartTime.Value));
            }
            if (pubEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.PubTime, pubEndTime.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        public Task<WeixinMenu> Get(long ID)
        {
            return GetAsync(ID);
        }

        /// <summary>
        /// 发布当前菜单，并将当前使中的菜单置为已过期
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task SetMenuPublish(long menuID, long uid, string name)
        {
            DateTime now = DateTime.Now;
            var model = await Get(menuID);
            var oldEntity = model.ToBsonDocument();

            //将当前使中的菜单置为已过期
            var curMenus = await GetListAsync(t => t.MallID == model.MallID && t.ID != model.ID && t.PubStatus == WeixinMenuPubStatus.Using);
            foreach (var curMenu in curMenus)
            {
                if (curMenu != null)
                {
                    var oldCurEntity = curMenu.ToBsonDocument();

                    curMenu.IsUsing = false;
                    curMenu.PubStatus = WeixinMenuPubStatus.Expired;
                    curMenu.UpdateTime = now;
                    curMenu.UpdatorID = uid;
                    curMenu.Updator = name;
                    await UpdateAsync(t => t.ID == curMenu.ID, curMenu, oldCurEntity);
                }
            }

            //发布菜单
            model.IsUsing = true;
            model.PubStatus = WeixinMenuPubStatus.Using;
            model.PubTime = now;
            model.UpdateTime = now;
            model.UpdatorID = uid;
            model.Updator = name;
            await UpdateAsync(t => t.ID == model.ID, model, oldEntity);
        }

    }

}
