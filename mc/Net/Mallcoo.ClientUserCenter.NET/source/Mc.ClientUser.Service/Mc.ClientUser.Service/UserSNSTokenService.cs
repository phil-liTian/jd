
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mc.ClientUser.Business;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// SNS用户Token
    /// </summary>
    public class UserSNSTokenService
    {
        #region 仓储
        private static UserSNSTokenRepo userSNSTokenRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSTokenRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 用户SNSToken变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UserSNSTokenNotify(UserSNSTokenNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OpenID)
                || string.IsNullOrEmpty(request.APPID)
                || string.IsNullOrEmpty(request.AccessToken)
                || request.SNSType <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //解绑
            await userSNSTokenRepo.UpdateManyAsync(t => t.MallID == request.MallID
            && t.OpenID == request.OpenID
            && t.APPID == request.APPID
            && t.SNSType == request.SNSType
            && t.Status == Status.Normal,
                    UserSNSTokenRepo.Update.Set(t => t.Status, Status.Deleted)
                    .Set(t => t.UpdateTime, DateTime.Now));

            //绑定
            var userSNSToken = new UserSNSToken()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                OpenID = request.OpenID,
                APPID = request.APPID,
                AccessToken = request.AccessToken,
                AuthCode = request.AuthCode,
                SNSType = request.SNSType
            };

            await userSNSTokenRepo.InsertAsync(userSNSToken);
            return res;
        }

        /// <summary>
        /// 获取用户SNSToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserSNSTokenResponse> GetUserSNSToken(GetUserSNSTokenRequest request)
        {
            GetUserSNSTokenResponse res = new GetUserSNSTokenResponse();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.APPID)
                || string.IsNullOrEmpty(request.AuthCode)
                || request.SNSType <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userSNSToken = await userSNSTokenRepo.GetAsync(t => t.MallID == request.MallID
            && t.APPID == request.APPID
            && t.SNSType == request.SNSType
            && t.AuthCode == request.AuthCode
            && t.Status == Status.Normal);

            if (userSNSToken != null)
            {
                res.Data = ModelConverter.ConvertObject<UserSNSToken, UserSNSTokenCModel>(userSNSToken);
            }
            return res;
        }
    }
}
