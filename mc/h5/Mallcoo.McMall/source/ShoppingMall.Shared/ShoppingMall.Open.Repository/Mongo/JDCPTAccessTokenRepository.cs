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
    public class JDCPTAccessTokenRepository : ShoppingMallOpenBaseRepository_Mongo<JDCPTAccessToken, string>
    {
        /// <summary>
        /// 获取AccessToken
        /// </summary>
        /// <returns></returns>
        public string GetAccessToken2()
        {
            var data = base.Get(x => true);
            if (data == null)
            {
                return "GetAccessTokenFailed";
            }
            return data.AccessToken;
        }


        /// <summary>
        /// 获取AccessToken
        /// </summary>
        /// <returns></returns>
        public JDCPTAccessToken GetAccessToken(Enum.ThirdApiType thirdApiType)
        {
            return base.Get(x => x.ApiType== thirdApiType);
        }

        public void UpdateToken(string id, string access_token, string refresh_token, string expires_in)
        {
            base.UpdateOne(x => x.ID == id, u => u
                        .Set(x => x.AccessToken, access_token)
                        .Set(x => x.RefreshToken, refresh_token)
                        .Set(x => x.Expires_in, expires_in)
                        .Set(x => x.UpdateTime, DateTime.Now));
        }

        public void UpdateMsg(string id,string msg) {
            base.UpdateOne(x => x.ID == id, u => u
                          .Set(x => x.ResultMessage, msg)
                          );
        }
    }
}
