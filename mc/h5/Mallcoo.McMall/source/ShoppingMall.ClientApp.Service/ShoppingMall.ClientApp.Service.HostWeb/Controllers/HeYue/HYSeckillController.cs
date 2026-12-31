using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel.HeYue.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using System.Security.Cryptography;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.HeYue
{
    /// <summary>
    /// 和悦秒杀定制
    /// </summary>
    [RoutePrefix("heyue/seckill")]
    public class HYSeckillController : BaseApiController
    {

        private SeckillService seckillService;
        public HYSeckillController()
        {
            seckillService = new SeckillService();
        }

        /// <summary>
        /// 获取商场秒杀活动名称列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get/index")]
        public ResponseModel<List<SKActivetyMv>> GetIndex(GetHYSeckilIndexRequest request)
        {
            return ResponseModel<List<SKActivetyMv>>.Success(seckillService.GetIndex(request));
        }

        /// <summary>
        /// 获取单个活动商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get/activity")]
        public ResponseModel<SeckillBModel> GetActiviy(GetHYActiviyRequest request) {
            return ResponseModel<SeckillBModel>.Success(seckillService.GetActiviy(request.MallID, request.SeckillID, request.Page, request.Size));
        }

        /// <summary>
        /// 获取秒杀活动商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get/products")]
        public ResponseModel<List<SeckillProductInfo>> GetHYSeckillProduct(GetHYSeckillProductRequest request) {
            return seckillService.GetHYSeckillProduct(request);
        }

    }
}
