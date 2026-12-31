using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.Config;
using ShoppingMall.Task.Service.HostWeb.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 配置相关任务
    /// </summary>
    [Route("Config")]
    public class ConfigController : BaseController
    {
        /// <summary>
        /// 商场隐藏公共商品库商品C端展示
        /// </summary>
        /// <returns></returns>
        [HttpPost("HidePCLProduct")]
        [RedisLock(expireTime: 60)]
        public JobResponse HidePCLProduct() {
            MallHidePCLProductService.GetInstance.Job();
            return new JobResponse();
        }

        /// <summary>
        /// 积分兑换比例调整
        /// </summary>
        /// <returns></returns>
        [HttpPost("AdjustBonus")]
        [RedisLock(expireTime: 60)]
        public JobResponse AdjustBonus() {
            AdjustBonusRateTaskService.AdjustBonus();
            return new JobResponse();
        }

        ///// <summary>
        ///// 定时更新积分商城商户的商户信息任务
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("ShopInfoAutoUpdate")]
        //[RedisLock(expireTime: 60)]
        //public JobResponse<string> ShowShopListAutoUpdate() {

        //    return ShowShopListAutoUpdateService.GetInstance.AutoUpdate();
        //}

    }
}