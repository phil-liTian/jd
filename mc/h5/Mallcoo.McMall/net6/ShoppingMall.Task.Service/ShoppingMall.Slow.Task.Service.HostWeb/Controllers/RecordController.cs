using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Slow.Task.Service.HostWeb.Filter;
using ShoppingMall.Task.OrderService.Record;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    [Route("Record")]
    public class RecordController : BaseController
    {
        /// <summary>
        /// 浏览数据消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("BrowseRecordMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse BrowseRecordMQ()
        {
            var result = new JobResponse();
            try
            {
                BrowseRecordService.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 分享数据消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("ShareRecordMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse ShareRecordMQ()
        {
            var result = new JobResponse();
            try
            {
                ShareRecordService.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
