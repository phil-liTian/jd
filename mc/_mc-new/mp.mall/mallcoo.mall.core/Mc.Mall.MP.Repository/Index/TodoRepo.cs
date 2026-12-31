using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository.Index
{
    public class TodoRepo : MallBase_OPLog_Repository_Mongo<Todo, long>
    {
        #region 获取待处理事项列表
        /// <summary>
        /// 获取待处理事项列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<Todo>, long>> GetList(int pageIndex, int pageSize=20)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Ascending(p => p.ID), skip: skip);
            return new Tuple<List<Todo>, long>(dataList, count);
        }
        #endregion

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertTodo(Todo entity)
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

        public async Task<bool> ModifyTodo(Todo entity)
        {
            var filter = Filter.Eq(nameof(Todo.ID), entity.ID);

            var update = Update.Set(nameof(Todo.Name), entity.Name)
                               .Set(nameof(Todo.Code), entity.Code)
                               .Set(nameof(Todo.UpdateTime), entity.UpdateTime)
                               .Set(nameof(Todo.UpdatorID), entity.UpdatorID)
                               .Set(nameof(Todo.Updator), entity.Updator)
                               .Set(nameof(Todo.Desc), entity.Desc)
                               .Set(nameof(Todo.Url), entity.Url);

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
            var filter = Filter.Eq(nameof(Todo.ID), id);
            var update = Update.Set(nameof(Todo.Status), Status.Deleted).Set(nameof(Todo.UpdatorID), updateId).Set(nameof(Todo.Updator), updateName).Set(nameof(Todo.UpdateTime), DateTime.Now);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

        /// <summary>
        /// 根据Code查询是否存在
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns></returns>
        public async Task<bool> IsExistsCode(string code)
        {
            var isExistsCode = false;
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(code))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Todo.Code), code));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            long count = await this.CountAsync(filter: filter);
            if (count > 0)
            {
                isExistsCode = true;
            }
            return isExistsCode;
        }

        /// <summary>
        /// 根据Name查询是否存在
        /// </summary>
        /// <param name="ID">ID</param>
        /// <param name="name">名称</param>
        /// <returns></returns>
        public async Task<bool> IsExistsName(string name)
        {
            var isExistsName = false;
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Todo.Name), name));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            long count = await this.CountAsync(filter: filter);
            if (count > 0)
            {
                isExistsName = true;
            }
            return isExistsName;
        }
    }
}
