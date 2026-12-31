using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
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
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="shopId">shopId</param>
        /// <returns></returns>
        public ResponseModel<MallConfigSModel> GetByMallID(long mid, long? sid = null)
        {
            ResponseModel<MallConfigSModel> response = new ServiceModel.ResponseModel<MallConfigSModel>();
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            response.Data = ModelConverter.ConvertObject<MallConfig, MallConfigSModel>(mallConfig);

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
        public ResponseModel<List<GetMallCardConfigModel>> GetMallCardConfig(long mallId) {
            var result = new ResponseModel<List<GetMallCardConfigModel>>();
            var res = MallBusiness.GetInstance.GetMallCardConfig(mallId);
            if (res.Code != Code.CodeEnum.Success) {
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
        public ResponseModel<GetShareConfigDto> GetShareConfig(long mallId) {
            var result = new ResponseModel<GetShareConfigDto>();
            var res=MallBusiness.GetInstance.GetShareConfig(mallId);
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
