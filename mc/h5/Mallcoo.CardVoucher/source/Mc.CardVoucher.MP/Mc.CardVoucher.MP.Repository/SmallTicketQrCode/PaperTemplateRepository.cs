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
    /// 纸张模板-异步仓储
    /// </summary>
    public class PaperTemplateRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PaperTemplate, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(PaperTemplate);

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
        public async Task<bool> Insert(PaperTemplate entity)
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
        /// 修改(修改宽*高)
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> PaperModify(PaperTemplate entity)
        {
            var filter = Filter.Eq(nameof(PaperTemplate.ID), entity.ID);
            var update = Update.Set(nameof(PaperTemplate.TicketHeight), entity.TicketHeight).Set(nameof(PaperTemplate.TicketWidth), entity.TicketWidth).Set(nameof(PaperTemplate.Name), entity.Name).Set(nameof(PaperTemplate.Type), entity.Type).Set(nameof(PaperTemplate.Img), entity.Img);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="isDel">true:物理删除；false:逻辑删除；</param>
        /// <returns></returns>
        public async Task<bool> DelPaper(long id, bool isDel = true)
        {
            var filter = Filter.Eq(nameof(PaperTemplate.ID), id);
            if (isDel)
            {
                return (await base.FindOneAndDeleteAsync(filter: filter)) != null;
            }
            else
            {
                var update = Update.Set(nameof(PaperTemplate.State), Enum.State.Deleted);
                return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
            }
        }

        #endregion

        #region 查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PaperTemplate> GetByID(long id)
        {
            var filter = Filter.Eq(nameof(PaperTemplate.ID), id);
            return await base.GetAsync(filter: filter);
        }

        /// <summary>
        /// 通过IDList查询
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        public async Task<List<PaperTemplate>> GetByIDList(List<long> idlist)
        {
            var filter = Filter.In(nameof(PaperTemplate.ID), idlist);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 获取所有有效纸张模版数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<PaperTemplate>> GetNormalList(long mallID)
        {
            var filter = Filter.Eq(nameof(PaperTemplate.MallID), mallID) & Filter.Eq(nameof(PaperTemplate.State), Enum.State.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Img);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isAdd">true:新增；false:修改</param>
        /// <returns></returns>
        public async Task<bool> IsExists(PaperTemplate entity, bool isAdd = true)
        {
            var filter = Filter.Eq(nameof(PaperTemplate.Type), entity.Type) & Filter.Eq(nameof(PaperTemplate.TicketHeight), entity.TicketHeight) & Filter.Eq(nameof(PaperTemplate.TicketWidth), entity.TicketWidth) & Filter.Eq(nameof(PaperTemplate.State), entity.State);

            if (!isAdd)
            {
                filter = filter & Filter.Where(x => x.ID != entity.ID);
            }

            return (await base.GetAsync(filter: filter)) != null;
        }

        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<PaperTemplate>, long>> GetPaperList(PaperTemplate entity, int skip = 0, int limit = 10)
        {
            var filter = Filter.Eq(nameof(PaperTemplate.MallID), entity.MallID) & Filter.Eq(nameof(PaperTemplate.State), Enum.State.Normal);
            if (!string.IsNullOrEmpty(entity.Name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(entity.Name));
            }
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, skip: skip, limit: limit);
            return new Tuple<List<PaperTemplate>, long>(list, count);
        }

        #endregion 
    }
}
