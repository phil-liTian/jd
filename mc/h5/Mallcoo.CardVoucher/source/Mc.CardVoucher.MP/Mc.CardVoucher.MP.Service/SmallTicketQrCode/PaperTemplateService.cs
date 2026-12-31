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
    public class PaperTemplateService
    {
        /// <summary>
        /// 纸张样式模板
        /// </summary>
        private PaperTemplateRepositoryAsync paperTempAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PaperTemplateRepositoryAsync>();
            }
        }

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert(PaperTemplate entity)
        {
            return await paperTempAsync.Insert(entity: entity);
        }
        #endregion

        #region 纸张

        /// <summary>
        /// 获取所有有效纸张模版数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<PaperTemplate>> GetNormalList(long mallID)
        {
            return await paperTempAsync.GetNormalList(mallID: mallID);
        }

        #endregion 
                
        /// <summary>
        /// 修改(修改宽*高)
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> PaperModify(PaperTemplate entity)
        {
            return await paperTempAsync.PaperModify(entity: entity);
        }

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="isDel">true:物理删除；false:逻辑删除；</param>
        /// <returns></returns>
        public async Task<bool> DelPaper(long id, bool isDel = true)
        {
            return await paperTempAsync.DelPaper(id: id,isDel:isDel);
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
            return await paperTempAsync.GetByID(id: id);
        }

        /// <summary>
        /// 通过IDList查询
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        public async Task<List<PaperTemplate>> GetByIDList(List<long> idlist)
        {
            return await paperTempAsync.GetByIDList(idlist: idlist);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isAdd">true:新增；false:修改</param>
        /// <returns></returns>
        public async Task<bool> IsExists(PaperTemplate entity, bool isAdd = true)
        {
            return await paperTempAsync.IsExists(entity: entity, isAdd: isAdd);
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
            return await paperTempAsync.GetPaperList(entity: entity, skip: skip, limit: limit);
        }

        #endregion 

    }
}
