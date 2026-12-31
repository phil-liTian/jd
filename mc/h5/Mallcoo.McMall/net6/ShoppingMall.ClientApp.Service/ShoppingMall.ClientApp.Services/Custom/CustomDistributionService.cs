using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Business;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 分销相关
    /// </summary>
    public class CustomDistributionService
    {
        #region GetInstance

        private static Lazy<CustomDistributionService> _instance = new Lazy<CustomDistributionService>(() => new CustomDistributionService());
        public static CustomDistributionService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        /// <summary>
        /// 分销客户绑定
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CustomerBind(CustomerBindRequest request, long uid)
        {
            var result = new ResponseModel();

            if (string.IsNullOrWhiteSpace(request.DistributCode) || request.MallID < 1000)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }

            await YODBusiness.GetInstance.CustomerBind(request.MallID, uid, request.DistributCode);

            return result;
        }

        /// <summary>
        /// 根据分享人ID 绑定用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel CustomerBindByUserCode(CustomerBindRequest request, long uid)
        {
            var result = new ResponseModel();

            if (string.IsNullOrWhiteSpace(request.DistributCode) || request.MallID < 1000)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var userID = UserInfoBusiness.GetInstance.GetUserNo(request.DistributCode);
            if (userID == 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误，分享码不存在";
                return result;
            }
            if (uid == userID)
            {
                result.Message = "不能自己绑定自己";
                return result;
            }
            YODBusiness.GetInstance.CustomerBind(request.MallID, uid, userID);

            return result;
        }

        /// <summary>
        /// 员工代下单 校验用户身份
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel> CheckStaffIdentity(CheckStaffIdentityRequest request, long uid)
        {
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.DistributOrderNo) || string.IsNullOrWhiteSpace(request.DistributCode))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            return await YODBusiness.GetInstance.CheckStaffIdentity(request.MallID, uid, request.DistributCode,request.DistributOrderNo);
        }

    }
}
