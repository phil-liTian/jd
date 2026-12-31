using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class LightUserBusiness
    {
        private static LightUserRepo lightUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LightUserRepo>();
            }
        }
        /// <summary>
        /// lightuser和user关联绑定
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="appuuid"></param>
        /// <param name="appType"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task BindLightUserAndUser(string lightuid, long uid)
        {
            if (string.IsNullOrEmpty(lightuid) || uid == 0)
            {
                return;
            }
            var lightuser = await lightUserRepo.GetAsync(t => t.LightUID == lightuid && t.Status == Status.Normal);
            if (lightuser == null)
            {
                return;
            }

            if (lightuser.UID == 0)
            {
                //未绑定用户
                lightuser.UID = uid;
                await lightUserRepo.UpdateOneAsync(t => t.ID == lightuser.ID, LightUserRepo.Update.Set("UID", lightuser.UID));
            }
            else
            {
                if (lightuser.UID != uid)
                {
                    //只存在已绑定数据时，创建新绑定关系
                    var newLightuser = lightuser;
                    newLightuser.ID = 0;
                    newLightuser.CreateTime = newLightuser.UpdateTime = DateTime.Now;
                    newLightuser.UID = uid;

                    //删除旧绑定数据
                    await lightUserRepo.UpdateManyAsync(t => t.LightUID == lightuid && t.UID != 0 && t.Status == Status.Normal,
                         LightUserRepo.Update.Set(t => t.Status, Status.Deleted)
                         .Set(t => t.UpdateTime, DateTime.Now));

                    await lightUserRepo.InsertAsync(newLightuser);
                }
            }

            //发布订阅
            MQPublish.LightUserPub.Pub(new MQ.Model.PubModel.MQLightUserMerge()
            {
                AppType = lightuser.AppType,
                APPUUID = lightuser.APPUUID,
                LightUID = lightuser.LightUID,
                MallID = lightuser.MallID,
                UID = uid
            });
        }
    }
}
