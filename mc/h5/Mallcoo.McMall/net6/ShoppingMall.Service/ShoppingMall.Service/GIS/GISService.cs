using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.GIS;
using ShoppingMallService.Business.GIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.GIS
{
   public  class GISService
    {
        #region GetInstance

        private static Lazy<GISService> _instance = new Lazy<GISService>(() => new GISService());
        public static GISService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 根据经纬度获取 省市区信息
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="ing"></param>
        /// <returns></returns>
        public ResponseModel<GetLocatDto> GetLocat(string lat, string ing)
        {
            return GISBusiness.GetInstance.GetLocat(lat, ing);
        }
    }
}
