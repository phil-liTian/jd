using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.OAuth
{
    /// <summary>
    /// 开放平台关联用户信息-异步仓储
    /// </summary>
    public class OpenUserRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OpenUser, string>
    {
        /// <summary>
        /// 获取用户信息（根据UserID + TPSTID + UserType.SP_Lapp（默认））
        /// </summary>
        /// <param name="UserID">UserID</param>
        /// <param name="TPSTID">ThirdPartySysTypeID（第三方系统类型ID）</param>
        /// <returns></returns>
        public async Task<OpenUser> Get(long userID, string TPSTID)
        {
            return await GetAsync(x => x.UserID == userID && x.ThirdPartySysTypeID == TPSTID && x.Type == UserType.SP_Lapp);
        }

        /// <summary>
        /// 根据UserID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
        /// </summary>
        /// <param name="userID">UserID</param>
        /// <param name="devID">DeveloperInfoID（开发者ID）</param>
        /// <returns></returns>
        public async Task<OpenUser> GetByDevID(long userID, long devID)
        {
            return await GetAsync(x => x.UserID == userID && x.DeveloperInfoID == devID && x.Type == UserType.SP_Lapp);
        }

        /// <summary>
        /// 根据UserID + UserType.SP_Lapp（默认） + DevID + ProjectID 获取其对应的OpenUser
        /// </summary>
        /// <param name="userID">UserID</param>
        /// <param name="devID">DeveloperInfoID（开发者ID）</param>
        /// <returns></returns>
        public async Task<OpenUser> GetByDevID(long userID, long devID,long projectID)
        {
            return await GetAsync(x => x.UserID == userID && x.DeveloperInfoID == devID && x.ProjectID== projectID && x.Type == UserType.SP_Lapp);
        }

        /// <summary>
        /// 根据UserID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
        /// </summary>
        /// <param name="userID">UserID</param>
        /// <param name="devID">DeveloperInfoID（开发者ID）</param>
        /// <returns></returns>
        public async Task<OpenUser> GetByOpenUID(string openUserID, long devID)
        {
            return await GetAsync(x => x.OpenUserID == openUserID && x.DeveloperInfoID == devID && x.Type == UserType.SP_Lapp);
        }

        /// <summary>
        /// 新增开放平台关联用户信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<OpenUser> Add(OpenUser entity)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(DeveloperInfo.DevID), entity.DeveloperInfoID),
                Filter.Eq(nameof(OpenUser.UserID), entity.UserID),
                Filter.Eq(nameof(OpenUser.Type), entity.Type),
                Filter.Eq(nameof(OpenUser.ProjectID), entity.ProjectID),
                Filter.Eq(nameof(ThirdPartySysType.TPSTID), entity.ThirdPartySysTypeID));
            var update = Update
                .SetOnInsert(nameof(OpenUser.ID), entity.ID)
                .SetOnInsert(nameof(OpenUser.OpenUserID), entity.OpenUserID)
                .SetOnInsert(nameof(OpenUser.UserID), entity.UserID)
                .SetOnInsert(nameof(OpenUser.Type), entity.Type)
                .SetOnInsert(nameof(OpenUser.ProjectID), entity.ProjectID)
                .SetOnInsert(nameof(DeveloperInfo.DevID), entity.DeveloperInfoID)
                .SetOnInsert(nameof(ThirdPartySysType.TPSTID), entity.ThirdPartySysTypeID)
                .Set(nameof(OpenUser.CreateTime), entity.CreateTime);

            return await this.FindOneAndUpdateAsync(filter, update, isUpsert: true);
        }
    }
}
