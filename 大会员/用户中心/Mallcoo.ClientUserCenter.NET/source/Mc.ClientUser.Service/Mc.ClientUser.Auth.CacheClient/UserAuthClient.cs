using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.Auth.CacheClient
{
    /// <summary>
    /// 
    /// </summary>
    public class UserAuthClient
    {
        /// <summary>
        /// 根据token查询用户ID
        /// </summary>
        /// <param name="token"></param>
        /// <param name="projectType"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<long, int>> GetUIDByTokenAsync(string token, long? projectType = null)
        {
            var res = new ResponseModel<long, int>();
            if (string.IsNullOrWhiteSpace(token))
            {
                res.Code = CodeEnum.UserTokenError.GetValue();
                res.Message = CodeEnum.UserTokenError.GetDesc();
                return res;
            }
            else
            {
                var authToken = await UserTokenCache.Instance.GetAsync(token);
                if (authToken == null 
                    || authToken.IsTimeOut() 
                    || (projectType.HasValue && projectType.Value > 0 && authToken.ProjectType > 0 ? authToken.ProjectType != projectType : false))
                {
                    res.Code = CodeEnum.UserTokenError.GetValue();
                    res.Message = CodeEnum.UserTokenError.GetDesc();
                    return res;
                }
                else
                {
                    res.Code = CodeEnum.Success.GetValue();
                    res.Data = authToken.UID;
                    return res;
                }
            }
        }

        /// <summary>
        /// 根据token查询用户ID
        /// </summary>
        /// <param name="token"></param>
        /// <param name="projectType"></param>
        /// <returns></returns>
        public static ResponseModel<long, int> GetUIDByToken(string token, long? projectType = null)
        {
            var res = new ResponseModel<long, int>();
            if (string.IsNullOrWhiteSpace(token))
            {
                res.Code = CodeEnum.UserTokenError.GetValue();
                res.Message = CodeEnum.UserTokenError.GetDesc();
                return res;
            }
            else
            {
                var authToken = UserTokenCache.Instance.Get(token);
                if (authToken == null
                    || authToken.IsTimeOut()
                    || (projectType.HasValue && projectType.Value > 0 && authToken.ProjectType > 0 ? authToken.ProjectType != projectType : false))
                {
                    res.Code = CodeEnum.UserTokenError.GetValue();
                    res.Message = CodeEnum.UserTokenError.GetDesc();
                    return res;
                }
                else
                {
                    res.Code = CodeEnum.Success.GetValue();
                    res.Data = authToken.UID;
                    return res;
                }
            }
        }

        ///// <summary>
        ///// 根据token查询用户ID
        ///// </summary>
        ///// <param name="token"></param>
        ///// <returns></returns>
        //public static async Task<ResponseModel<long, int>> GetUIDByToken(string token)
        //{
        //    var res = new ResponseModel<long, int>();
        //    if (string.IsNullOrWhiteSpace(token))
        //    {
        //        res.Code = CodeEnum.UserTokenError.GetValue();
        //        res.Message = CodeEnum.UserTokenError.GetDesc();
        //        return res;
        //    }
        //    else
        //    {
        //        var authToken = await userTokenCache.GetAsync(token);
        //        if (authToken == null || authToken.IsTimeOut())
        //        {
        //            res.Code = CodeEnum.UserTokenError.GetValue();
        //            res.Message = CodeEnum.UserTokenError.GetDesc();
        //            return res;
        //        }
        //        else
        //        {
        //            res.Code = CodeEnum.Success.GetValue();
        //            res.Data = authToken.UID;
        //            return res;
        //        }
        //    }
        //}
    }
}
