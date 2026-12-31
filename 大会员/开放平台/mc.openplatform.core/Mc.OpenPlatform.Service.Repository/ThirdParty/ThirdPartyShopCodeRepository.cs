using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.ThirdParty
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


        /// <summary>
        /// 获取第三方平台商户编号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="TPSID">平台ID</param>
        /// <param name="thirdPartyCode">第三方商户代码</param>
        /// <param name="isInline">是否为内联(内联绑定【开发者ID】，外联绑定【第三方系统类型】)</param>
        /// <returns></returns>
        public async Task<ThirdPartyShopCode> GetOneByTpsAsync(long mallID, string tpsId, string thirdPartyCode)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), false),
                Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), tpsId),
                Filter.Eq(nameof(ThirdPartyShopCode.ThirdPartyCode), thirdPartyCode));
            return await GetAsync(filter);
        }

        #endregion

        /// <summary>
        /// 根据第三方ID获取商家列表
        /// </summary>
        /// <param name="isInline">是否为内联(内联绑定【开发者ID】，外联绑定【第三方系统类型】)</param>
        /// <param name="isInline"></param>
        /// <returns></returns>
        public async Task<List<ThirdPartyShopCode>> GetList(long mallID, string TPSTID, bool isInline = false)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), TPSTID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), isInline));

            return await this.GetListAsync(filter);
        }
        
        
        public async Task<List<ThirdPartyShopCode>> GetListByThirdAndCode(string ThirdPartyCode , string TPSTID, bool isInline = false)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.ThirdPartyCode), ThirdPartyCode),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), TPSTID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), isInline));

            return await this.GetListAsync(filter);
        }

        #region 根据商户ID获取第三方
        /// <summary>
        /// 根据商户ID和开发者获取第三方
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="devID">开发者ID</param>
        /// <returns></returns>
        public async Task<List<ThirdPartyShopCode>> GetShopCode(long mallID, long shopID, long devID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.ShopID), shopID),
                Filter.Eq(nameof(ThirdPartyShopCode.DevID), devID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), true));

            return await this.GetListAsync(filter);
        }
        /// <summary>
        /// 根据商户ID和平台获取第三方
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="TPSTID">第三方平台ID</param>
        /// <returns></returns>
        public async Task<List<ThirdPartyShopCode>> GetShopCode(long mallID, long shopID, string TPSTID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyShopCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false),
                Filter.Eq(nameof(ThirdPartyShopCode.ShopID), shopID),
                Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), TPSTID),
                Filter.Eq(nameof(ThirdPartyShopCode.IsInline), false));

            return await this.GetListAsync(filter);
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
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsInline), IsInline));
            }

            return await this.GetListAsync(filter);
        }
        #endregion

        #region 新增 
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="thirdPartyShopCode"></param>
        /// <returns></returns>
        public async Task Add(ThirdPartyShopCode thirdPartyShopCode)
        {
            thirdPartyShopCode.UpdateID = thirdPartyShopCode.CreateID;
            thirdPartyShopCode.UpdateName = thirdPartyShopCode.CreateName;
            thirdPartyShopCode.UpdateTime = DateTime.Now;

            await this.InsertAsync(thirdPartyShopCode);

            #region 新增日志

            //await mplogRepAsync.Add(new MPOperatingLog()
            //{
            //    ContentAfter = thirdPartyShopCode,
            //    MallID = thirdPartyShopCode.MallID,
            //    OperatingID = thirdPartyShopCode.CreateID,
            //    OperatingName = thirdPartyShopCode.CreateName,
            //    OperatingTime = thirdPartyShopCode.CreateTime,
            //    TableName = TableName,
            //    Type = MPLogType.Add
            //});

            #endregion
        }
        #endregion

        #region 判断数据中是否存在

        /// <summary>
        /// 判断数据中是否存在
        /// </summary>
        /// <param name="thirdPartyShopCode">thirdPartyShopCode</param>
        /// <returns></returns>
        public async Task<List<ThirdPartyShopCode>> GetListExist(AddThirdPartyShopCodeParam thirdPartyShopCode)
        {
            var filter = GetSelectWhere(thirdPartyShopCode);

            var dataList = await this.GetListAsync(filter: filter);

            return dataList;
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="thirdPartyshopCode">查询条件实体</param>
        private FilterDefinition<ThirdPartyShopCode> GetSelectWhere(AddThirdPartyShopCodeParam thirdPartyshopCode)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false));

            if (!string.IsNullOrWhiteSpace(thirdPartyshopCode.ThirdPartyType))
            {
                if (thirdPartyshopCode.ThirdPartyType == "1")
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsInline), true));
                }
                if (thirdPartyshopCode.ThirdPartyType == "2")
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsInline), false));
                }
            }

            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.MallID), thirdPartyshopCode.MallID));

            if (thirdPartyshopCode.ThirdPartyType == "1")
            {
                long devID = 0;
                if (long.TryParse(thirdPartyshopCode.ThirdPartyID, out devID))
                {
                    if (devID > 0)
                    {
                        filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.DevID), devID));
                    }
                }
                    
            }
            if (thirdPartyshopCode.ThirdPartyType == "2")
            {
                if (!string.IsNullOrWhiteSpace(thirdPartyshopCode.ThirdPartyID))
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), thirdPartyshopCode.ThirdPartyID));
                }
            }

            if (thirdPartyshopCode.ShopID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.ShopID), thirdPartyshopCode.ShopID));
            }
            if (!string.IsNullOrWhiteSpace(thirdPartyshopCode.ThirdPartyCode))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.ThirdPartyCode), thirdPartyshopCode.ThirdPartyCode));
            }

            return filter;
        }

        #endregion
    }
}
