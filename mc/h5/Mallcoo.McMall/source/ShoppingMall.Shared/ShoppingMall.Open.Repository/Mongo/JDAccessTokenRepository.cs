using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.OpenEntity;
using System.Linq.Expressions;
using MongoDB.Driver;

namespace ShoppingMall.Open.Repository.Mongo
{
    public class JDAccessTokenRepository : ShoppingMallOpenBaseRepository_Mongo<JDAccessToken, string>
    {
       /// <summary>
       /// 获取AccessToken
       /// </summary>
       /// <returns></returns>
        public string GetAccessToken()
        {
            var data = base.Get(x => true);
            if (data == null)
            {
                return "GetAccessTokenFailed";
            }
            return data.AccessToken;
        }
    }
}
