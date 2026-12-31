using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.ProductTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商品相关
    /// </summary>
    [RoutePrefix("Product")]
    public class ProductController : ApiController
    {

        /// <summary>
        /// 自动开启销售时间商品扫描 调整任务数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("OnSaleTimeScan")]
        [RedisLock(expireTime: 60)]
        public JobResponse ProductOnSaleTimeScan()
        {
            var result = new JobResponse();
            try
            {
                ProductOnSaleTimeScanService.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 商品自动开售任务消息数据补全
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SaleRemindForData")]
        [RedisLock(expireTime: 60)]
        public JobResponse ProductSaleRemindForData()
        {
            var result = new JobResponse();
            try
            {
                ProductSaleRemindForDataService.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 商品开售提醒任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ProductSaleRemind")]
        [RedisLock(expireTime: 60)]
        public JobResponse ProductSaleRemind()
        {
            var result = new JobResponse();
            try
            {
                ProductSaleRemindService.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 库存退还任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Inventory/Return")]
        public JobResponse<string> InventoryReturn()
        {
            return InventoryReturnService.GetInstance.Job();

        }

        /// <summary>
        /// 商品相关消息提醒推送
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Notice")]
        [RedisLock(expireTime: 5)]
        public async Task<JobResponse> ProductNotice()
        {
            var result = new JobResponse();
            try
            {
                await ProductNoticeTaskService.GetInstance.Excute();
            }
            catch (Exception ex)
            {

                result.Code = -1;
                result.Message = ex.Message;

            }
            return result;
        }

        /// <summary>
        /// 每日销量统计（颐堤港）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Daily/SaleCount/Stats")]
        public JobResponse<string> ProductSaleCountJob()
        {
            try
            {
                return ProductSaleCountJobService.GetInstance.Job();
            }
            catch (Exception ex)
            {

                return JobResponse<string>.Bad(ex.Message);
            }

        }

        /// <summary>
        /// 统计每个商品的30天内的销量（颐堤港）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SaleCount/Stats/Job")]
        public JobResponse<string> StatsSaleCount()
        {
            try
            {
                return ProductSaleCountJobService.GetInstance.StatsSaleCount();
            }
            catch (Exception ex)
            {

                return JobResponse<string>.Bad(ex.Message);
            }

        }

        /// <summary>
        /// 统计每个商品的30天内的销量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaleCount/Stats")]
        public JobResponse<string> ProductSaleCountStats(JobRequestInt64 request)
        {
            try
            {
                return ProductSaleCountJobService.GetInstance.ProductSaleCountStats(request.MallID, request.Data);
            }
            catch (Exception ex)
            {

                return JobResponse<string>.Bad(ex.Message);
            }
        }

        /// <summary>
        /// 商品好评率统计
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Comment/Stats")]
        public JobResponse<string> StatsProductComment()
        {
            return ProductSaleCountJobService.GetInstance.StatsProductComment();
        }

        /// <summary>
        /// 新河商品信息同步任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("XinHe/Sync")]
        public JobResponse<string> XinHeProductSync() {
            return XinHeProdutcSyncService.GetInstance.Job();
        }


        /// <summary>
        /// 公共商品库商品批量调价任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Price/Sync")]

        public JobResponse<string> ProductPriceChangeTask()
        {
            return ProductPriceChangeTaskService.GetInstance.Job();
        }
    }
}
