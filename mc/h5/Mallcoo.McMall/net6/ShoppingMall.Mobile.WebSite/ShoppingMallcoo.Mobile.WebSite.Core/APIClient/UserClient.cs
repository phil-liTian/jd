using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    /// <summary>
    /// 用户
    /// </summary>
    public static class UserClient
    {
        #region 省市区
        /// <summary>
        /// 获取省市区
        /// </summary>
        /// <param name="getProvince"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <returns></returns>
        public static ResponseModel<RegionResponse> GetRegionList(bool getProvince = false, int? provinceId = null, int? cityId = null, int? countyId = null)
        {
            var data = new Dictionary<string, string>() {
                {"getProvince",getProvince.ToString()},
                {"provinceId",provinceId.ToString()},
                {"cityId",cityId.ToString()},
                {"countyId",countyId.ToString()}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<RegionResponse>>(ClientAPIUrlConfig.User_RegionList, data);
        }
        #endregion

        #region 收货地址
        /// <summary>
        /// 获取收货地址列表
        /// </summary>
        /// <returns></returns>
        public static ResponseModel<UserAddressResponse> GetAddressList()
        {
            var data = new Dictionary<string, string>() { };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<UserAddressResponse>>(ClientAPIUrlConfig.User_UserAddressList, data);
        }

        /// <summary>
        /// 添加收货地址
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static ResponseModel AddressEdit(long id, string userName, string mobile, string zipcode, int provinceId, int cityId,
            int districtId, string address, bool isFrequent)
        {
            Dictionary<string, string> data = new Dictionary<string, string>() {
                {"id",id.ToString()},
                {"userName",userName.ToString()},
                {"mobile",mobile.ToString()},
                {"zipcode",zipcode.ToString()},
                {"provinceId",provinceId.ToString()},
                {"cityId",cityId.ToString()},
                {"districtId",districtId.ToString()},
                {"address",address.ToString()},
                {"isFrequent",isFrequent.ToString()}
            };

            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel>(ClientAPIUrlConfig.User_UserAddressAdd, data);
        }

        public static ResponseModel AddressUpdate(long id, string userName, string mobile, string zipcode, int? provinceId,
            int? cityId, int? countyId, string address, bool? isFrequent)
        {
            Dictionary<string, string> data = new Dictionary<string, string>() {
                {"id",id.ToString()},
                {"userName", string.IsNullOrWhiteSpace(userName) ? userName.ToString():""},
                {"mobile", string.IsNullOrWhiteSpace(mobile)? mobile.ToString():""},
                {"zipcode",string.IsNullOrWhiteSpace(zipcode)? zipcode.ToString():""},
                {"provinceId",provinceId.HasValue? provinceId.Value.ToString():"0"},
                {"cityId",cityId.HasValue? cityId.Value.ToString():"0"},
                {"countyId",countyId.HasValue? countyId.Value.ToString():"0"},
                {"address",string.IsNullOrWhiteSpace(address)? address.ToString():""},
                {"isFrequent",isFrequent.HasValue? isFrequent.ToString():"false"}
            };

            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel>(ClientAPIUrlConfig.User_UserAddressUpdate, data);
        }
        #endregion

        #region 发票
        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <returns></returns>
        public static ResponseModel<InvoiceForOrderConfirmResponse> Invoice()
        {
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<InvoiceForOrderConfirmResponse>>(ClientAPIUrlConfig.User_GetInvoice);
        }
        #endregion

        #region 会员相关操作

        /// <summary>
        /// 开通/绑定会员卡
        /// </summary>
        /// <param name="mobile"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public static ResponseModel<bool> PostMallCard(string mobile, string refID)
        {
            Dictionary<string, string> data = new Dictionary<string, string>()
            {
                { "mobile",mobile},
                { "refID",refID}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<bool>>(ClientAPIUrlConfig.Url_PostMallCard, data);
        }

        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="sourceMallID">来源商场MallID</param>
        /// <returns></returns>
        public static ResponseModel<MallCardSModel> GetMallCard(long? sourceMallID = null)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            if (sourceMallID.HasValue)
            {
                data.Add("sourceMallID", sourceMallID.Value.ToString());
            }
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<MallCardSModel>>(ClientAPIUrlConfig.Url_GetMallCard, data);
        }

        /// <summary>
        /// 获取默认的第一张第三方会员卡样编号
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static ResponseModel<string> GetUserCardCode(string mobile)
        {
            Dictionary<string, string> data = new Dictionary<string, string>() {
                { "mobile",mobile}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<string>>(ClientAPIUrlConfig.Url_GetUserCardCode, data);
        }

        #endregion

        #region 清关信息
        ///// <summary>
        ///// 获取清关信息
        ///// </summary>
        ///// <returns></returns>
        //public static ResponseModel<CustomClearanceInfoSModel> GetCustomClearanceInfoByUid()
        //{
        //    var data = new Dictionary<string, string>() { };
        //    return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<CustomClearanceInfoSModel>>(ClientAPIUrlConfig.Url_GetCustomClearanceInfoByUid, data);
        //}
        #endregion
    }
}
