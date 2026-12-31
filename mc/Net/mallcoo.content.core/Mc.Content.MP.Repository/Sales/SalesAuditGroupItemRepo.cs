using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Sales
{
    public class SalesAuditGroupItemRepo : ContentBaseRepository_Mongo<SalesAuditGroupItem, long>
    {

        public async Task<Tuple<List<SalesAuditGroupItem>,long>> GetPageList(long mallID,string name,int pageIndex = 1,int pageSize = 10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.Status, 1)
                ) ;
            if(!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter,Filter.Where(x => x.GroupName.Contains(name)));
            }
            var totalCount =await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
            return new Tuple<List<SalesAuditGroupItem>, long>(list, totalCount);
        }
        /// <summary>
        /// 获取用户管理分组的数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<List<SalesAuditGroupItem>> GetUserManageShopList(long mallID,long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.Status, 1),
                                Filter.Where(x => x.CmsUserIdList.Contains(userID))
                );
            return await base.GetListAsync(filter:filter);

        }
        /// <summary>
        /// 组别名称是否存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public async Task<bool> NameIsExists(long mallID,string name,long groupID)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.Eq(x => x.Status,1),
                               Filter.Eq(x => x.GroupName, name)
               );
            if(groupID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Ne(x => x.ID,groupID)
                    );
            }
            return await base.ExistsAsync(filter);
        }

        public async Task<SalesAuditGroupItem> SalesAuditGroupEdit(SalesAuditGroupItem item)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, item.ID),
                                Filter.Eq(x => x.MallID, item.MallID)
                );
            var update = Update.Set(x => x.GroupName, item.GroupName)
                               .Set(x => x.ShopIdList, item.ShopIdList)
                               .Set(x => x.ShopItemList, item.ShopItemList)
                               .Set(x => x.CmsUserIdList, item.CmsUserIdList)
                               .Set(x => x.CmsUserItemList, item.CmsUserItemList)
                               .Set(x => x.UpdateTime, item.UpdateTime)
                               .Set(x => x.Updator, item.Updator)
                               .Set(x => x.UpdatorID, item.UpdatorID);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public async Task<SalesAuditGroupItem> SalesAuditGroupDel(long groupID)
        {
            var filter = Filter.Eq(x => x.ID, groupID);
            var update = Update.Set(x => x.Status, -1);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
    }
}
