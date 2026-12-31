using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Config
{
    /// <summary>
    /// 商场商户
    /// </summary>
    public class MallShopService
    {
        #region GetInstance
        private static Lazy<MallShopService> _lazy = new Lazy<MallShopService>(() => { return new MallShopService(); });
        public static MallShopService GetInstance
        {
            get { return _lazy.Value; }
        }
        private MallShopService() { }

        #endregion

        #region 仓储

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<ShoppingMall.Service.Repository.Mongo.MallConfigRepository>();
        #endregion


        /// <summary>
        /// 获取商户列表（分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<ShopDto>> GetMallShopList(GetMallShopRequest request)
        {
            var result = new ResponseModel<List<ShopDto>>();
            if (request.MallID <= 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            bool includeCommon = mallConfigRep.IsUsePCLByMallID(request.MallID);
            var list= shopShowConfigRep.GetList(request.MallID, request.Name, includeCommon);
            result.Data = new List<ShopDto>();
            foreach (var item in list)
            {
                var dto= ModelConverter.ConvertObject<ShopShowConfig, ShopDto>(item);
                dto.Floors = item.FloorList;
                result.Data.Add(dto);
            }
            return result;
        }
    }
}
