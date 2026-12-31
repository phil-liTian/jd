using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.Custom
{

    [RoutePrefix("Stats")]
    public class CurveController : BaseController
    {

        /// <summary>
        /// 生成每日零售价实时任务
        /// </summary>
        /// <returns></returns>
        [Route("Create/SkuPriceTask")]
        public JobResponse SkuPriceRecordTask()
        {
            return CurveService.GetInstance.SkuPriceRecordTask();
        }

        /// <summary>
        /// 实时任务 获取Sku+批次 前一日的零售价
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Daily/SkuPrice")]
        public JobResponse StatsSkuPriceDaily(JobRequestInt64 request)
        {
            return CurveService.GetInstance.SetSkuPriceDaily(request.MallID, request.Data);
        }


        /// <summary>
        /// 商品sku+批次销量统计任务
        /// </summary>
        /// <returns></returns>
        [Route("Product/SaleQuantity")]
        public JobResponse StatsProductSale()
        {
            var res = new JobResponse();
            try
            {
                CurveService.GetInstance.StatsProductSale();
            }
            catch (Exception ex)
            {

                res.Code = -1;
                res.Message = ex.ToString();
            }
            return res;
        }
    }
}