using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 商场基础配置
    /// </summary>
    public class MallConfigService
    {
        #region GetInstance

        private static Lazy<MallConfigService> _instance = new Lazy<MallConfigService>(() => new MallConfigService());
        public static MallConfigService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        /// <summary>
        /// 电商首页跳转地址
        /// </summary>
        private static string Shopping_Home_Url = System.Configuration.ConfigurationManager.AppSettings["Shopping_Home_Url"];

        private static Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));


        /// <summary>
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="shopId">shopId</param>
        /// <returns></returns>
        public ResponseModel<MallConfigSModel> GetByMallID(long mid, long? sid = null)
        {
            //从缓存中获取数据
            string cacheKey = $"MallConfigService_GetByMallID_{mid}_{sid}";
            bool getCache = memoryCache.Value.TryGetValue(cacheKey, out ResponseModel<MallConfigSModel> cacheResponse);
            if (getCache)
            {
                return cacheResponse;
            }


            ResponseModel<MallConfigSModel> response = new ServiceModel.ResponseModel<MallConfigSModel>();
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            response.Data = ModelConverter.ConvertObject<MallConfig, MallConfigSModel>(mallConfig);
            if (response.Data != null && string.IsNullOrWhiteSpace(response.Data.CartGuideLink)) {
                response.Data.CartGuideLink = string.Format(Shopping_Home_Url,mid);
            }
            if (sid.HasValue)
            {
                var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mid, sid.Value);
                if (shopBaseConfig != null)
                {
                    response.Data.OpenShopService = shopBaseConfig.OpenShopService;
                    response.Data.ServiceTel = shopBaseConfig.ServiceTel;
                    response.Data.ServicePhoto = shopBaseConfig.ServicePhoto;
                    response.Data.ServiceTitle = shopBaseConfig.ServiceTitle;
                }
            }

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(20, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, response, expireTime);

            return response;
        }

        #region 获取商场配置的自定义名称
        /// <summary>
        /// 获取商场配置的自定义名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public ResponseModel<string> GetMallCustomName(long mallID)
        {
            ResponseModel<string> response = new ResponseModel<string>();

            #region 基础参数校验
            if (mallID <= 0)
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #endregion

            MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByCache(mallID);
            if (mallConfig != null)
            {
                response.Data = mallConfig.MallCustomName;
            }

            return response;
        }
        #endregion


        /// <summary>
        /// 获取商场卡等级配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<List<GetMallCardConfigModel>> GetMallCardConfig(long mallId)
        {
            var result = new ResponseModel<List<GetMallCardConfigModel>>();
            var res = MallBusiness.GetInstance.GetMallCardConfig(mallId);
            if (res.Code != Code.CodeEnum.Success)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = res.Message;
            }
            result.Data = res.Data;
            return result;
        }

        /// <summary>
        /// 获取商场邀请好友分享配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<GetShareConfigDto> GetShareConfig(long mallId)
        {
            var result = new ResponseModel<GetShareConfigDto>();
            var res = MallBusiness.GetInstance.GetShareConfig(mallId);
            if (res.Code != Code.CodeEnum.Success)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = res.Message;
            }
            result.Data = res.Data;
            return result;
        }
    }
}
