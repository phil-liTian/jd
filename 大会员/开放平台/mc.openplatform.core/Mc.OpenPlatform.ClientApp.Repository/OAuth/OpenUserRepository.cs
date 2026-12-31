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

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 开放平台关联用户信息-异步仓储
    /// </summary>
    public class OpenUserRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OpenUser, string>
    {

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<OpenUser> AddOpenUser(OpenUser entity)
        {
            entity.ID = entity.UserID.ToString() + ((int)entity.Type).ToString() + entity.ProjectID.ToString() + entity.DeveloperInfoID.ToString() + entity.ThirdPartySysTypeID;
            entity.CreateTime = DateTime.Now;
            return  this.Add(entity);
        }

        /// <summary>
        /// 新增开放平台关联用户信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<OpenUser> Add(OpenUser entity)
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

            return this.FindOneAndUpdateAsync(filter, update, isUpsert: true);
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="OpenUserID">OpenId</param>
        /// <returns></returns>
        public Task<OpenUser> GetByOpenUserID(string OpenUserID)
        {
            var filter = Filter.Eq(nameof(OpenUser.OpenUserID), OpenUserID);
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="ProjectID">集团ID（项目ID）SP_Mall.ProjectConfig.ID</param>
        /// <param name="DevID">开发者ID</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<OpenUser> GetUser(long UserID, long ProjectID,long DevID, UserType type = UserType.SP_Lapp)
        {
            var filter = Filter.And(Filter.Eq(nameof(OpenUser.UserID), UserID),
                Filter.Eq(nameof(OpenUser.ProjectID), ProjectID),
                Filter.Eq(nameof(OpenUser.DeveloperInfoID), DevID),
                Filter.Eq(nameof(OpenUser.Type), type));
            return this.GetAsync(filter);
        }
    }
}
