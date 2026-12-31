using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Enum;
using MongoDB.Repository;

namespace Mc.CardVoucher.MP.Service
{
    //#region 基础信息服务

    ///// <summary>
    ///// 基础信息服务
    ///// </summary>
    //public class BasicinfoService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 商务服务-异步仓储
    //    /// </summary>
    //    private BusineServiceRepositoryAsync bsRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<BusineServiceRepositoryAsync>(); }
    //    }

    //    #endregion

    //    #region 商务服务

    //    #region 新增商务服务

    //    /// <summary>
    //    /// 新增商务服务
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <returns></returns>
    //    public async Task<Result> AddBS(BusineService bs)
    //    {
    //        #region 传入数据验证

    //        if (string.IsNullOrEmpty(bs.Name))
    //        {
    //            return new Result() { Code = Enum.Code.BusineServiceNameNotEmpty, Message = Enum.Code.BusineServiceNameNotEmpty.Description() };
    //        }

    //        if (await bsRepAsync.IsBusineService(bs.Name, bs.MallID))
    //        {
    //            return new Result() { Code = Enum.Code.DataAlreadyExists, Message = Enum.Code.DataAlreadyExists.Description() };
    //        }

    //        #endregion

    //        //新增商务服务
    //        await bsRepAsync.Add(bs);

    //        return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
    //    }

    //    #endregion

    //    #region 分页查询商务服务

    //    /// <summary>
    //    /// 分页查询商务服务[测试使用]
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <param name="createTimeBegin">创建时间[开始]</param>
    //    /// <param name="createTimeEnd">创建时间[结束]</param>
    //    /// <param name="pageSize">数量</param>
    //    /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
    //    /// <returns></returns>
    //    public async Task<Result<List<BusineService>>> GetPageListBS(BusineService bs, DateTime createTimeBegin, DateTime createTimeEnd, int pageSize = 10, long minID = 0)
    //    {
    //        var data = await bsRepAsync.GetPageList(bs, createTimeBegin, createTimeEnd, pageSize, minID);
    //        return new Result<List<BusineService>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = data.Item1 };
    //    }

    //    /// <summary>
    //    /// 分页查询商务服务
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <param name="createTimeBegin">创建时间[开始]</param>
    //    /// <param name="createTimeEnd">创建时间[结束]</param>
    //    /// <param name="pageSize">数量</param>
    //    /// <param name="pageIndex">当前页最大ID(首页则填写0)</param>
    //    /// <returns></returns>
    //    public async Task<Result<List<BusineService>>> GetPageListBS(BusineService bs, DateTime createTimeBegin, DateTime createTimeEnd, int pageSize = 10, int pageIndex = 1)
    //    {
    //        var data = await bsRepAsync.GetPageList(bs, createTimeBegin, createTimeEnd, pageSize, pageIndex);
    //        return new Result<List<BusineService>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = data.Item1 };
    //    }

    //    /// <summary>
    //    /// 通过商场ID查询商场下的商务服务
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public Task<List<BusineService>> GetAll(long mallID)
    //    {
    //        return bsRepAsync.GetAll(mallID);
    //    }

    //    #endregion

    //    #region 修改商务服务

    //    /// <summary>
    //    /// 修改商务服务
    //    /// </summary>
    //    /// <param name="bs">商务服务实体</param>
    //    /// <returns></returns>
    //    public async Task<Result> UpdateBS(BusineService bs)
    //    {
    //        #region 传入数据验证

    //        if (string.IsNullOrEmpty(bs.Name))
    //        {
    //            return new Result() { Code = Enum.Code.BusineServiceNameNotEmpty, Message = Enum.Code.BusineServiceNameNotEmpty.Description() };
    //        }

    //        if (await bsRepAsync.IsBusineService(bs.Name, bs.MallID))
    //        {
    //            return new Result() { Code = Enum.Code.DataAlreadyExists, Message = Enum.Code.DataAlreadyExists.Description() };
    //        }

    //        #endregion

    //        await bsRepAsync.Modify(bs);

    //        return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
    //    }

    //    #endregion

    //    #region 修改商务服务状态

    //    /// <summary>
    //    /// 修改商务服务状态
    //    /// </summary>
    //    /// <param name="id">商务服务ID</param>
    //    /// <param name="state">商务服务状态</param>
    //    /// <param name="updateID">修改人ID</param>
    //    /// <param name="updateName">修改人姓名</param>
    //    /// <returns></returns>
    //    public async Task<Result> UpdateBSByState(long id, State state, long updateID, string updateName)
    //    {
    //        await bsRepAsync.Modify(new BusineService() { ID = id, State = state, UpdateID = updateID, UpdateName = updateName });

    //        return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
    //    }

    //    #endregion

    //    #endregion
    //}

    //#endregion
}
