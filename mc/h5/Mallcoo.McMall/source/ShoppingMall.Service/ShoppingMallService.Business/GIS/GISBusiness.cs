using ShoppingMall.ContractModel.GIS;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
using ShoppingMall.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.GIS
{
    public class GISBusiness
    {
        #region GetInstance

        private static Lazy<GISBusiness> _instance = new Lazy<GISBusiness>(() => new GISBusiness());
        public static GISBusiness GetInstance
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
        public ResponseModel<GetLocatDto> GetLocat(string lat, string ing) {
            var result = new ResponseModel<GetLocatDto>();
            try
            {
                var res = GISService.GetInstance.InvokeLocat(lat, ing);
                if (res.status != 0 || res.result.ad_info == null) {
                    result.Code = -1;
                    result.Message = "第三方接口错误";
                    return result;
                }
                result.Data = new GetLocatDto();
                result.Data.Nation = res.result.ad_info.nation;
                result.Data.NationCode = res.result.ad_info.nation_code;
                result.Data.AdCode = res.result.ad_info.adcode;
                result.Data.City_Code = res.result.ad_info.city_code;
                result.Data.Name = res.result.ad_info.name;
                result.Data.Province = res.result.ad_info.province;
                result.Data.City = res.result.ad_info.city;
                result.Data.District = res.result.ad_info.district;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
