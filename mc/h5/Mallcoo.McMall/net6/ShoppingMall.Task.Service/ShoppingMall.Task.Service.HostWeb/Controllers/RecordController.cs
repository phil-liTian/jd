using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.Record;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 记录相关
    /// </summary>
    [Route("Record")]
    public class RecordController :ControllerBase
    {
        ///// <summary>
        ///// 浏览数据消息推送
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("BrowseRecordMQ")]
        //[RedisLock(expireTime: 60)]
        //public JobResponse BrowseRecordMQ() {
        //    var result = new JobResponse();
        //    try
        //    {
        //        BrowseRecordService.Job();
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = -1;
        //        result.Message = ex.Message;
        //    }

        //    return result;
        //}

        ///// <summary>
        ///// 分享数据消息推送
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("ShareRecordMQ")]
        //[RedisLock(expireTime: 60)]
        //public JobResponse ShareRecordMQ() {
        //    var result = new JobResponse();
        //    try
        //    {
        //        ShareRecordService.Job();
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = -1;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}
    }
}
