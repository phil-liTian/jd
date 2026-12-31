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
    public class PaperTicketTemplateService
    {
        /// <summary>
        /// 模板
        /// </summary>
        private PaperTicketTemplateRepository paperTempAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PaperTicketTemplateRepository>();
            }
        }

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> PaperTicketTInsert(PaperTicketTemplate entity)
        {
            return await paperTempAsync.PaperTicketTInsert(entity: entity);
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
            return await paperTempAsync.UpdateTemplate(entity: entity);
        }
        #endregion

        #region 模版通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PaperTicketTemplate> GetByID(long id)
        {
            return await paperTempAsync.GetAsync(id: id);
        }

        #endregion
         

    }
}
