using Mc.Coupon.Weixin.Task.Service.CardVocherRule;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb.Controllers
{
    /// <summary>
    /// 券模板
    /// </summary>
    [RoutePrefix("Rule")]
    public class RuleController : BaseApiController
    {
        private static CardVocherRuleService ruleService => new CardVocherRuleService();

        /// <summary>
        /// 全量同步券模板数据
        /// </summary>
        /// <returns></returns>
        [Route("StockFullSync")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> StockFullSync()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ruleService.StockFullSyncLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 全量同步核销商户数据
        /// </summary>
        /// <returns></returns>
        [Route("ShopFullSync")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> ShopFullSync()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await ruleService.ShopFullSyncLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 创建券批次明细的下载任务
        /// </summary>
        /// <returns></returns>
        [Route("CreateDownloadTask")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> CreateDownloadTask()
        {
            await ruleService.CreateDownloadTaskLock();

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 券模板过期生成退单任务
        /// </summary>
        /// <returns></returns>
        [Route("Overdue")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> Overdue()
        {
            await ruleService.OverdueLock();

            return JobResponse.Ok(null, "触发完成");
        }




        /// <summary>
        /// 更新最近在微信新建的券
        /// </summary>
        /// <returns></returns>
        [Route("AsyncStockByRecently")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> AsyncStockByRecently()
        {
            await ruleService.AsyncStockByRecently();

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 更新指定商场的所有未停止的券模板
        /// </summary>
        /// <returns></returns>
        [Route("AsyncStockByMall")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> AsyncStockByMall()
        {
            await ruleService.AsyncStockByMall();

            return JobResponse.Ok(null, "触发完成");
        }
    }
}