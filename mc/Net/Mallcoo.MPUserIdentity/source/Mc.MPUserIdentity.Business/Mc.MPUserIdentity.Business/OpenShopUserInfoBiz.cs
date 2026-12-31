using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 以商家ID开户的用户信息(主要存储当前商家开户次数)
    /// </summary>
    public class OpenShopUserInfoBiz
    {
        /// <summary>
        /// 二维码
        /// </summary>
        OpenShopUserInfoRepo userInfoRep
        {
            get { return RepositoryContainer.Resolve<OpenShopUserInfoRepo>(); }
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OpenShopUserInfo UpdateShopUserInfo(OpenShopUserInfo entity)
        {
            return userInfoRep.UpdateShopUserInfo(entity: entity);
        }
    }
}
