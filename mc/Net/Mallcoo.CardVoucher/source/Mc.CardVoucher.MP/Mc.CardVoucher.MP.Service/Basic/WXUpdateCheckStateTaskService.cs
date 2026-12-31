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
    ///// 修改微信审核状态任务服务
    ///// </summary>
    //public class WXUpdateCheckStateTaskService
    //{
    //    #region 初始化

    //    private WXUpdateCheckStateTaskRepository wxucstRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<WXUpdateCheckStateTaskRepository>();
    //        }
    //    }

    //    #endregion

    //    #region 获取所有未完成的任务

    //    /// <summary>
    //    /// 获取所有未完成的任务
    //    /// </summary>
    //    /// <returns></returns>
    //    public Task<List<WXUpdateCheckStateTask>> GetNotCompletionTaskAll()
    //    {
    //        return wxucstRepAsync.GetNotCompletionTaskAll();
    //    } 

    //    #endregion

    //    #region 完成任务

    //    /// <summary>
    //    /// 完成任务
    //    /// </summary>
    //    /// <param name="wxCardID">微信CardID</param>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public Task CompletionTask(string wxCardID, long mallID)
    //    {
    //        return wxucstRepAsync.CompletionTask(wxCardID, mallID);
    //    } 

    //    #endregion
    //}
}
