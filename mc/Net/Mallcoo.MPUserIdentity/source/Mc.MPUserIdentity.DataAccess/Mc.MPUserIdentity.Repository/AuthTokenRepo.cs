using Mc.MPUserIdentity.AuthEntity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 认证令牌
    /// </summary>
    public class AuthTokenRepo : BaseRepository_Mongo<AuthToken, string>
    {
        public AuthTokenRepo()
            : base()
        {

        }

        /// <summary>
        /// 获取或新增
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public AuthToken GetOrUpdateByUidAndSiteId(long uid, int siteId)
        {
            var model = base.Get(x => x.UID == uid && x.SiteID == siteId);
            if (model == null)
            {
                model = new AuthToken();
                model.SiteID = siteId;
                model.UID = uid;
                model.Token = Helper.Common.GetToken();
                base.Insert(model);
            }
            //如果已经过期则修改Token 否则不管
            if (model.UpdateTime.AddSeconds(model.Timeout) < DateTime.Now)
            {
                model.UpdateTime = DateTime.Now;
                model.Token = Helper.Common.GetToken();
                model.Timeout = model.GetDefaultTimeout();
                base.UpdateOne(x => x.ID == model.ID, (u) => u.Set(x => x.UpdateTime, model.UpdateTime).Set(x => x.Token, model.Token).Set(x => x.Timeout, model.Timeout));
            }
            else
            {
                var upDate= DateTime.Now;
                base.FindOneAndUpdate(x => x.ID == model.ID, u => u.Set(x => x.UpdateTime, upDate));
            }

            return model;
        }

        /// <summary>
        /// 通过Token查询认证令牌
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public AuthToken GetAuthTokenByToken(string token)
        {
            //var model = new AuthTokenRepo(readPreference: ReadPreference.PrimaryPreferred).Get(x => x.Token == token);
            var model = base.Get(x => x.Token == token, readPreference: ReadPreference.PrimaryPreferred);

            //update   FindAndModify 为了读主库 后期优化
            //var model = base.FindAndModify((x => x.Token == token), u => u.Set(x => x.SiteID, 1));
            if (model != null)
                return model;
            else
                return null;
        }


        /// <summary>
        /// 获取或新增
        /// </summary>
        /// <param name="token"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public AuthToken GetByToken(string token, int siteId)
        {
            var model = base.Get(x => x.Token == token && x.SiteID == siteId);
            return model;
        }

        /// <summary>
        /// 删除Cookie
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public void ClearAuthToken(long uid, int siteId)
        {
            //var model = base.Get(x => x.UID == uid && x.SiteID == siteId);
            //if (model != null)
            //{
            //    base.Delete(model);
            //}

            base.DeleteOne(x => x.UID == uid && x.SiteID == siteId);
        }

        #region 删除Token  用户重新登录

        public void ClearAuthToken_ResetPwd(List<long> userIdList)
        {
            var filter = Filter.In(nameof(AuthToken.UID), userIdList);
            base.DeleteMany(filter: filter);
        }

        #endregion


    }
}
