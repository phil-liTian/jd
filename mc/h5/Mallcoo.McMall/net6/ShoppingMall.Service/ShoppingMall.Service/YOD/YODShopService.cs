using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMallService.Business.MallShop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.YOD
{
    /// <summary>
    /// 酉无忌分销app 商户相关
    /// </summary>
    public class YODShopService
    {
        #region GetInstance
        private static Lazy<YODShopService> _lazy = new Lazy<YODShopService>(() => { return new YODShopService(); });
        public static YODShopService GetInstance
        {
            get { return _lazy.Value; }
        }
        private YODShopService() { }

        #endregion

        /// <summary>
        /// 获取商场自营商户列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ResponseModel<List<YODGetShopListVO>> GetList(long mallID)
        {
            var result = new ResponseModel<List<YODGetShopListVO>>();
            var shopList = MallShopBusiness.GetInstance.GetMallShops(mallID);
            result.Data= shopList.Select(x => new YODGetShopListVO
            {
                ShopCode = x.ShopCode,
                ShopID = x.ShopID,
                ShopLogo = x.ShopLogo,
                ShopName = x.ShopName,
            }).ToList();
            return result;
        }
    }
}
