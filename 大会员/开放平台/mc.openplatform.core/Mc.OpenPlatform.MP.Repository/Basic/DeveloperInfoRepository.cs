using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    #region 开发者信息-异步仓储

    /// <summary>
    /// 开发者信息-异步仓储
    /// </summary>
    public class DeveloperInfoRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DeveloperInfo, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(DeveloperInfo);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 后台分页查询

        /// <summary>
        /// 后台分页查询
        /// </summary>
        /// <param name="entity">查询条件实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<DeveloperInfo>, long>> GetPageList_MP(DeveloperInfo entity, DateTime createTimeBegin, DateTime createTimeEnd, int pageSize = 10, int pageIndex = 1)
        {
            //取得查询条件
            var filter = GetSelectWhere(entity, createTimeBegin, createTimeEnd);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);
            return new Tuple<List<DeveloperInfo>, long>(dataList, count);
        }

        #endregion

        #region 查询所有开发者
        /// <summary>
        /// 查询所有开发者
        /// </summary>
        /// <returns></returns>
        public async Task<List<DeveloperInfo>> GetDeveloperInfoList()
        {
            var data = await this.GetListAsync(); ;
            return data;
        }
        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(DeveloperInfo entity)
        {
            entity.UpdateID = entity.CreateID;
            entity.UpdateName = entity.CreateName;
            entity.UpdateTime = entity.CreateTime;
            await this.InsertAsync(entity);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = entity,
                MallID = 0,
                OperatingID = entity.CreateID,
                OperatingName = entity.CreateName,
                OperatingTime = entity.CreateTime,
                TableName = TableName,
                Type = MPLogType.Add
            });

            #endregion
        }

        #endregion

        #region 修改[不能改状态]

        /// <summary>
        /// 修改[不能改状态]
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Modify(DeveloperInfo entity)
        {
            if (entity.ID < 1) { return; }
            var filter = Filter.Eq(nameof(DeveloperInfo.ID), entity.ID);

            var contentBefore = await this.GetAsync(filter);

            var update = Update.Set(nameof(DeveloperInfo.Name), entity.Name)
                .Set(nameof(DeveloperInfo.Desc), entity.Desc)
                .Set(nameof(DeveloperInfo.PhoneNumber), entity.PhoneNumber)
                .Set(nameof(DeveloperInfo.RealName), entity.RealName)
                .Set(nameof(DeveloperInfo.Email), entity.Email)
                .Set(nameof(DeveloperInfo.UpdateID), entity.UpdateID)
                .Set(nameof(DeveloperInfo.UpdateName), entity.UpdateName)
                .Set(nameof(DeveloperInfo.UpdateTime), entity.UpdateTime)
                .Set(nameof(DeveloperInfo.IsCheckSensitiveInfo), entity.IsCheckSensitiveInfo)
                .Set(nameof(DeveloperInfo.DisableOutputMobile), entity.DisableOutputMobile)
                .Set(nameof(DeveloperInfo.DisableOutputAddress), entity.DisableOutputAddress)
                .Set(nameof(DeveloperInfo.DisableOutputEmail), entity.DisableOutputEmail)
                .Set(nameof(DeveloperInfo.DisableOutputWXID), entity.DisableOutputWXID)
                .Set(nameof(DeveloperInfo.DisableOutputQQ), entity.DisableOutputQQ)
                .Set(nameof(DeveloperInfo.DisableOutputPlateNumber), entity.DisableOutputPlateNumber);

            await this.UpdateOneAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = entity,
                MallID = 0,
                OperatingID = entity.UpdateID,
                OperatingName = entity.UpdateName,
                OperatingTime = entity.UpdateTime,
                TableName = TableName,
                Type = MPLogType.Update
            });

            #endregion
        }

        #endregion

        #region 修改状态

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <param name="state">状态</param>
        /// <returns></returns>
        public async Task UpdateState(long DevID, Mc.Mall.Enum.Status state, long updateID, string updateName)
        {
            if (DevID < 1) { return; }
            var filter = Filter.Eq(nameof(DeveloperInfo.ID), DevID);

            #region 查询原始数据

            var projection = Projection.Include(nameof(DeveloperInfo.ID)).Include(nameof(DeveloperInfo.State)).Include(nameof(DeveloperInfo.Name));
            var contentBefore = await this.GetAsync(filter, projection);

            #endregion

            var update = Update.Set(nameof(DeveloperInfo.State), state)
                .Set(nameof(DeveloperInfo.UpdateID), updateID)
                .Set(nameof(DeveloperInfo.UpdateName), updateName)
                .Set(nameof(DeveloperInfo.UpdateTime), DateTime.Now);
            //修改数据
            await this.UpdateOneAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = DevID,
                ContentAfter = string.Format("把ID为【{0}】第三方名称为【{1}】的数据，状态从【{2}】更新为【{3}】", DevID, contentBefore.Name, contentBefore.State.Description_OP(), state.Description_OP()),
                MallID = 0,
                OperatingID = updateID,
                OperatingName = updateName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.UpdateState
            });

            #endregion
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="entity">查询条件实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        private FilterDefinition<DeveloperInfo> GetSelectWhere(DeveloperInfo entity, DateTime createTimeBegin, DateTime createTimeEnd)
        {
            var filter = Filter.Empty;

            if (createTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(DeveloperInfo.CreateTime), createTimeBegin));
            }

            if (createTimeEnd > DateTime.MinValue && createTimeEnd > createTimeBegin)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(DeveloperInfo.CreateTime), createTimeEnd));
            }

            if (entity.CreateID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.CreateID), entity.CreateID));
            }

            if (!string.IsNullOrWhiteSpace(entity.CreateName))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.CreateName), entity.CreateName));
            }

            if (!string.IsNullOrWhiteSpace(entity.Desc))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.Desc), entity.Desc));
            }

            if (!string.IsNullOrWhiteSpace(entity.Email))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.Email), entity.Email));
            }

            if (entity.ID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.ID), entity.ID));
            }

            if (!string.IsNullOrWhiteSpace(entity.PhoneNumber))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.PhoneNumber), entity.PhoneNumber));
            }

            if (!string.IsNullOrWhiteSpace(entity.RealName))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.RealName), entity.RealName));
            }

            if (entity.State != null)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.State), entity.State));
            }

            if (!string.IsNullOrWhiteSpace(entity.Name))
            {
                //filter = Filter.And(filter, Filter.Eq(nameof(DeveloperInfo.Name), entity.Name));
                filter = Filter.And(filter, Filter.Where(x=>x.Name.Contains(entity.Name)));
            }

            return filter;
        }

        #endregion

        #region 查询有效开发者
        /// <summary>
        /// 查询有效开发者
        /// </summary>
        /// <param name="devId">开发者ID</param>
        /// <returns></returns>
        public async Task<List<DeveloperInfo>> GetDeveloperInfoNormalList(long devId)
        {
            var filter = Filter.Eq(nameof(DeveloperInfo.State), Mc.Mall.Enum.Status.Normal);
            if(devId > 0)
            {
                filter = filter & Filter.Eq(nameof(DeveloperInfo.ID), devId);
            }
            var projection = Projection.Include(nameof(DeveloperInfo.ID)).Include(nameof(DeveloperInfo.Name));
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion 

        #region 通过开发者ID集合查询有效开发者
        /// <summary>
        /// 通过开发者ID集合查询有效开发者
        /// </summary>
        /// <param name="devIDList">开发者ID集合</param>
        /// <returns></returns>
        public async Task<List<DeveloperInfo>> GetDeveloperInfoNormalListByIDList(List<long> devIDList)
        {
            var filter = Filter.Eq(nameof(DeveloperInfo.State), Mc.Mall.Enum.Status.Normal);
            if (devIDList!=null && devIDList.Count > 0)
            {
                filter = filter & Filter.Where(t => devIDList.Contains(t.ID));
            }
            var projection = Projection.Include(nameof(DeveloperInfo.ID)).Include(nameof(DeveloperInfo.Name));
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion 

    }

    #endregion
}
