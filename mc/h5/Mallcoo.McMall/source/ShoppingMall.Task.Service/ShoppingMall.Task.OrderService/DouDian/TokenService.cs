using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Impl;

namespace ShoppingMall.Task.OrderService.DouDian
{
    /// <summary>
    /// 抖店Token service
    /// </summary>
    public class TokenService
    {
        #region GetInstance
        private static Lazy<TokenService> lazy = new Lazy<TokenService>(() => { return new TokenService(); });
        public static TokenService GetInstance => lazy.Value;
        private TokenService() { }
        #endregion

        #region Init
        /// <summary>
        /// 抖音的抖店配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();

        /// <summary>
        /// 第三方接口 秘钥 仓储
        /// </summary>
        private ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();
        #endregion

        #region 生成token任务
        /// <summary>
        /// 生成token任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> CreateToken()
        {
            //获取所有新添加的配置信息
            List<DouDianConfig> ddConfigList = douDianConfigRep.GetListByNew();
            if (ddConfigList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理的配置");
            }

            //获取其对应的密钥集合（已经存在的则不管，不存在的才需要去生成token）
            List<ThirdSecretKey> thirdSecretKeyList = thirdSecretKeyRep.GetListByApiTypeAndMalls(Enum.ThirdApiType.DouDian, ddConfigList.Select(x => x.MallID));

            foreach (DouDianConfig ddConfig in ddConfigList)
            {
                bool isExists = thirdSecretKeyList.Exists(x => x.MallID == ddConfig.MallID);
                if (isExists)
                {
                    continue;
                }

                //生成对应Token
                JobResponse<string> response = await HandleCreateToken(ddConfig);
                if (response.Code != (int)Code.CodeEnum.Success)
                {
                    return response;
                }
            }

            return JobResponse.Ok(null, $"处理完成，本次共创建 {ddConfigList.Count} 条token数据");
        }

        /// <summary>
        /// 处理单个店铺的token生成
        /// </summary>
        /// <param name="ddConfig"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> HandleCreateToken(DouDianConfig ddConfig)
        {
            var tokenResponse = await ThirdParty.Service.Impl.DouDian.DouDianHttpService.GetInstance.CreateToken(ddConfig.MallID, ddConfig.DouDianShopID);
            if (!tokenResponse.IsSuccess)
            {
                return JobResponse.Bad(null, $"创建token失败，MallID：{ddConfig.MallID}，DDShopID：{ddConfig.DouDianShopID}，Code：{tokenResponse.code}，Msg：{tokenResponse.msg}");
            }

            //保存token
            ThirdSecretKey tsKey = new ThirdSecretKey()
            {
                MallID = ddConfig.MallID,
                ApiType = Enum.ThirdApiType.DouDian,
                Access_Token = tokenResponse.data.AccessToken,
                Refresh_Token = tokenResponse.data.RefreshToken,
                Expire_Time = DateTime.Now.AddSeconds(tokenResponse.data.ExpiresIn.Value),
                Remark = "抖店",
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            thirdSecretKeyRep.AddNewToken(tsKey);

            return JobResponse.Ok(null, "生成token成功");
        }
        #endregion

        #region 刷新token任务
        /// <summary>
        /// 刷新token任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> RefreshToken()
        {
            DateTime expireTime = DateTime.Now.AddHours(1);
            ThirdSecretKey secretKey = thirdSecretKeyRep.GetByApiTypeAndExpire(Enum.ThirdApiType.DouDian, expireTime);
            if (secretKey == null)
            {
                return JobResponse.Ok(null, "未获取到需过期刷新的token");
            }

            //刷新token
            var tokenResponse = await ThirdParty.Service.Impl.DouDian.DouDianHttpService.GetInstance.RefreshToken(secretKey.MallID, secretKey.Refresh_Token);
            if (!tokenResponse.IsSuccess)
            {
                return JobResponse.Bad(null, $"刷新token失败，MallID：{secretKey.MallID}，Code：{tokenResponse.code}，Msg：{tokenResponse.msg}");
            }

            DateTime newExpireTime = DateTime.Now.AddSeconds(tokenResponse.data.ExpiresIn.Value);
            thirdSecretKeyRep.RefreshToken(secretKey.ID, tokenResponse.data.AccessToken, tokenResponse.data.RefreshToken, newExpireTime, "抖店");

            return JobResponse.Ok(null, "刷新token成功");
        }
        #endregion
    }
}
