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
    ///// <summary>
    ///// 撤销核销业务
    ///// </summary>
    //public class VerCancelRecordService
    //{
    //    /// <summary>
    //    /// 撤销核销信息-异步仓储
    //    /// </summary>
    //    //private VerCancelRecordRepository vcrecordRepAsync
    //    //{
    //    //    get { return RepositoryContainer.Resolve<VerCancelRecordRepository>(); }
    //    //}

    //    #region 撤销核销列表数据
    //    ///// <summary>
    //    ///// 撤销核销列表
    //    ///// </summary>
    //    ///// <param name="mallId">商场ID</param>
    //    ///// <param name="name">券名称</param>
    //    ///// <param name="vcode">券编号</param>
    //    ///// <param name="userPhone">手机号</param>
    //    ///// <param name="nickName">昵称</param>
    //    ///// <param name="operatorName">操作人帐号</param>
    //    ///// <param name="startTime">撤销核销开始时间</param>
    //    ///// <param name="endTime">撤销核销结束时间</param>
    //    ///// <param name="pageIndex">第几页</param>
    //    ///// <param name="pageSize">每页数据</param>
    //    ///// <returns></returns>
    //    //public async Task<Tuple<List<VerCancelRecord>, long>> GetList_Async(long mallId, string name, string vcode, string userPhone, string nickName, string operatorName, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
    //    //{
    //    //    return await vcrecordRepAsync.GetList_Async(mallId: mallId, name: name, vcode: vcode, userPhone: userPhone, nickName: nickName, operatorName: operatorName, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
    //    //}
    //    #endregion

    //}
}
