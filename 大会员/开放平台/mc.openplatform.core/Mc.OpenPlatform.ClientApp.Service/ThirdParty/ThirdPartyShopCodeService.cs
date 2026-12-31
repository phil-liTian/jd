using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.ThirdParty
{
    /// <summary>
    /// 第三方开发者商户编号相关操作服务，公共服务，测试其他页面时就能测试到
    /// </summary>
    public class ThirdPartyShopCodeService
    {
        #region 初始化

        /// <summary>
        /// 第三方开发者商户编号--异步仓储
        /// </summary>
        private ThirdPartyShopCodeRepositoryAsync tpscRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>(); }
        }

        #endregion

        #region 获取第三方开发者商户编号

        /// <summary>
        /// 获取第三方开发者商户编号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="devID">开发者ID</param>
        /// <param name="thirdPartyCode">第三方商户代码</param>
        /// <param name="isInline">是否为内联(内联绑定【开发者ID】，外联绑定【第三方系统类型】)</param>
        /// <returns></returns>
        public Task<ThirdPartyShopCode> Get(long mallID, long devID, string thirdPartyCode, bool isInline = true)
        {
            return tpscRepAsync.Get(mallID, devID, thirdPartyCode);
        }

        /// <summary>
        /// 获取第三方开发者商户编号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="devID">开发者ID</param>
        /// <param name="shopID">猫酷商户ID</param>
        /// <param name="isInline">是否为内联(内联绑定【开发者ID】，外联绑定【第三方系统类型】)</param>
        /// <returns></returns>
        public Task<ThirdPartyShopCode> Get(long mallID, long devID, long shopID, bool isInline = true)
        {
            return tpscRepAsync.Get(mallID, devID, shopID, isInline);
        }

        #endregion


    }
}
