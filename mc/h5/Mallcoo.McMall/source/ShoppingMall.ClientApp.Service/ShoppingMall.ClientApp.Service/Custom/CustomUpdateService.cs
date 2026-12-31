using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 定制信息修改Service
    /// </summary>
    public class CustomUpdateService
    {
        #region GetInstance
        private static Lazy<CustomUpdateService> lazy = new Lazy<CustomUpdateService>(() => { return new CustomUpdateService(); });
        private CustomUpdateService() { }
        public static CustomUpdateService GetInstance => lazy.Value;
        #endregion

        #region 修改订单物流信息
        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel UpdateReceiveAddress(UpdateReceiveAddressRequest request, long userID)
        {
            var user = UserBusiness.GetInstance.GetByUID(userID, request.MallID);
            if (user == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.UserTokenError, Message = "登录失效" };
            }
            return CustomUpdateBusiness.GetInstance.UpdateReceiveAddress(request, userID, user.NickName);
        }
        #endregion


        #region 获取指定订单的定制信息
        /// <summary>
        /// 获取指定订单的定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel<GetCustomizeInfoModel> GetCustomizeInfo(GetCustomizeInfoRequest request, long userID)
        {
            GetArgumentsModel redis_model = null;
            if (!string.IsNullOrWhiteSpace(request.UniqueCode))
            {
                redis_model = CustomService.GetInstance.GetArguments(request.UniqueCode).Data;
            }

            var result = CustomUpdateBusiness.GetInstance.GetCustomizeInfo(request, userID, redis_model);
            GetPreDataService.GetInstance.SaveCookie(result.Data);
            return result;
        }
        #endregion


        #region 修改定制信息
        /// <summary>
        /// 修改定制信息
        /// </summary>
        /// <param name="request">接口入参对象</param>
        /// <param name="userID">当前用户ID</param>
        /// <returns></returns>
        public ResponseModel UpdateCustomizeInfo(UpdateCustomizeInfoRequest request, long userID)
        {
            var user = UserBusiness.GetInstance.GetByUID(userID, request.MallID);
            //防止被h5调用后，出现身份异常的情况
            if (user == null)
            {
                return ResponseModel.Error(Code.CodeEnum.UserTokenError, "用户未登录或身份失效");
            }
            return CustomUpdateBusiness.GetInstance.UpdateCustomizeInfo(request, userID, user.NickName);
        }
        #endregion
    }
}
