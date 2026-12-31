using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.Basic
{
    ///// <summary>
    ///// 商务服务-异步仓储
    ///// </summary>
    //public class BusineServiceRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<BusineService, long>
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 表名
    //    /// </summary>
    //    private const string TableName = nameof(BusineService);

    //    /// <summary>
    //    /// 查询条件
    //    /// </summary>
    //    //private FilterDefinition<BusineService> filter;

    //    /// <summary>
    //    /// 日志记录-异步仓储
    //    /// </summary>
    //    private OperatingLogRepositoryAsync olra
    //    {
    //        get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
    //    }

    //    #endregion

    //    #region 分页查询

    //    /// <summary>
    //    /// 分页查询[为前台或接口做的测试分页新写法]
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <param name="createTimeBegin">创建时间[开始]</param>
    //    /// <param name="createTimeEnd">创建时间[结束]</param>
    //    /// <param name="pageSize">数量</param>
    //    /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<BusineService>, long>> GetPageList(BusineService bs, DateTime createTimeBegin, DateTime createTimeEnd, int pageSize = 10, long minID = 0)
    //    {
    //        //取得查询条件
    //        var filter = GetSelectWhere(bs, createTimeBegin, createTimeEnd);
    //        //查询当前条件下数据的数量
    //        long count = await this.CountAsync(filter: filter);

    //        #region 补充查询条件

    //        if (minID == 0)
    //        {
    //            filter = Filter.And(filter, Filter.Gt(nameof(BusineService.ID), minID));
    //        }
    //        else if (minID > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Lt(nameof(BusineService.ID), minID));
    //        } 

    //        #endregion

    //        var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID));

    //        return new Tuple<List<BusineService>, long>(dataList, count);
    //    }

    //    /// <summary>
    //    /// 分页查询
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <param name="createTimeBegin">创建时间[开始]</param>
    //    /// <param name="createTimeEnd">创建时间[结束]</param>
    //    /// <param name="pageSize">数量</param>
    //    /// <param name="pageIndex">页数</param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<BusineService>, long>> GetPageList(BusineService bs, DateTime createTimeBegin, DateTime createTimeEnd, int pageSize = 10, int pageIndex = 1)
    //    {
    //        //取得查询条件
    //        var filter = GetSelectWhere(bs, createTimeBegin, createTimeEnd);
    //        //查询当前条件下数据的数量
    //        long count = await this.CountAsync(filter: filter);
    //        //跳过的数量
    //        int skip = (pageIndex - 1) * pageSize;

    //        var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);

    //        return new Tuple<List<BusineService>, long>(dataList, count);
    //    }

    //    /// <summary>
    //    /// 通过商场ID查询商场下的商务服务
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public Task<List<BusineService>> GetAll(long mallID)
    //    {
    //        return this.GetListAsync(p => p.MallID == mallID && p.State == State.Normal, x => new { x.ID, x.Name }, limit: 1000);
    //    }

    //    #endregion

    //    #region 判断商务服务是否存在

    //    /// <summary>
    //    /// 判断商务服务是否存在
    //    /// </summary>
    //    /// <param name="name">商务服务名称</param>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public async Task<bool> IsBusineService(string name, long mallID)
    //    {
    //        //通过商务服务名称和状态查询
    //        var data = await this.GetAsync(p => p.Name == name && p.MallID == mallID && p.State == Enum.State.Normal);
    //        //判断商务服务是否存在
    //        if (data != null)
    //        {
    //            return true;
    //        }
    //        else
    //        {
    //            return false;
    //        }
    //    }

    //    #endregion

    //    #region 修改

    //    /// <summary>
    //    /// 修改
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <returns></returns>
    //    public async System.Threading.Tasks.Task Modify(BusineService bs)
    //    {
    //        if (bs.ID > 0)
    //        {
    //            UpdateDefinition<BusineService> update = Update.Set(nameof(BusineService.UpdateID), bs.UpdateID).Set(nameof(BusineService.UpdateName), bs.UpdateName).Set(nameof(BusineService.UpdateTime), bs.UpdateTime).Set(nameof(BusineService.State), bs.State);

    //            if (!string.IsNullOrEmpty(bs.Name))
    //            {
    //                update = update.Set(nameof(bs.Name), bs.Name);
    //            }

    //            //获取修改之前的数据
    //            BusineService ContentBefore = await this.GetAsync(p => p.ID == bs.ID);
    //            //修改数据
    //            await this.UpdateManyAsync(p => p.ID == bs.ID, update: update);
    //            //新增日志
    //            await olra.Add(new OperatingLog() { ContentAfter = bs, ContentBefore = ContentBefore, MallID = bs.MallID, OperatingID = bs.CreateID, OperatingName = bs.CreateName, OperatingTime = bs.UpdateTime, TableName = TableName, Type = Enum.LogType.Update });
    //        }
    //    }

    //    #endregion

    //    #region 新增

    //    /// <summary>
    //    /// 新增
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <returns></returns>
    //    public async System.Threading.Tasks.Task Add(BusineService bs)
    //    {
    //        await this.InsertAsync(bs);
    //        //新增日志
    //        await olra.Add(new OperatingLog() { ContentAfter = bs, MallID = bs.MallID, OperatingID = bs.CreateID, OperatingName = bs.CreateName, OperatingTime = bs.CreateTime, TableName = TableName, Type = Enum.LogType.Add });
    //    }

    //    #endregion

    //    #region 获取查询条件

    //    /// <summary>
    //    /// 获取查询条件
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <param name="createTimeBegin">创建时间[开始]</param>
    //    /// <param name="createTimeEnd">创建时间[结束]</param>
    //    private FilterDefinition<BusineService> GetSelectWhere(BusineService bs, DateTime createTimeBegin, DateTime createTimeEnd)
    //    {
    //        var filter = Filter.And(Filter.Eq(nameof(BusineService.State), bs.State));

    //        if (bs.CreateID > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(BusineService.CreateID), bs.CreateID));
    //        }

    //        if (!string.IsNullOrEmpty(bs.CreateName))
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(BusineService.CreateName), bs.CreateName));
    //        }

    //        if (createTimeBegin > DateTime.MinValue)
    //        {
    //            filter = Filter.And(filter, Filter.Lte(nameof(BusineService.CreateTime), createTimeBegin));
    //        }

    //        if (createTimeEnd > DateTime.MinValue && createTimeEnd > createTimeBegin)
    //        {
    //            filter = Filter.And(filter, Filter.Gte(nameof(BusineService.CreateTime), createTimeEnd));
    //        }

    //        if (!string.IsNullOrEmpty(bs.Name))
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(BusineService.Name), bs.Name));
    //        }

    //        //if (isCount)
    //        //{
    //        //    //查询当前条件下数据的数量
    //        //    Count = await this.CountAsync(filter: filter);
    //        //}

    //        //if (minID == 0)
    //        //{
    //        //    filter = Filter.And(filter, Filter.Gt(nameof(BusineService.ID), minID));
    //        //}
    //        //else if (minID > 0)
    //        //{
    //        //    filter = Filter.And(filter, Filter.Lt(nameof(BusineService.ID), minID));
    //        //}

    //        return filter;
    //    }

    //    #endregion
    //}
}
