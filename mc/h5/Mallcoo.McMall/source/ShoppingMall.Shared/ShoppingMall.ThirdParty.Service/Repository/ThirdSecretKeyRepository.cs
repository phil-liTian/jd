using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Repository
{
    /// <summary>
    /// 第三方接口 秘钥
    /// </summary>
    public class ThirdSecretKeyRepository : ShoppingMallBaseRepository_Mongo<ThirdSecretKey, string>
    {

        /// <summary>
        /// 获取指定类型的API在指定商场中的密钥配置集合
        /// </summary>
        /// <param name="apiType"></param>
        /// <param name="mallIDs"></param>
        /// <returns></returns>
        public List<ThirdSecretKey> GetListByApiTypeAndMalls(ThirdApiType apiType, IEnumerable<long> mallIDs)
        {
            var filter = Filter.Where(x => x.ApiType == apiType && mallIDs.Contains(x.MallID));
            return GetList(filter);
        }


        /// <summary>
        /// 获取一条指定类型到了过期时间的第三方认证
        /// </summary>
        /// <param name="apiType"></param>
        /// <param name="expireTime"></param>
        /// <returns></returns>
        public ThirdSecretKey GetByApiTypeAndExpire(ThirdApiType apiType, DateTime expireTime)
        {
            var filter = Filter.Where(x => x.ApiType == apiType && x.Expire_Time <= expireTime);
            return Get(filter);
        }

        /// <summary>
        /// 获取第三方接口秘钥
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        public ThirdSecretKey GetKey(ThirdApiType apiType)
        {
            return this.Get(filter: Filter.Where(x => x.ApiType == apiType), projection: Projection.Include(x => x.Pub_Key).Include(x => x.Pri_Key));
        }

        /// <summary>
        /// 获取指定第三方在指定商场中的密钥信息
        /// </summary>
        /// <param name="apiType"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ThirdSecretKey GetByThirdAndMall(ThirdApiType apiType, long mallID)
        {
            var filter = Filter.Where(x => x.ApiType == apiType && x.MallID == mallID);

            return this.Get(filter);
        }

        /// <summary>
        /// 获取指定第三方的账户配置
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        public ThirdSecretKey GetByThird(ThirdApiType apiType)
        {
            var filter = Filter.Where(x => x.ApiType == apiType);
            return Get(filter);
        }

        /// <summary>
        /// 获取指定第三方的token
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        public string GetToken(ThirdApiType apiType)
        {
            ThirdSecretKey tsKey = GetByThird(apiType);
            return tsKey?.Access_Token;
        }

        /// <summary>
        /// 添加token
        /// </summary>
        /// <param name="tsKey"></param>
        public void AddToken(ThirdSecretKey tsKey)
        {
            var filter = Filter.Where(x => x.ApiType == tsKey.ApiType);
            var update = Update.Set(x => x.Access_Token, tsKey.Access_Token).Set(x => x.Refresh_Token, tsKey.Refresh_Token)
                .Set(x => x.Expire_Time, tsKey.Expire_Time).Set(x => x.Remark, tsKey.Remark).Set(x => x.UpdateTime, DateTime.Now)
                .SetOnInsert(x => x.CreateTime, DateTime.Now);

            UpdateOne(filter, update, true);
        }


        /// <summary>
        /// 添加新token
        /// </summary>
        /// <param name="tsKey"></param>
        public void AddNewToken(ThirdSecretKey tsKey)
        {
            Insert(tsKey);
        }

        /// <summary>
        /// 刷新token 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <param name="refreshToken"></param>
        /// <param name="expireTime"></param>
        /// <param name="remark"></param>
        public void RefreshToken(string id, string token, string refreshToken, DateTime expireTime, string remark)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Access_Token, token).Set(x => x.Refresh_Token, refreshToken)
                .Set(x => x.Expire_Time, expireTime).Set(x => x.Remark, remark).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
