using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 小票模板
    /// </summary>
    public class SmallTicketTempService
    {
        /// <summary>
        /// 模板
        /// </summary>
        private SmallTicketTemplateRepositoryAsync ticketTempAsync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketTemplateRepositoryAsync>();
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert(SmallTicketTemplate entity)
        {
            return await ticketTempAsync.Insert(entity: entity);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> TempModify(SmallTicketTemplate entity)
        {
            return await ticketTempAsync.TempModify(entity: entity);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SmallTicketTemplate> GetByID(long id)
        {
            return await ticketTempAsync.GetByID(id: id);
        }

        /// <summary>
        /// 根据纸张ID查询
        /// </summary>
        /// <param name="paperID"></param>
        /// <returns></returns>
        public async Task<List<SmallTicketTemplate>> GetByPID(long mid, long paperID)
        {
            return await ticketTempAsync.GetByPID(mid:mid,paperID: paperID);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isAdd">true:新增；false:修改</param>
        /// <returns></returns>
        public async Task<bool> IsExists(SmallTicketTemplate entity, bool isAdd=true)
        {
            return await ticketTempAsync.IsExists(entity: entity, isAdd: isAdd);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<SmallTicketTemplate>, long>> GetList(long mid, string keyword, int skip = 0, int limit = 10)
        {
            return await ticketTempAsync.GetList(mid:mid,keyword: keyword, skip: skip, limit: limit);
        }
    }
}
