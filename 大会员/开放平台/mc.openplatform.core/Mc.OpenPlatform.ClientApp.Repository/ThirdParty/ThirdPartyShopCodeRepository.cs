using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 第三方开发者商户编号--异步仓储
    /// </summary>
    public class ThirdPartyShopCodeRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<ThirdPartyShopCode, long>
    {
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
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), isInline),
                Filter.Eq(nameof(ThirdPartyShopCode.DevID), devID),
                Filter.Eq(nameof(ThirdPartyShopCode.ThirdPartyCode), thirdPartyCode));
            return this.GetAsync(filter);
        }

        #endregion

        #region 获取第三方开发者商户编号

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
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), isInline),
                Filter.Eq(nameof(ThirdPartyShopCode.DevID), devID),
                Filter.Eq(nameof(ThirdPartyShopCode.ShopID), shopID));
            return this.GetAsync(filter);
        }

        #endregion

        /// <summary>
        /// 新增第三方开发者商户编号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="devID"></param>
        /// <param name="shopID"></param>
        /// <param name="thirdPartyCode"></param>
        /// <returns></returns>
        public async Task AddDevShop(long mallID, long devID, long shopID, string thirdPartyCode)
        {
            var entity = new ThirdPartyShopCode();

            entity.MallID = mallID;
            entity.DevID = devID;
            entity.ShopID = shopID;
            entity.ThirdPartyCode = thirdPartyCode;
            entity.IsInline = true;

            entity.CreateTime = DateTime.Now;
            entity.CreateID = 1;
            entity.CreateName = "开放平台接口";
            entity.UpdateTime = DateTime.Now;
            entity.UpdateID = 1;
            entity.UpdateName = "开放平台接口";

            await this.InsertAsync(entity);
        }

        /// <summary>
        /// 获取第三方商户信息列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="IsInline"></param>
        /// <returns></returns>
        public async Task<List<ThirdPartyShopCode>> GetThirdPartyShopCodeList(long mallID, long shopID, bool? IsInline = null)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.ShopID), shopID)
               );

            if (IsInline.HasValue)
            {
                filter = Filter.And(Filter.Eq(nameof(ThirdPartyShopCode.IsInline), IsInline));
            }

            return await this.GetListAsync(filter);
        }
    }
}
