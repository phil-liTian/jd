using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Basic
{
    /// <summary>
    /// AppKey应用密钥仓储
    /// </summary>
    public class AppKeyRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<AppKey, long>
    {
        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        /// <summary>
        /// 新增应用密钥
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task AppKeyInsert(AppKey entity)
        {
            await base.InsertAsync(entity: entity);
        }

        /// <summary>
        /// 更新应用密钥
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="appId">应用Id</param>
        /// <param name="devId">开发者Id</param>
        /// <param name="projectId">集团ID</param>
        /// <param name="expireTime">应用密钥重置后过期时间(分钟)</param>
        /// <param name="userId">操作人Id</param>
        /// <param name="userName">操作人姓名</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="publicKey">公钥</param>
        /// <returns></returns>
        public async Task<bool> AppKeyUpdate(long id, string appId, long devId, long projectId, int expireTime, long userId, string userName,string privateKey,string publicKey)
        {
            var filter = Filter.Eq(nameof(AppKey.DeveloperInfoID), devId);
            

            filter = filter & Filter.Eq(nameof(AppKey.AppIDList), appId);
            var update = Update.Set(nameof(AppKey.IsTemporary), true).Set(nameof(AppKey.EndTime), DateTime.Now.AddMinutes(expireTime)).Set(nameof(AppKey.AnnulID), userId).Set(nameof(AppKey.AnnulName), userName).Set(nameof(AppKey.AnnulTime), DateTime.Now);


            var findModify = await base.FindOneAndUpdateAsync(filter: filter, update: update,sort:Sort.Descending(x=>x.ID));
            if (findModify != null)
            {

                var beforeList = await base.GetListAsync(x => x.DeveloperInfoID == devId);

                var appidList = new List<string>();
                appidList.Add(appId);
                AppKey insertModel = new AppKey();
                insertModel.DeveloperInfoID = devId;
                insertModel.ProjectID = findModify.ProjectID;// projectId;
                insertModel.AppIDList = appidList;
                insertModel.PrivateKey = privateKey;
                insertModel.PublicKey = publicKey;
                insertModel.IsTemporary = false;      
                await base.InsertAsync(entity: insertModel);

                await mplogRepAsync.Add(new MPOperatingLog()
                {
                    ContentBefore = beforeList,
                    ContentAfter = await base.GetListAsync(x=>x.DeveloperInfoID==devId),
                    MallID = 0,
                    OperatingID = userId,
                    OperatingName = userName,
                    OperatingTime = DateTime.Now,
                    TableName = nameof(AppKey),
                    Type = MPLogType.Update
                });

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 查询应用密钥列表
        /// </summary>
        /// <param name="devId">开发者ID</param>
        /// <param name="appId">应用ID</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="publicKey">公钥</param>
        /// <returns></returns>
        public async Task<List<AppKey>> GetListByDevId(long devId,string appId,string privateKey,string publicKey)
        {
            var filter = Filter.Empty;
            if (devId > 0)
            {
                filter = filter & Filter.Eq(nameof(AppKey.DeveloperInfoID), devId);
            }
            if (!string.IsNullOrEmpty(appId))
            {
                filter = filter & Filter.Where(x=>x.AppIDList.Contains(appId));
            }
            if (!string.IsNullOrEmpty(privateKey))
            {
                filter = filter & Filter.Eq(nameof(AppKey.PrivateKey), privateKey);
            }
            if (!string.IsNullOrEmpty(publicKey))
            {
                filter = filter & Filter.Eq(nameof(AppKey.PublicKey), publicKey);
            }
            return await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID));
        }



    }
}
