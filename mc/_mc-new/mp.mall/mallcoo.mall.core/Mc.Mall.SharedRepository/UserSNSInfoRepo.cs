using Mc.Mall.GeneralEntity;
using MongoDB.Bson;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class UserSNSInfoRepo
    {
        private UserSNSInfoRepository_Mongo userSnsInfoRepo = new UserSNSInfoRepository_Mongo();
        private SPUserSNSInfoRepository_Mongo spUserSnsInfoRepo = new SPUserSNSInfoRepository_Mongo();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public UserSNSInfo Get(long mallId, long uid)
        {
            if (Common.IsSPMall(mallId))
            {
                return spUserSnsInfoRepo.Get(x => x.MallID == mallId && x.UserID == uid); ;
            }
            else
            {
                return userSnsInfoRepo.Get(x => x.MallID == mallId && x.UserID == uid);
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public UserSNSInfo Get(long mallId, long uid, Enum.Status status)
        {
            if (Common.IsSPMall(mallId))
            {
                return spUserSnsInfoRepo.Get(x => x.MallID == mallId && x.UserID == uid && x.Status == Enum.Status.Normal && x.SNSEnum== Enum.SNSType.WeiXin);
            }
            else
            {
                return userSnsInfoRepo.Get(x => x.MallID == mallId && x.UserID == uid && x.Status == Enum.Status.Normal);
            }

        }

        /// <summary>
        /// 根据(微信用户)OpenID取得UserID
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        public long GetUserIDByOpenID(long mallId, string openId)
        {
            UserSNSInfo model = null;
            
            if (Common.IsSPMall(mallId))
            {
                model = spUserSnsInfoRepo.Get(t => t.OauthID == openId);
            }
            else
            {
                model = userSnsInfoRepo.Get(t => t.OauthID == openId);
            }
            if (model != null)
                return model.UserID;
            else
                return 0;
        }

        private class UserSNSInfoRepository_Mongo : MallBaseRepository_Mongo<GeneralEntity.UserSNSInfo, long>
        {

        }


        private class SPUserSNSInfoRepository_Mongo : ClientUserBaseRepository_Mongo<GeneralEntity.UserSNSInfo, long>
        {

        }
    }
}
