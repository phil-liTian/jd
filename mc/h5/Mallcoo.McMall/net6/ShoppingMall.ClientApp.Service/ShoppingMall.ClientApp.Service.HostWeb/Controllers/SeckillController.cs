using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    [Route("[controller]/[action]")]
    public class SeckillController : BaseApiController
    {
        private SeckillService seckillService;
        public SeckillController()
        {
            seckillService = new SeckillService();
        }

        /// <summary>
        /// 获取服务器时间
        /// </summary>
        /// <param name="activityDate">活动日期</param>
        [HttpPost]
        public ResponseModel<DateTime> GetServerTime()
        {
            return seckillService.GetServerTime();
        }

        /// <summary>
        /// 获取秒杀时段
        /// </summary>
        /// <param name="activityDate">活动日期</param>
        [HttpPost]
        public ResponseModel<List<SeckillPeriod>> GetPeriodList(long mid, DateTime activityDate)
        {
            return seckillService.GetPeriodList(mid, activityDate);
        }

        /// <summary>
        /// 商城首页秒杀(获取所有活动的秒杀商品列表)
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="beginDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="period">秒杀时段</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<SeckillItemSModel>, SeckillSettingModel> Index(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period = null, int skuCount = 3)
        {
            return seckillService.Index(mid, beginDate, endDate, period, skuCount);
        }

        /// <summary>
        /// 获取秒杀活动列表
        /// </summary>
        /// <param name="actSkuCount">每活动获取的sku数量</param>
        /// <returns>返回d2是活动总数</returns>
        [HttpPost]
        public ResponseModel<List<SeckillModel>, long> GetList(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period = null, int actSkuCount = 3, int pi = 1, int ps = 10)
        {
            return seckillService.GetList(mid, beginDate, endDate, period, actSkuCount, pi, ps);
        }

        /// <summary>
        /// 获取指定活动的秒杀商品列表
        /// </summary>
        /// <param name="seckillID">秒杀活动id</param>
        [HttpPost]
        public ResponseModel<SeckillModel, long> GetProductListBySeckillID(long mid, long seckillID, int pi = 1, int ps = 10)
        {
            return seckillService.GetProductListBySeckillID(mid, seckillID, pi, ps);
        }


        #region 秒杀二期
        /// <summary>
        /// C端首页
        /// 长有效期类型获取活动列表  获取所有上线的并且时间有效的活动 按照活动权重排序 
        /// 获取前6个
        /// </summary>
        [HttpPost]
        public ResponseModel<SKActivitiesBModel> GetIndex(long mid,int ps=6) {
            var result = new ResponseModel<SKActivitiesBModel>();
            result.Data= seckillService.GetIndex(mid,ps);
            return result;
        }

        /// <summary>
        /// 获取单个活动详情
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="seckillId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<SeckillBModel> GetActiviy(long mid, long seckillId, int pi = 1, int ps = 6)
        {
            var result = new ResponseModel<SeckillBModel>();
            result.Data = seckillService.GetActiviy(mid, seckillId, pi, ps);
            return result;
        }

        /// <summary>
        /// 活动列表页 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<SeckillBModel>> GetActiviyList(long mid, int pi = 1, int ps = 6)
        {
            var result = new ResponseModel<List<SeckillBModel>>();
            result.Data = seckillService.GetActiviyList(mid, pi, ps);
            return result;
        }

        #endregion
    }
}
