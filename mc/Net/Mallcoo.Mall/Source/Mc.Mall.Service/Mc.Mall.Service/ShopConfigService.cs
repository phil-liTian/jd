using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 商户配置相关service
    /// </summary>
    public class ShopConfigService
    {
        #region GetInstance
        private static Lazy<ShopConfigService> _lazy = new Lazy<ShopConfigService>(() => { return new ShopConfigService(); });
        public static ShopConfigService GetInstance => _lazy.Value;
        private ShopConfigService() { }
        #endregion

        #region Init
        /// <summary>
        /// 商户配置 仓储
        /// </summary>
        private static ShopConfigRepo shopConfigRepo => MongoDB.Repository.RepositoryContainer.Resolve<ShopConfigRepo>();
        #endregion

        #region 批量获取商户对应的商户配置信息
        /// <summary>
        /// 批量获取商户对应的商户配置信息
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetShopConfigModel>>> GetShopConfigList(GetShopConfigRequest request)
        {
            ResponseModel<List<GetShopConfigModel>> response = new ResponseModel<List<GetShopConfigModel>>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ShopIDList == null || request.ShopIDList.Count == 0)
            {
                response.Code = (int)Mc.Mall.Code.CodeEnum.ParamsError;
                response.Message = Mc.Mall.Code.CodeEnum.ParamsError.GetDesc();
                return response;
            }
            #endregion

            List<ShopConfig> shopConfigList = await shopConfigRepo.GetListAsync(x => x.MallID == request.MallID && request.ShopIDList.Contains(x.ShopID));
            if (shopConfigList == null || shopConfigList.Count == 0)
            {
                response.Code = (int)Mc.Mall.Code.CodeEnum.DataIsNull;
                response.Message = Mc.Mall.Code.CodeEnum.DataIsNull.GetDesc();
                return response;
            }

            #region 结果集拼接
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<ShopConfig>, List<GetShopConfigModel>>(shopConfigList);
            #endregion

            return response;
        }
        #endregion
    }
}
