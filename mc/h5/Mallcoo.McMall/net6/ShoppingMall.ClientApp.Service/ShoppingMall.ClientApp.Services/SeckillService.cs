using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.HeYue.Request;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 秒杀
    /// </summary>
    public class SeckillService
    {

        /// <summary>
        /// 获取服务器时间
        /// </summary>
        /// <param name="activityDate">活动日期</param>
        public ResponseModel<DateTime> GetServerTime()
        {
            return new ResponseModel<DateTime>
            {
                Data = DateTime.Now
            };
        }

        /// <summary>
        /// 获取秒杀时段
        /// </summary>
        /// <param name="activityDate">活动日期</param>
        public ResponseModel<List<SeckillPeriod>> GetPeriodList(long mid, DateTime activityDate)
        {
            return SeckillBusiness.GetInstance.GetPeriodList(mid, activityDate);
        }

        /// <summary>
        /// 商城首页秒杀(获取所有活动的秒杀商品列表)
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="beginDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="period">秒杀时段</param>
        /// <returns></returns>
        public ResponseModel<List<SeckillItemSModel>, SeckillSettingModel> Index(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period = null, int skuCount = 3)
        {
            return SeckillBusiness.GetInstance.Index(mid, beginDate, endDate, period, skuCount);
        }

        /// <summary>
        /// 获取秒杀活动列表
        /// </summary>
        /// <param name="actSkuCount">每活动获取的sku数量</param>
        /// <returns>返回d2是活动总数</returns>
        public ResponseModel<List<SeckillModel>, long> GetList(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period = null, int actSkuCount = 3, int pi = 1, int ps = 10)
        {
            return SeckillBusiness.GetInstance.GetList(mid, beginDate, endDate, period, actSkuCount, pi, ps);
        }

        /// <summary>
        /// 获取指定活动的秒杀商品列表
        /// </summary>
        /// <param name="seckillID">秒杀活动id</param>
        public ResponseModel<SeckillModel, long> GetProductListBySeckillID(long mid, long seckillID, int pi = 1, int ps = 10)
        {
            return SeckillBusiness.GetInstance.GetProductListBySeckillID(mid, seckillID, pi, ps);
        }

        #region 秒杀二期

        /// <summary>
        /// 长有效期类型获取活动列表  获取所有上线的并且时间有效的活动 按照活动权重排序 
        /// 获取前6个
        /// </summary>
        /// <param name="mallId"></param>
        public SKActivitiesBModel GetIndex(long mallId, int ps = 6)
        {
            return SeckillBusiness.GetInstance.GetIndex(mallId, ps);
        }

        /// <summary>
        /// 获取单个活动的
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="seckillId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public SeckillBModel GetActiviy(long mallId, long seckillId, int pi = 1, int ps = 6) {
            return SeckillBusiness.GetInstance.GetActiviy(mallId, seckillId,pi,ps);
        }

        /// <summary>
        /// 活动列表页
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<SeckillBModel> GetActiviyList(long mallId, int pi = 1, int ps = 6) {
            return SeckillBusiness.GetInstance.GetActiviyList(mallId, pi, ps);
        }

        #endregion

        #region 和悦定制

        /// <summary>
        /// 获取商场所有活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<SKActivetyMv> GetIndex(GetHYSeckilIndexRequest request)
        {
            return SeckillBusiness.GetInstance.GetIndex(request.MallID, request.ShopID, request.Classify);
        }


        /// <summary>
        /// 获取秒杀活动商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<SeckillProductInfo>> GetHYSeckillProduct(GetHYSeckillProductRequest request)
        {
            if (request.MallID <= 0) {
                return ResponseModel<List<SeckillProductInfo>>.Error(Code.CodeEnum.ParameterError, "参数错误，商场ID不能为0");
            }
            if (request.Page <= 0) {
                request.Page = 1;
            }
            if (request.Size <= 0) {
                request.Size = 10;
            }
            if (request.Type != 1 && request.Type != 2) {
                return ResponseModel<List<SeckillProductInfo>>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            return SeckillBusiness.GetInstance.GetHYSeckillProduct(request);
        }

        #endregion

    }
}
