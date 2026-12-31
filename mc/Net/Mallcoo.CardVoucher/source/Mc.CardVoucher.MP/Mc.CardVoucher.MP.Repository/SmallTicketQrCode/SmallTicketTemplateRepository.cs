using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 小票模板表-异步仓储
    /// </summary>
    public class SmallTicketTemplateRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<SmallTicketTemplate, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(SmallTicketTemplate);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert(SmallTicketTemplate entity)
        {
            await base.InsertAsync(entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        #endregion

        #region 修改

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> TempModify(SmallTicketTemplate entity)
        {
            var filter = Filter.Eq(nameof(SmallTicketTemplate.ID), entity.ID);
            var update = Update.Set(nameof(SmallTicketTemplate.PaperTemplateID), entity.PaperTemplateID).Set(nameof(SmallTicketTemplate.Type), entity.Type).Set(nameof(SmallTicketTemplate.Name), entity.Name).Set(nameof(SmallTicketTemplate.Img), entity.Img).Set(nameof(SmallTicketTemplate.TempKey), entity.TempKey);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        #endregion

        #region 查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SmallTicketTemplate> GetByID(long id)
        {
            var filter = Filter.Eq(nameof(SmallTicketTemplate.ID), id);
            return await base.GetAsync(filter: filter);
        }

        /// <summary>
        /// 根据纸张ID查询
        /// </summary>
        /// <param name="paperID"></param>
        /// <returns></returns>
        public async Task<List<SmallTicketTemplate>> GetByPID(long mid,long paperID)
        {
            var filter = Filter.Eq(nameof(SmallTicketTemplate.MallID), mid) & Filter.Eq(nameof(SmallTicketTemplate.PaperTemplateID), paperID) & Filter.Eq(nameof(SmallTicketTemplate.State), Enum.State.Normal);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isAdd">true:新增；false:修改</param>
        /// <returns></returns>
        public async Task<bool> IsExists(SmallTicketTemplate entity,bool isAdd=true)
        {
            var filter = Filter.Eq(nameof(SmallTicketTemplate.MallID), entity.MallID) & Filter.Eq(nameof(SmallTicketTemplate.Type), entity.Type) & Filter.Eq(nameof(SmallTicketTemplate.PaperTemplateID), entity.PaperTemplateID) & Filter.Eq(nameof(SmallTicketTemplate.TempKey), entity.TempKey);

            if(!isAdd)
            {
                filter = filter & Filter.Where(x=>x.ID!=entity.ID);
            }
            return (await base.GetAsync(filter: filter)) != null;
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<SmallTicketTemplate>,long>> GetList(long mid,string keyword,int skip=0,int limit=10)
        {
            var filter = Filter.Eq(nameof(SmallTicketTemplate.MallID), mid) & Filter.Eq(nameof(SmallTicketTemplate.State), Enum.State.Normal);
            if(!string.IsNullOrEmpty(keyword))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(keyword));
            }
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, skip: skip, limit: limit);
            return new Tuple<List<SmallTicketTemplate>, long>(list, count);
        }

        #endregion 


    }
}
