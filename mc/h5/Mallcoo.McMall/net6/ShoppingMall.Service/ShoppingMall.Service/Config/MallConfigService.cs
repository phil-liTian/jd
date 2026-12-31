using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Config;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Web.Util;
using System;

namespace ShoppingMall.Service.Config
{
    public class MallConfigService
    {
        #region GetInstance
        private static Lazy<MallConfigService> _lazy = new Lazy<MallConfigService>(() => { return new MallConfigService(); });
        public static MallConfigService GetInstance
        {
            get { return _lazy.Value; }
        }
        private MallConfigService() { }

        #endregion

        #region 仓储
        /// <summary>
        /// 商场配置
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();
        #endregion

        /// <summary>
        /// 获取商场基本配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<MallConfigModel> GetConfig(MallConfigRequest request) {
            var result = new ResponseModel<MallConfigModel>();
            if (request.MallID < 1000) {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var mallconfig = mallConfigRep.GetByMallID(request.MallID) ?? new MallConfig();
            result.Data = ModelConverter.ConvertObject<MallConfig, MallConfigModel>(mallconfig);
            return result;
        }
    }
}
