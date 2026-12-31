using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.Repository
{
    public class BasicDataRepo : MallBase_OPLog_Repository_Mongo<BasicData, long>
    {
        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="parentId">父级ID</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <param name="isNormal">是否取状态为Normal数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<BasicData>, long>> GetList( long? parentId = null, int pageIndex = 1, int pageSize = int.MaxValue,bool isNormal=true)
        {
            var filter = Filter.Empty;
            if (parentId.HasValue && parentId.Value > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.ParentID), parentId));
            }
            else {
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.ParentID), 0));
            }
            if (isNormal) {
                filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            }
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Ascending(p => p.SortNum), skip: skip);
            return new Tuple<List<BasicData>, long>(dataList, count);
        }

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertBasicData(BasicData entity)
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

        public async Task<bool> ModifyBasicData(BasicData entity)
        {
            var filter = Filter.Eq(nameof(BasicData.ID), entity.ID);

            var update = Update.Set(nameof(BasicData.Name), entity.Name)
                               .Set(nameof(BasicData.UpdateTime), entity.UpdateTime)
                               .Set(nameof(BasicData.UpdatorID), entity.UpdatorID)
                               .Set(nameof(BasicData.Updator), entity.Updator)
                               .Set(nameof(BasicData.Desc), entity.Desc);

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
            var filter = Filter.Eq(nameof(BasicData.ID), id);
            var update = Update.Set(nameof(BasicData.Status), Status.Deleted).Set(nameof(BasicData.UpdatorID), updateId).Set(nameof(BasicData.Updator), updateName).Set(nameof(BasicData.UpdateTime), DateTime.Now);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="modellist">分类实体</param>
        public async Task<bool> UpdateSort(List<BasicData> modellist)
        {
            //定义是否成功变量
            bool bRet = true;
            if (modellist != null && modellist.Count > 0)
            {
                //循环更新分类的排序
                foreach (BasicData dict in modellist)
                {
                    var filter = Filter.Empty;
                    filter = Filter.Eq(nameof(BasicData.ID), dict.ID);
                    var update = Update.Set(nameof(BasicData.SortNum), dict.SortNum);
                    var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                }
            }
            return bRet;
        }

        /// <summary>
        /// 字典列表分类
        /// </summary>
        /// <returns></returns>
        public async Task<List<BasicData>> GetList()
        {
            var filter = Filter.Empty;
            filter = Filter.Eq(nameof(BasicData.Status), Status.Normal);
            var dataList = await this.GetListAsync(filter: filter, limit: 0, sort: Sort.Ascending(p => p.SortNum), skip: 0);
            return dataList.ToList();
        }

        /// <summary>
        /// 根据Code查询是否存在
        /// </summary>
        /// <param name="parentID">父级ID</param>
        /// <param name="code">Code</param>
        /// <returns></returns>
        public async  Task<bool> IsExistsCode(long? parentID,string code)
        {
            var isExistsCode = false;
            var filter = Filter.Empty;
            if (parentID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.ParentID), parentID));
            }
            if (!string.IsNullOrEmpty(code)) {
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.Code), code));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            long count = await this.CountAsync(filter: filter);
            if (count>0) {
                isExistsCode = true;
            }
            return isExistsCode;
        }

        /// <summary>
        /// 根据Name查询是否存在
        /// </summary>
        /// <param name="parentID">父级ID</param>
        /// <param name="name">名称</param>
        /// <returns></returns>
        public async Task<bool> IsExistsName( long? parentID,string name)
        {
            var isExistsName = false;
            var filter = Filter.Empty;
            if (parentID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.ParentID), parentID));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.Name), name));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            long count = await this.CountAsync(filter: filter);
            if (count > 0)
            {
                isExistsName = true;
            }
            return isExistsName;
        }


        #region 根据Code查询所有子项信息
        /// <summary>
        /// 根据Code查询所有项目信息
        /// </summary>
        /// <param name="code"></param>
        /// <param name="isParent"></param>
        /// <returns></returns>
        public async Task<List<BasicData>> GetBasicDataList(string code)
        {
            var filter = Filter.Eq(nameof(BasicData.Code), code) & Filter.Eq(nameof(BasicData.Status), Status.Normal);
            //查询父类数据
            filter = filter & Filter.Eq(nameof(BasicData.ParentID), 0);
            var entity = await base.GetAsync(filter: filter);
            if (entity != null)
            {
                #region 再根据父类查询子类
                filter = Filter.Eq(nameof(BasicData.ParentID), entity.ID);
                filter = filter & Filter.Eq(nameof(BasicData.Status), Status.Normal);
                var list = await base.GetListAsync(filter: filter);
                if(list!=null & list.Count > 0)
                {
                    //是否把父类也加入返回
                    //list.Add(entity);
                    return list;
                }
                else
                {
                    //是否需要返回父类数据

                }
                #endregion
            }
            return new List<BasicData>();
        }

        #endregion

    }
}
