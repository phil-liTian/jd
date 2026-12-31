using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class TemplateRepo : MallBase_OPLog_Repository_Mongo<Template, long>
    {
        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <returns></returns>
        public async Task<Tuple<List<Template>, long>> GetList(string title, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(title)&& title!="undefined")
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Template.Title), title));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Template.Status), Status.Normal));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Ascending(p => p.CreateTime), skip: skip);
            return new Tuple<List<Template>, long>(dataList, count);
        }

        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<Template> GetById(long? id, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            if (id.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Template.ID), id));
                return await this.GetAsync(id: id.Value);
            }
            else {
                return new Template();
            }

        }


        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertTemplate(Template entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> ModifyTemplate(Template entity)
        {
            var filter = Filter.Eq(nameof(Template.ID), entity.ID);

            var update = Update.Set(nameof(Template.TemplateID), entity.TemplateID)
                               .Set(nameof(Template.Title), entity.Title)
                               .Set(nameof(Template.TempContent), entity.TempContent)
                               .Set(nameof(Template.Content), entity.Content)
                               .Set(nameof(Template.UpdateTime), entity.UpdateTime)
                               .Set(nameof(Template.UpdatorID), entity.UpdatorID)
                               .Set(nameof(Template.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">唯一ID</param>
        /// <param name="updateId">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>

        public async Task<bool> UpdateStatus(long id, long updateId, string updateName)
        {
            var filter = Filter.Eq(nameof(Template.ID), id);
            var update = Update.Set(nameof(Template.Status), Status.Deleted).Set(nameof(Template.UpdatorID), updateId).Set(nameof(Template.Updator), updateName).Set(nameof(Template.UpdateTime), DateTime.Now);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

        #region 根据模板ID查询是否存在
        /// <summary>
        /// 根据模板ID查询是否存在
        /// </summary>
        /// <param name="templateID">Code</param>
        /// <returns></returns>
        public async Task<bool> IsExistsTemplateID(string templateID)
        {
            var IsExistsTemplateID = false;
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(templateID))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Template.TemplateID), templateID));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Template.Status), Status.Normal));
            long count = await this.CountAsync(filter: filter);
            if (count > 0)
            {
                IsExistsTemplateID = true;
            }
            return IsExistsTemplateID;
        }
        #endregion

    }
}
