using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMallService.Business;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using ShoppingMall.ContractModel.ShoppingService.UserInfo;
using ShoppingMall.Code;
using ShoppingMall.Web.Util;
using ShoppingMall.Entity;
using ShoppingMall.ContractModel.User;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 用户信息服务
    /// </summary>
    public class UserInfoService
    {
        #region GetInstance
        private static Lazy<UserInfoService> _lazy = new Lazy<UserInfoService>(() => { return new UserInfoService(); });
        public static UserInfoService GetInstance
        {
            get { return _lazy.Value; }
        }


        private UserInfoService() { }
        #endregion
        #region MyRegion
        /// <summary>
        /// 用户userno映射表
        /// </summary>
        public static UserNoRecordRepository userNoRecordRep => RepositoryContainer.Resolve<UserNoRecordRepository>();
        #endregion
        /// <summary>
        /// 根据ID获取一条用户收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<UserAddressResponse> GetOneByID(UserAddressGetOneByIDRequest request)
        {
            ResponseModel<UserAddressResponse> response = new ResponseModel<UserAddressResponse>();

            #region 基础参数校验
            if (request == null || request.UserAddressID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "参数异常";
                return response;
            }
            #endregion

            var userAddress = UserBusiness.GetInstance.GetOneByID(request.UserAddressID);
            if (userAddress == null)
            {
                response.Code = CodeEnum.DataIsNull.GetValue();
                response.Message = "数据为空";
                return response;
            }

            response.Data = ModelConverter.ConvertObject<UserAddress, UserAddressResponse>(userAddress);
            
            return response;
        }

        /// <summary>
        /// 根据UID获取用户收货地址列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<UserAddressListResponse> GetListByUID(UserAddressGetListByUIDRequest request)
        {
            ResponseModel<UserAddressListResponse> response = new ResponseModel<UserAddressListResponse>() { Data=new UserAddressListResponse()};

            #region 基础参数校验
            if (request == null || request.UID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "参数异常";
                return response;
            }
            #endregion
            var userAddressList = UserBusiness.GetInstance.GetListByUID(request.UID);
            if (userAddressList == null || userAddressList.Count<=0)
            {
                response.Code = CodeEnum.DataIsNull.GetValue();
                response.Message = "数据为空";
                return response;
            }

            response.Data.UserAddressList = ModelConverter.ConvertObject<List<UserAddress>, List<UserAddressResponse>>(userAddressList);
           
            return response;
        }

        /// <summary>
        /// 根据用户Code 获取uid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetUserIDByCodeModel> GetUserIDByCode(GetUserIDByCodeRequest request)
        {
            var res = new ResponseModel<GetUserIDByCodeModel>();
            var record= userNoRecordRep.Get(x => x.MallId == request.MallID && x.CustomNo == request.UserCode);
            res.Data = new GetUserIDByCodeModel();
            res.Data.UID = record?.UID ?? 0;
            return res;
        }

    }
}
