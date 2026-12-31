using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class WeixinMpConfigRepo : MallBaseRepositoryAsync_Mongo<GeneralEntity.WeixinMpConfig, long>
    {
        /// <summary>
        /// 获取商场微信配置（认为每个商场最多只有一个公共账号）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Task<GeneralEntity.WeixinMpConfig> GetByMallID(long mallID, long? shopID = null)
        {
            //var query = Query.And(Query<WeixinMpConfig>.Where(x => x.MallID == mallID && x.ShopID == (shopID.HasValue ? shopID.Value : 0) && x.Status != Status.Deleted));
            if (shopID.HasValue)
            {
                return GetAsync(x => x.MallID == mallID && x.ShopID == shopID.Value && x.Status != Status.Deleted);
            }
            else
            {
                return GetAsync(x => x.MallID == mallID && x.Status != Status.Deleted);
            }
        }

        /// <summary>
        /// 获取商场微信配置（认为每个商场最多只有一个公共账号）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Task<GeneralEntity.WeixinMpConfig> GetByAuthorizerAppid(string Authorizer_Appid)
        {
            return GetAsync(x => x.Authorizer_Appid == Authorizer_Appid && x.IsAuthorized == 1 && x.Status == Status.Normal);
        }

        /// <summary>
        /// 返回授权状态：0未授权，1简单授权，2已授权给第三方平台
        /// 简单授权是指填写了公众号的appID和appSecrect
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<int> GetAuthorizerStatus(long mallID, long? shopID = null)
        {
            int authorizerStatus = 0;

            var model = await GetByMallID(mallID, shopID);
            if (model == null)
            {
                authorizerStatus = 0;
            }
            else if (!string.IsNullOrWhiteSpace(model.AppID) && !string.IsNullOrWhiteSpace(model.AppSecret))
            {
                //AppID和AppSecret都有值时是手动绑定
                authorizerStatus = 1;
            }
            else if (model.IsAuthorized==1)
            {
                authorizerStatus = 2;
            }

            return authorizerStatus;
        }
    }
}
