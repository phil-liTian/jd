using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 用户信息相关
    /// </summary>
    public class ShoppingUserService
    {
        #region GetInstance

        private static Lazy<ShoppingUserService> _instance = new Lazy<ShoppingUserService>(() => new ShoppingUserService());
        public static ShoppingUserService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ShoppingUserService() { }

        #endregion

        #region init

        /// <summary>
        /// 电商用户信息
        /// </summary>
        private ShoppingUserRepository shoppingUserRep => RepositoryContainer.Resolve<ShoppingUserRepository>();

        #endregion

        /// <summary>
        /// 保存用户生日
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel SaveBrithday(SaveUserBirthdayRequest request, long uid)
        {
            var result = new ResponseModel();
            if (request.MallID <= 1000 || string.IsNullOrWhiteSpace(request.Birthday))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            bool isTime= DateTime.TryParse(request.Birthday, out DateTime birthday);
            if(!isTime)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var entity = shoppingUserRep.Get(x => x.MallID == request.MallID && x.UID == uid);
            if (entity != null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "已修改，不可重复修改";
                return result;
            }

            entity = new Entity.Custom.ShoppingUser(request.MallID, uid);
            entity.Birthday = birthday;

            try
            {
                bool isOk = UserInfoBusiness.GetInstance.UpdateBirthday(request.MallID, uid, birthday);
                if (!isOk)
                {
                    result.Code = Code.CodeEnum.Error;
                    result.Message = "更新失败";
                    return result;
                }
                shoppingUserRep.Insert(entity);
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = $"更新失败:{ex.Message}";
            }
            return result;
        }


        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetShoppingUserModel> GetUserInfo(long mallId,long uid) {
            var result = new ResponseModel<GetShoppingUserModel>();
            var entity = shoppingUserRep.Get(x => x.MallID == mallId && x.UID == uid);
            result.Data = new GetShoppingUserModel();
            result.Data.Birthday = entity?.Birthday??null;

            return result;
        }

        /// <summary>
        /// 分销用户身份校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CheckDrpUser(CheckDrpUserRequest request, long uid)
        {
            var result = new ResponseModel();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.DistributCode)) {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
           long drpUid = await YODBusiness.GetInstance.GetDrpUserIDByCode(request.MallID, request.DistributCode);
            if (drpUid != uid) {
                result.Code = Code.CodeEnum.ConfigOrDataError;
                result.Message = "用户不一致";
                return result;
            }

            return result;
        }


    }
}
