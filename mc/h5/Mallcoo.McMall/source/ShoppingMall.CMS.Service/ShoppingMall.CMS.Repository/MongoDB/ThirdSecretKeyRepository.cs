using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 第三方接口 秘钥
    /// </summary>
    public class ThirdSecretKeyRepository : ShoppingMallBaseRepository_Mongo<ThirdSecretKey, string>
    {

        /// <summary>
        /// 获取第三方接口秘钥
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        public ThirdSecretKey GetKey(ThirdApiType apiType)
        {
            return this.Get(filter: Filter.Where(x => x.ApiType == apiType), projection: Projection.Exclude(x => x.CreateTime));
        }

        /// <summary>
        /// 第三方接口秘钥 保存
        /// </summary>
        /// <param name="m"></param>
        public void SaveKey(ThirdSecretKey m) {
            var entity = GetKey(m.ApiType);
            if (entity == null)
            {
                this.Insert(m);
            }
            else {
                this.UpdateOne(x => x.ApiType == m.ApiType, x => x.Set(t => t.Pub_Key, m.Pub_Key).Set(t => t.Pri_Key, m.Pri_Key)
                .Set(t=>t.Access_Token,m.Access_Token).Set(t=>t.Refresh_Token,m.Refresh_Token).Set(t=>t.Expire_Time,m.Expire_Time).Set(t => t.Remark, m.Remark));
            }
        }
    }
}
