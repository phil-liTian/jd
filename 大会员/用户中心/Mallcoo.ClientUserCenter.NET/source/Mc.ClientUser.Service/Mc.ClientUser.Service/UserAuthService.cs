using Mc.ClientUser.Cache;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.Areas.UserAuth;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public static class UserAuthService
    {
        #region 仓储
        //private static UserTokenRepo userTokenRepo = new UserTokenRepo();
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }

        #endregion

        private static UserTokenCache userTokenCache = UserTokenCache.Instance;

        /// <summary>
        /// 根据token查询用户信息
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public static async Task<UserInfoResponse> GetUserInfoByToken(string token, long projectType)
        {
            var res = new UserInfoResponse();
            if (string.IsNullOrWhiteSpace(token))
            {
                res.Code = CodeEnum.UserTokenError.GetValue();
                res.Message = CodeEnum.UserTokenError.GetDesc();
                return res;
            }
            else
            {
                //var authToken = await userTokenRepo.GetAsync(x => x.Token == token && x.ProjectType == projectType);

                var authToken = await UserTokenCache.Instance.GetAsync(token);
                if (authToken == null || authToken.IsTimeOut()
                    || (projectType > 0 && authToken.ProjectType > 0 && authToken.ProjectType != projectType))
                //只验证projectType正确的情况
                {
                    res.Code = CodeEnum.UserTokenError.GetValue();
                    res.Message = CodeEnum.UserTokenError.GetDesc();
                    return res;
                }
                else
                {
                    var user = await userRepo.GetAsync(authToken.UID);
                    UserInfo userinfo = new UserInfo();
                    userinfo.ID = user.ID;
                    //userinfo.Name = user.Name;
                    userinfo.NickName = user.NickName;
                    //userinfo.IDNum = user.IDNum;
                    //userinfo.Address = user.Address;
                    userinfo.Avatar = user.Avatar;
                    //userinfo.Birthday = user.Birthday;
                    //userinfo.Gender = user.Gender;
                    userinfo.MallcooNo = user.MallcooNo;
                    userinfo.Mobile = user.Mobile;
                    var mallcard = await mallcardRepo.GetAsync(t => t.UID == user.ID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
                    if (mallcard != null)
                    {
                        userinfo.CardTypeID = mallcard.CardTypeID;
                        userinfo.CardNo = mallcard.CardNo;
                    }

                    res.Data = userinfo;
                    return res;
                }
            }
        }

        ///// <summary>
        ///// 根据token查询用户ID
        ///// </summary>
        ///// <param name="requestModel"></param>
        ///// <returns></returns>
        //public static async Task<ResponseModel<long>> GetUIDByToken(UserAuthRequest requestModel)
        //{
        //    return await GetUIDByToken(requestModel.Header.Token, requestModel.ProjectType);
        //}

        /// <summary>
        /// 根据token查询用户ID
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<long>> GetUIDByToken(string token, long projectType)
        {
            var res = new ResponseModel<long>();
            if (string.IsNullOrWhiteSpace(token))
            {
                res.Code = CodeEnum.UserTokenError.GetValue();
                res.Message = CodeEnum.UserTokenError.GetDesc();
                return res;
            }
            else
            {
                //var authToken = await userTokenRepo.GetAsync(x => x.Token == token && x.ProjectType == projectType);

                var authToken = await UserTokenCache.Instance.GetAsync(token);
                if (authToken == null || authToken.IsTimeOut()
                    || (projectType > 0 && authToken.ProjectType > 0 && authToken.ProjectType != projectType))
                //只验证projectType正确的情况
                {
                    res.Code = CodeEnum.UserTokenError.GetValue();
                    res.Message = CodeEnum.UserTokenError.GetDesc();
                    return res;
                }
                else
                {
                    res.Data = authToken.UID;
                    return res;
                }
            }
        }

        public static async Task<ResponseModel> LoginOut(string token)
        {
            ResponseModel res = new ResponseModel();
            if (string.IsNullOrEmpty(token))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
            }
            var s = await Mc.ClientUser.Business.UserBusniess.RemoveToken(token);
            if (!s)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "移除token失败";
            }
            return res;
        }

        /// <summary>
        /// 验证Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckTokenResponse> CheckToken(CheckTokenRequest request)
        {
            var res = new CheckTokenResponse();
            res.Data = new CheckTokenCModel();
            if (request == null || string.IsNullOrWhiteSpace(request.Token))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var _temp = request.Token.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (_temp.Length > 0)
            {
                request.Token = _temp[0];
            }

            var authToken = await UserTokenCache.Instance.GetAsync(request.Token);
            if (authToken != null && !authToken.IsTimeOut() && !string.IsNullOrWhiteSpace(authToken.Token))
            {
                res.Data.IsValid = true;
            }

            return res;
        }

        /// <summary>
        /// 验证Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckTokenResponse> CheckTokenV2(CheckTokenV2Request request)
        {
            var res = new CheckTokenResponse();
            res.Data = new CheckTokenCModel();
            if (request == null || string.IsNullOrWhiteSpace(request.Token) || string.IsNullOrWhiteSpace(request.RefID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var _temp = request.Token.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (_temp.Length > 0)
            {
                request.Token = _temp[0];
            }

            var authToken = await UserTokenCache.Instance.GetAsync(request.Token);
            if (authToken != null && !authToken.IsTimeOut() && !string.IsNullOrWhiteSpace(authToken.Token))
            {
                //校验token与外部编号的关系
                var user = await userRepo.GetAsync(u=>u.ID== authToken.UID && u.Status!=Status.Deleted);
                if (user == null) {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }

                var mallobj = await mallRepo.GetAsync(g => g.ID == request.MallID && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
                if (mallobj == null)
                {
                    res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                    res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                    return res;
                }

                //激活会员池会员属性
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && 
                (t.BusinessType == BusinessType.MemberPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    res.Code = CodeEnum.ConfigIsError.GetValue();
                    res.Message = CodeEnum.ConfigIsError.GetDesc();
                    return res;
                }

                List<long> listMallID = userBusinessPool.IDList;

                var mallcardExsit = await mallcardRepo.ExistsAsync(t => listMallID.Contains(t.MallID) && t.RefID == request.RefID && t.UID == authToken.UID && t.Status == Status.Normal && t.IsBindUser == true);

                if (mallcardExsit)
                {
                    res.Data.IsValid = true;
                }
            }

            return res;
        }
    }
}
