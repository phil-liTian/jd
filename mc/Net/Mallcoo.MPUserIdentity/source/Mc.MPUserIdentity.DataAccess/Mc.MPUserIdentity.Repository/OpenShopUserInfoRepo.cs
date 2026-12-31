using Mc.MPUserIdentity.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 以商家ID开户的用户信息(主要存储当前商家开户次数)
    /// </summary>
    public class OpenShopUserInfoRepo : BaseRepository_Mongo<OpenShopUserInfo, long>
    {
        #region 插入数据
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OpenShopUserInfo UpdateShopUserInfo(OpenShopUserInfo entity)
        {
            var filter = Filter.Eq(nameof(OpenShopUserInfo.ID), entity.ID);
            var update = Update.Set(nameof(OpenShopUserInfo.MallID), entity.MallID).Inc(nameof(OpenShopUserInfo.OpenCount), 1);
            try
            {
                var findEn = base.FindOneAndUpdate(filter: filter, update: update, isUpsert: true);
                return findEn;
            }catch
            {
                return null;
            }
        }
        #endregion 

        /// <summary>
        /// 判断是否进入
        /// </summary>
        /// <param name="shopId">商户ID</param>
        /// <returns></returns>
        public bool IsExists(long shopId)
        {
            var filter = Filter.Eq(nameof(OpenShopUserInfo.ID), shopId);
            if (base.Count(filter) > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 修改当前商户新增次数
        /// </summary>
        /// <param name="shopId">商户ID</param>
        /// <returns></returns>
        public bool ModifyUserInfo(long shopId)
        {
            var filter= Filter.Eq(nameof(OpenShopUserInfo.ID), shopId);
            var update = Update.Inc(nameof(OpenShopUserInfo.OpenCount), 1);
            var upEn = base.FindOneAndUpdate(filter: filter, update: update);
            return upEn != null;                
        }


    }
}
