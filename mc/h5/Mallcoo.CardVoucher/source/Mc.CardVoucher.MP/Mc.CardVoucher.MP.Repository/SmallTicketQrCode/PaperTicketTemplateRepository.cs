using Mc.CardVoucher.Repository.Mongo;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;
using Mc.CardVoucher.MP.Repository.Log;
using System.Threading.Tasks;
using MongoDB.Repository;

namespace Mc.CardVoucher.MP.Repository
{
    public class PaperTicketTemplateRepository : CardVoucherBaseRepositoryAsync_Mongo<PaperTicketTemplate, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(PaperTicketTemplate);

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
        public async Task<bool> PaperTicketTInsert(PaperTicketTemplate entity)
        {
            await base.InsertAsync(entity: entity);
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
        public async Task<bool> UpdateTemplate(PaperTicketTemplate entity)
        {
            var filter = Filter.Eq(nameof(PaperTicketTemplate.ID), entity.ID);
            var update = Update.Set(nameof(PaperTicketTemplate.JsonObj), entity.JsonObj).Set(nameof(PaperTicketTemplate.UpdatorID), entity.UpdatorID).Set(nameof(PaperTicketTemplate.Updator), entity.Updator).Set(nameof(PaperTicketTemplate.LastUpdateTime), entity.LastUpdateTime);

            return (base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        #endregion 
    }
}
