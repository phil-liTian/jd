//using Mc.CardVoucher.Entity;
//using Mc.CardVoucher.Repository.Mongo;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 撤销核销仓储
    /// </summary>
    //public class VerCancelRecordRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<VerCancelRecord, string>
    //{
    //    #region 查询列表
    //    /// <summary>
    //    /// 撤销核销列表
    //    /// </summary>
    //    /// <param name="mallId">商场ID</param>
    //    /// <param name="name">券名称</param>
    //    /// <param name="vcode">券编号</param>
    //    /// <param name="userPhone">手机号</param>
    //    /// <param name="nickName">昵称</param>
    //    /// <param name="operatorName">操作人帐号</param>
    //    /// <param name="startTime">撤销核销开始时间</param>
    //    /// <param name="endTime">撤销核销结束时间</param>
    //    /// <param name="pageIndex">第几页</param>
    //    /// <param name="pageSize">每页数据</param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<VerCancelRecord>,long>> GetList_Async(long mallId,string name,string vcode,string userPhone,string nickName,string operatorName,DateTime? startTime,DateTime? endTime,int pageIndex=1,int pageSize=10)
    //    {
    //        var filter = Filter.Eq(nameof(VerCancelRecord.MallID),mallId);
    //        if (!string.IsNullOrEmpty(name))
    //        {
    //           filter=filter & Filter.Eq(nameof(VerCancelRecord.Name), name);
    //        }
    //        if (!string.IsNullOrEmpty(vcode))
    //        {
    //            filter = filter & Filter.Eq(nameof(VerCancelRecord.VCode), vcode);
    //        }
    //        if (!string.IsNullOrEmpty(userPhone))
    //        {
    //            filter = filter & Filter.Eq(nameof(VerCancelRecord.Mobile), userPhone);
    //        }
    //        if (!string.IsNullOrEmpty(nickName))
    //        {
    //            filter = filter & Filter.Eq(nameof(VerCancelRecord.NickName), nickName);
    //        }
    //        if (!string.IsNullOrEmpty(operatorName))
    //        {
    //            filter = filter & Filter.Eq(nameof(VerCancelRecord.OperatorName), operatorName);
    //        }
    //        if (startTime.HasValue)
    //        {
    //            filter = filter & Filter.Gte(nameof(VerCancelRecord.CreateTime), startTime.Value);
    //        }
    //        if (endTime.HasValue)
    //        {
    //            filter = filter & Filter.Lt(nameof(VerCancelRecord.CreateTime), endTime.Value.AddSeconds(1));
    //        }
    //        var count =await base.CountAsync(filter: filter);
    //        var _skip = (pageIndex - 1) * pageSize;
    //        var list = await base.GetListAsync(filter: filter, sort:Sort.Descending(nameof(VerCancelRecord.ID)), limit: pageSize, skip: _skip);

    //        return new Tuple<List<VerCancelRecord>, long>(item1: list, item2: count);
    //    }

    //    /// <summary>
    //    /// 根据商场ID与vcode查询数据
    //    /// </summary>
    //    /// <param name="mallId">商场ID</param>
    //    /// <param name="vcode">vcode</param>
    //    /// <returns></returns>
    //    public async Task<long> GetCountByMallIDAVCode(long mallId,string vcode)
    //    {
    //        var filter = Filter.Eq(nameof(VerCancelRecord.MallID), mallId) & Filter.Eq(nameof(VerCancelRecord.VCode),vcode);
    //        return await base.CountAsync(filter: filter);
    //    }


    //    #endregion 

    //}
}
