using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request;
using ShoppingMall.Code;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    ///出库单相关
    /// </summary>
    public class CustomDeliveryService
    {
        #region GetInstance

        private static Lazy<CustomDeliveryService> _instance = new Lazy<CustomDeliveryService>(() => new CustomDeliveryService());
        public static CustomDeliveryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CustomDeliveryService() { }


        #endregion

        /// <summary>
        /// 出库单取消
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel DeliveryCancel(CellarDeliveryCancelRequest request, long uid)
        {
            var res = new ResponseModel();
            if (request.MallID <= 0 || request.DeliveryID <= 0 || request.CellarID <= 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                res.Code = Code.CodeEnum.UserTokenError;
                res.Message = "用户未登录或身份失效";
                return res;
            }

            return CustomDeliveryBusiness.GetInstance.DeliveryCancel(request, user);
        }


        /// <summary>
        /// 更新寄送单定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel UpdateCustomize(UpdateCustomizForDeliveryRequest request, long userID)
        {
            ResponseModel checkResponse = CheckRequest(request, userID);
            if (checkResponse.Code != Code.CodeEnum.Success)
            {
                return checkResponse;
            }
            var user = UserBusiness.GetInstance.GetByUID(userID, request.MallID);
            //防止被h5调用后，出现身份异常的情况
            if (user == null)
            {
                return ResponseModel.Error(Code.CodeEnum.UserTokenError, "用户未登录或身份失效");
            }
            return CustomDeliveryBusiness.GetInstance.UpdateCustomize(request, user);
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private ResponseModel CheckRequest(UpdateCustomizForDeliveryRequest request, long userID)
        {
            if (request == null || request.DeliveryID <= 0 || request.MallID <= 0)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError,"参数错误");
            }
            if (request.WineLabelID <= 0 || request.WineLabelBackID <= 0)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "酒标或背景信息不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.WishContent) || string.IsNullOrWhiteSpace(request.WishTitle))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "私定人姓名或寄语内容不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.WTFont) || string.IsNullOrWhiteSpace(request.WCFont) || string.IsNullOrWhiteSpace(request.WCFontSize))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "字体或字体大小不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "私定人姓名或寄语内容合成图不能为空");
            }

            return new ResponseModel();
        }

        /// <summary>
        /// 获取寄送预览信息接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel<GetDeliveryPreDataModel> GetDeliveryPreData(GetDeliveryPreDataRequest request, long uid)
        {
            var res = new ResponseModel<GetDeliveryPreDataModel>();
            if (request.MallID <= 0 || request.DeliveryID <= 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            //防止被h5调用后，出现身份异常的情况
            if (user == null)
            {
                res.Code = Code.CodeEnum.UserTokenError;
                res.Message = "用户未登录或身份失效";
                return res;
            }
            res= CustomDeliveryBusiness.GetInstance.GetDeliveryPreData(request, uid);
            GetPreDataService.GetInstance.SaveCookie(res.Data);
            return res;
        }


        /// <summary>
        /// 更新物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel UpdateReceiveAddress(UpdateDeliveryAddressRequest request, long userID)
        {
            if (request == null || request.MallID <= 0 || request.DeliveryID <= 0 || request.UserAddressID <= 0)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }
            var user = UserBusiness.GetInstance.GetByUID(userID, request.MallID);
            if (user == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.UserTokenError, Message = "登录失效" };
            }
            return CustomDeliveryBusiness.GetInstance.UpdateReceiveAddress(request, userID, user.NickName);
        }
    }
}
