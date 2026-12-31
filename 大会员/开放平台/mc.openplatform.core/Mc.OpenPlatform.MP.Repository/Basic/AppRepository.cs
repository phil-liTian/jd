using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Basic
{
    #region 应用表-异步仓储

    /// <summary>
    /// 应用表-异步仓储
    /// </summary>
    public class AppRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<App, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(App);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 查询类型是否已经被选择
        /// <summary>
        /// 查询类型是否已经被选择
        /// </summary>
        /// <param name="devId">应用ID</param>
        /// <param name="typeId">应用类型ID</param>
        /// <returns></returns>
        public async Task<bool> IsExistsByDevID(long devId, long typeId)
        {
            var filter = Filter.Eq(nameof(App.DeveloperInfoID), devId) & Filter.Eq(nameof(App.AppTypeID), typeId) & Filter.Ne(nameof(App.IsBaseType), true);
            long count = await base.CountAsync(filter: filter);
            if (count > 0)
                return true;
            else
                return false;
        }

        #endregion

        #region 判断基础类型是否已经被使用
        /// <summary>
        /// 判断基础类型是否已经被使用
        /// </summary>
        /// <param name="typeId">基础类型Id</param>
        /// <returns></returns>
        public async Task<bool> IsExistsByAppID(long typeId)
        {
            var filter = Filter.Eq(nameof(App.AppTypeID), typeId) & Filter.Eq(nameof(App.IsBaseType), true);
            long count = await base.CountAsync(filter: filter);
            if (count > 0) return true; else return false;
        }

        #endregion

        #region 后台分页查询

        /// <summary>
        /// 后台分页查询
        /// </summary>
        /// <param name="entity">查询条件实体</param>
        /// <param name="idList">id集合</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<App>, long>> GetPageList_MP(App entity, List<string> idList, DateTime createTimeBegin, DateTime createTimeEnd, string privateKey, string publicKey, int pageSize = 10, int pageIndex = 1)
        {
            //取得查询条件
            var filter = GetSelectWhere(entity, idList, createTimeBegin, createTimeEnd, privateKey, publicKey);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);
            return new Tuple<List<App>, long>(dataList, count);
        }

        #endregion


        #region 获取所有应用
        /// <summary>
        /// 获取所有应用
        /// </summary>
        /// <returns></returns>
        public async Task<List<App>> GetAppList()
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
        public async Task Add(App entity)
        {
            entity.UpdateID = entity.CreateID;
            entity.UpdateName = entity.CreateName;
            entity.UpdateTime = entity.CreateTime;
            await this.InsertAsync(entity);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = entity,
                MallID = entity.MallID,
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
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType =14,ConnName = "MongoDB_MP_OpenPlatform", DBName = "OpenPlatform", EntityName = "Mc.OpenPlatform.Entity.App", IDFieldType = IDFieldType.ObjectId)]
        public async Task Modify(string id,App entity)
        {
            if (string.IsNullOrWhiteSpace(entity.ID)) { return; }
            var filter = Filter.Eq(nameof(App.ID), entity.ID);

            var contentBefore = this.GetAsync(filter);

            var update = Update.Set(nameof(App.Desc), entity.Desc)
                .Set(nameof(App.IsPerpetual), entity.IsPerpetual)
                .Set(nameof(App.BeginTime), entity.BeginTime)
                .Set(nameof(App.EndTime), entity.EndTime)
                .Set(nameof(App.AppTypeID), entity.AppTypeID)
                .Set(nameof(App.IsBaseType), entity.IsBaseType)
                .Set(nameof(App.ScopeList), entity.ScopeList)
                .Set(nameof(App.Name), entity.Name)
                .Set(nameof(App.Logo), entity.Logo)
                .Set(nameof(App.MallIDList), entity.MallIDList)
                .Set(nameof(App.UpdateID), entity.UpdateID)
                .Set(nameof(App.UpdateName), entity.UpdateName)
                .Set(nameof(App.UpdateTime), entity.UpdateTime);

            await this.UpdateOneAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = entity,
                MallID = entity.MallID,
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
        /// <param name="APPID">应用ID</param>
        /// <param name="state">状态</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>
        public async Task ModifyState(string APPID, Mc.Mall.Enum.Status state, long updateID, string updateName)
        {
            if (string.IsNullOrWhiteSpace(APPID)) { return; }
            var filter = Filter.Eq(nameof(App.ID), APPID);

            #region 查询原始数据

            var projection = Projection.Include(nameof(App.ID)).Include(nameof(App.State)).Include(nameof(App.Name));
            var contentBefore = await this.GetAsync(filter, projection);

            #endregion

            var update = Update.Set(nameof(App.State), state)
                .Set(nameof(App.UpdateID), updateID)
                .Set(nameof(App.UpdateName), updateName)
                .Set(nameof(App.UpdateTime), DateTime.Now);
            //修改数据
            var result = await this.FindOneAndUpdateAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = APPID,
                ContentAfter = string.Format("把ID为【{0}】第三方名称为【{1}】的数据，状态从【{2}】更新为【{3}】", APPID, contentBefore.Name, contentBefore.State.Description_OP(), state.Description_OP()),
                MallID = result.MallID,
                OperatingID = updateID,
                OperatingName = updateName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.UpdateState
            });

            #endregion
        }

        #endregion

        #region 更新应用密钥

        /// <summary>
        /// 更新应用密钥
        /// </summary>
        /// <param name="APPID">应用ID</param>
        /// <param name="ExpireTime">应用密钥重置后过期时间(分钟)</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>
        //public async Task<App> ModifyWebAPPKey(string APPID, int ExpireTime, long updateID, string updateName)
        //{
        //    //获取应用原始信息
        //    var entity = await this.GetAsync(APPID);

        //    entity.KeyList.ForEach(delegate (WebAPPKey item)
        //    {
        //        if (item.IsTemporary == false)
        //        {
        //            item.EndTime = DateTime.Now.AddMinutes(ExpireTime);
        //            item.IsTemporary = true;
        //            item.AnnulID = updateID;
        //            item.AnnulName = updateName;
        //            item.AnnulTime = DateTime.Now;
        //        }
        //    });
        //    entity.KeyList.Add(new WebAPPKey()
        //    {
        //        IsTemporary = false,
        //        PrivateKey = Guid.NewGuid().ToString("N"),
        //        PublicKey = Guid.NewGuid().ToString("N")
        //    });
        //    var filter = Filter.Eq(nameof(App.ID), APPID);
        //    var update = Update.Set(nameof(App.KeyList), entity.KeyList);

        //    #region 新增日志

        //    await mplogRepAsync.Add(new MPOperatingLog()
        //    {
        //        ContentBefore = await this.GetAsync(APPID),
        //        ContentAfter = entity,
        //        MallID = entity.MallID,
        //        OperatingID = updateID,
        //        OperatingName = updateName,
        //        OperatingTime = DateTime.Now,
        //        TableName = TableName,
        //        Type = MPLogType.Update
        //    });

        //    #endregion

        //    var result = await this.FindOneAndUpdateAsync(filter, update);

        //    return result;
        //}

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="entity">查询条件实体</param>
        /// <param name="idList">id集合</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="publicKey">公钥</param>
        private FilterDefinition<App> GetSelectWhere(App entity, List<string> idList, DateTime createTimeBegin, DateTime createTimeEnd, string privateKey, string publicKey)
        {
            var filter = Filter.Empty;
            if (idList != null && idList.Count > 0)
            {
                filter = Filter.And(filter, Filter.In(nameof(App.ID), idList));
            }
            if (createTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(App.CreateTime), createTimeBegin));
            }

            if (createTimeEnd > DateTime.MinValue && createTimeEnd > createTimeBegin)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(App.CreateTime), createTimeEnd));
            }

            if (entity.CreateID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.CreateID), entity.CreateID));
            }

            if (!string.IsNullOrWhiteSpace(entity.CreateName))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.CreateName), entity.CreateName));
            }

            if (entity.DeveloperInfoID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.DeveloperInfoID), entity.DeveloperInfoID));
            }

            if (entity.MallID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.MallID), entity.MallID));
            }
            if (entity.MallGroupID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.MallGroupID), entity.MallGroupID));
            }

            if (!string.IsNullOrWhiteSpace(entity.Name))
            {
                //filter = Filter.And(filter, Filter.Eq(nameof(App.Name), entity.Name));
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(entity.Name)));
            }

            //if (!string.IsNullOrWhiteSpace(privateKey))
            //{
            //    filter = Filter.And(filter, Filter.Eq(nameof(App.KeyList) + "." + nameof(WebAPPKey.PrivateKey), privateKey));
            //}

            //if (!string.IsNullOrWhiteSpace(publicKey))
            //{
            //    filter = Filter.And(filter, Filter.Eq(nameof(App.KeyList) + "." + nameof(WebAPPKey.PublicKey), publicKey));
            //}

            if (!string.IsNullOrWhiteSpace(entity.MallName))
            {
                //filter = Filter.And(filter, Filter.Eq(nameof(App.MallName), entity.MallName));
                filter = Filter.And(filter, Filter.Where(x => x.MallName.Contains(entity.MallName)));
            }

            if (!string.IsNullOrWhiteSpace(entity.ID))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.ID), entity.ID));
            }

            if (entity.State != null)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.State), entity.State));
            }
            if (entity.OrgType.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(App.OrgType), entity.OrgType.Value));
            }

            return filter;
        }

        #endregion


        #region 第三方开发者应用列表

        /// <summary>
        /// 第三方开发者应用列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<App>, long>> GetThirdPartyAppInPage(ThirdPartyAPPParam param)
        {
            //是否被冻结的应用要显示出来
            var filter = Filter.Eq(nameof(App.MallID), param.MallID) & Filter.Eq(nameof(App.State), Mc.Mall.Enum.Status.Normal);
            if (!string.IsNullOrEmpty(param.Name))
            {
                var regex = new System.Text.RegularExpressions.Regex(param.Name.Trim(), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                filter = filter & Filter.Regex(nameof(App.Name), regex);
            }

            //拿到数量
            long count = await this.CountAsync(filter);

            //Projection
            List<ProjectionDefinition<App>> projections = new List<ProjectionDefinition<App>>();
            string[] projectionArray = new string[]
            {
                nameof(App.ID), nameof(App.Name), nameof(App.DeveloperInfoID), nameof(App.IsPerpetual),nameof(App.BeginTime),nameof(App.EndTime)
            };
            Array.ForEach(projectionArray, name => { projections.Add(Projection.Include(name)); });
            var projection = Projection.Combine(projections);

            //Sort
            var sort = Sort.Descending(nameof(App.ID));

            var data = await this.GetListAsync(filter, projection, sort, param.PageSize, param.PageSize * (param.PageIndex - 1));
            return new Tuple<List<App>, long>(data, count); ;
        }

        #endregion

        #region 修改名称

        /// <summary>
        /// 修改名称
        /// </summary>
        /// <param name="APPID">应用ID</param>
        /// <param name="state">状态</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>
        public async Task<bool> ModifyName(string APPID,string name,long updateID, string updateName)
        {
            if (string.IsNullOrWhiteSpace(APPID)) { return false; }
            var filter = Filter.Eq(nameof(App.ID), APPID);

            #region 查询原始数据

            var projection = Projection.Include(nameof(App.ID)).Include(nameof(App.State)).Include(nameof(App.Name));
            var contentBefore = await this.GetAsync(filter, projection);

            #endregion

            var update = Update.Set(nameof(App.Name), name)
                .Set(nameof(App.UpdateID), updateID)
                .Set(nameof(App.UpdateName), updateName)
                .Set(nameof(App.UpdateTime), DateTime.Now);
            //修改数据
            var result = await this.FindOneAndUpdateAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = APPID,
                ContentAfter = string.Format("把ID为【{0}】第三方名称为【{1}】的数据，名称从【{2}】更新为【{3}】", APPID, contentBefore.Name, contentBefore.Name, name),
                MallID = result.MallID,
                OperatingID = updateID,
                OperatingName = updateName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.UpdateState
            });

            #endregion

            return result == null ? false : true;
        }

        #endregion

    }

    #endregion
}
