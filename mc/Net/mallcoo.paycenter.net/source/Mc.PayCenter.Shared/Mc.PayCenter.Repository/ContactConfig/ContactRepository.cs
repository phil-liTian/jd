using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 联系人
    /// </summary>
    [DependencyIoc(typeof(ContactRepository))]
    public class ContactRepository : BaseRepositoryAsync<Contact, long>
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(Contact entity)
        {
            await base.InsertAsync(entity: entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Modify_Async(Contact entity)
        {
            //var filter = Filter.Eq(nameof(Contact.ID), entity.ID);

           // var update = Update.Set(nameof(Contact.Phone), entity.Phone).Set(nameof(Contact.NickName), entity.NickName).Set(nameof(Contact.Email), entity.Email).Set(nameof(Contact.OpenId), entity.OpenId).Set(nameof(Contact.Enabled), entity.Enabled).Set(nameof(Contact.NotifyEvents), entity.NotifyEvents).Set(nameof(Contact.MallIDList), entity.MallIDList);
            return (await base.FindOneAndUpdateAsync(a=>a.ID==entity.ID,entity)) != null;
        }

        /// <summary>
        /// 查询这个手机号是否已经存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="phone"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(long id, string phone)
        {
            var filter = Filter.Eq(nameof(Contact.Phone), phone);
            if (id > 0)
            {
                filter = filter & Filter.Ne(nameof(Contact.ID), id);
                var searchEn = await base.GetAsync(filter: filter);
                if (searchEn != null)
                    return true;
                else
                    return false;
            }
            else
            {
                var searchEn = await base.GetAsync(filter: filter);
                if (searchEn != null)
                    return true;
                else
                    return false;
            }
        }

        /// <summary>
        /// 查询记录
        /// </summary>
        /// <param name="phone">手机号码</param>
        /// <param name="mallIDList">当前用户所管理的商场</param>
        /// <param name="mallid">商场</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<Contact>, long>> GetList_Async(string phone, List<long> mallIDList, long mallid, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(phone))
            {
                filter = filter & Filter.Eq(nameof(Contact.Phone), phone);
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filter = filter & Filter.AnyIn(nameof(Contact.MallIDList), mallIDList);
            }
            if (mallid > 0)
            {
                filter = filter & Filter.Where(x => x.MallIDList.Contains(mallid));
            }

            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter,sort:Sort.Descending(x=>x.ID), skip: (pageIndex - 1), limit: pageSize);
            return new Tuple<List<Contact>, long>(list, count);
        }
    }
}
