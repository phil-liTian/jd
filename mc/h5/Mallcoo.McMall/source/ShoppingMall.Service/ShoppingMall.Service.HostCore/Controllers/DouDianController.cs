using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.DouDian;
using ShoppingMall.Service.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 抖店Controller
    /// </summary>
    [RoutePrefix("DouDian")]
    public class DouDianController : BaseApiController
    {
        /// <summary>
        /// 获取待处理的订单数据解密任务接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDecryptTaskWait")]
        public ResponseModel<GetDecryptTaskWaitModel> GetDecryptTaskWait()
        {
            return DouDianOrderService.GetInstance.GetDecryptTaskWait();
        }

        /// <summary>
        /// 待处理的订单数据解密任务执行结束接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DecryptTaskFinish")]
        public ResponseModel DecryptTaskFinish(DecryptTaskFinishRequest request)
        {
            return DouDianOrderService.GetInstance.DecryptTaskFinish(request);
        }
    }
}