using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 记录相关
    /// </summary>
    [RoutePrefix("Record")]
    public class RecordController : ApiController
    {
        /// <summary>
        /// 浏览数据消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("BrowseRecordMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse BrowseRecordMQ() {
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
        [HttpPost]
        [Route("ShareRecordMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse ShareRecordMQ() {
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
