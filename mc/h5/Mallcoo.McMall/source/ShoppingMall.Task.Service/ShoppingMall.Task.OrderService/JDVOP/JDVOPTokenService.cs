using Jd.Api.Response;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP
{
    /// <summary>
    /// jd vop token service
    /// </summary>
    public class JDVOPTokenService
    {
        #region GetInstance
        private static Lazy<JDVOPTokenService> _instance = new Lazy<JDVOPTokenService>(() => new JDVOPTokenService());
        public static JDVOPTokenService GetInstance => _instance.Value;
        #endregion


        /// <summary>
        /// 第三方账户配置
        /// </summary>
        private ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();


        /// <summary>
        /// 根据code获取token，非hangfire，手动调用
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public JobResponse<string> GetToken(string code)
        {
            AccessTokenModel tokenModel = JDVOPService.GetInstance.GetToken(code);
            if (!tokenModel.IsSuccess)
            {
                return JobResponse.Bad(null, tokenModel.Msg);
            }

            ThirdSecretKey tsKey = new ThirdSecretKey()
            {
                Access_Token = tokenModel.Access_token,
                Refresh_Token = tokenModel.Refresh_token,
                Expire_Time = DateTime.Now.AddSeconds(tokenModel.Expires_in),
                ApiType = Enum.ThirdApiType.JDVOP,
                Remark = "获取token"
            };
            thirdSecretKeyRep.AddToken(tsKey);

            return JobResponse.Ok(null, $"获取完成，当前获取的token是：{tsKey.Access_Token}");
        }

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> RefreshToken()
        {
            ThirdSecretKey tsKey = thirdSecretKeyRep.GetByThird(Enum.ThirdApiType.JDVOP);
            if (tsKey == null)
            {
                return JobResponse.Bad(null, "未找到对应token配置数据");
            }
            if (tsKey.Expire_Time.Value.AddMinutes(-30) > DateTime.Now)
            {
                return JobResponse.Ok(null, $"当前离过期时间还早，无需刷新（过期时间：{tsKey.Expire_Time}）");
            }

            AccessTokenModel tokenModel = JDVOPService.GetInstance.Refresh_Token();
            if (!tokenModel.IsSuccess)
            {
                return JobResponse.Bad(null, tokenModel.Msg);
            }

            DateTime expireTime = DateTime.Now.AddSeconds(tokenModel.Expires_in);
            thirdSecretKeyRep.RefreshToken(tsKey.ID, tokenModel.Access_token, tokenModel.Refresh_token, expireTime, "刷新token");

            return JobResponse.Ok(null, "刷新完成");
        }
    }
}
