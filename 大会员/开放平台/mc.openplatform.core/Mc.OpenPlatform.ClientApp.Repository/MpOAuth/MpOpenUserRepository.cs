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
    public class MpOpenUserRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<MpOpenUser, string>
    {

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<MpOpenUser> AddOpenUser(MpOpenUser entity)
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
        public Task<MpOpenUser> Add(MpOpenUser entity)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(DeveloperInfo.DevID), entity.DeveloperInfoID),
                Filter.Eq(nameof(MpOpenUser.UserID), entity.UserID),
                Filter.Eq(nameof(MpOpenUser.Type), entity.Type),
                Filter.Eq(nameof(MpOpenUser.ProjectID), entity.ProjectID),
                Filter.Eq(nameof(ThirdPartySysType.TPSTID), entity.ThirdPartySysTypeID));
            var update = Update
                .SetOnInsert(nameof(MpOpenUser.ID), entity.ID)
                .SetOnInsert(nameof(MpOpenUser.OpenUserID), entity.OpenUserID)
                .SetOnInsert(nameof(MpOpenUser.UserID), entity.UserID)
                .SetOnInsert(nameof(MpOpenUser.Type), entity.Type)
                .SetOnInsert(nameof(MpOpenUser.ProjectID), entity.ProjectID)
                .SetOnInsert(nameof(DeveloperInfo.DevID), entity.DeveloperInfoID)
                .SetOnInsert(nameof(ThirdPartySysType.TPSTID), entity.ThirdPartySysTypeID)
                .Set(nameof(MpOpenUser.CreateTime), entity.CreateTime);

            return this.FindOneAndUpdateAsync(filter, update, isUpsert: true);
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="OpenUserID">OpenId</param>
        /// <returns></returns>
        public Task<MpOpenUser> GetByOpenUserID(string OpenUserID)
        {
            var filter = Filter.Eq(nameof(MpOpenUser.OpenUserID), OpenUserID);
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
        public Task<MpOpenUser> GetUser(long UserID, long ProjectID,long DevID, UserType type = UserType.SP_MP)
        {
            var filter = Filter.And(Filter.Eq(nameof(MpOpenUser.UserID), UserID),
                Filter.Eq(nameof(MpOpenUser.ProjectID), ProjectID),
                Filter.Eq(nameof(MpOpenUser.DeveloperInfoID), DevID),
                Filter.Eq(nameof(MpOpenUser.Type), type));
            return this.GetAsync(filter);
        }
    }
}
