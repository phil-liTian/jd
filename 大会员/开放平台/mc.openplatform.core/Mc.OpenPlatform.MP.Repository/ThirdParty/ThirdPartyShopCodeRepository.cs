using Mallcoo.BzLog.AOP;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.ThirdParty
{
    /// <summary>
    /// 第三方商户编号--异步仓储
    /// </summary>
    public class ThirdPartyShopCodeRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<ThirdPartyShopCode, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(ThirdPartyShopCode);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 获取第三方商户编号息集合

        /// <summary>
        /// 获取第三方商户编号息集合
        /// </summary>
        /// <param name="thirdPartyShopCode">thirdPartyShopCode</param>
        /// <param name="pageSize">pageSize</param>
        /// <param name="pageIndex">pageIndex</param>
        /// <returns></returns>
        public async Task<Tuple<List<ThirdPartyShopCode>, long>> GetList_MP(GetThirdPartyShopCodeListParam thirdPartyShopCode, int pageSize = 10, int pageIndex = 1)
        {
            var filter = GetSelectWhere(thirdPartyShopCode);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.UpdateTime), skip: skip);

            return new Tuple<List<ThirdPartyShopCode>, long>(dataList, count);
        }

        #endregion

        #region 判断数据中是否存在

        /// <summary>
        /// 判断数据中是否存在
        /// </summary>
        /// <param name="thirdPartyShopCode">thirdPartyShopCode</param>
        /// <returns></returns>
        public async Task<List<ThirdPartyShopCode>> GetListExist(GetThirdPartyShopCodeListParam thirdPartyShopCode)
        {
            var filter = GetSelectWhere(thirdPartyShopCode);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);

            var dataList = await this.GetListAsync(filter: filter);

            return dataList;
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

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = thirdPartyShopCode,
                MallID = thirdPartyShopCode.MallID,
                OperatingID = thirdPartyShopCode.CreateID,
                OperatingName = thirdPartyShopCode.CreateName,
                OperatingTime = thirdPartyShopCode.CreateTime,
                TableName = TableName,
                Type = MPLogType.Add
            });

            #endregion
        }
        #endregion

        #region 修改 

        /// <summary>
        /// 修改 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="thirdPartyShopCode"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 14, ConnName = "MongoDB_MP_OpenPlatform_Ext", DBName = "OpenPlatform_Ext", EntityName = "Mc.OpenPlatform.Entity.ThirdPartyShopCode")]
        public async Task Modify(long id,ThirdPartyShopCode thirdPartyShopCode)
        {
            if (!(thirdPartyShopCode.ID > 0)) { return; }

            var filter = Filter.Eq(nameof(ThirdPartyShopCode.ID), thirdPartyShopCode.ID);
            var contentBefore = this.GetAsync(filter);

            var update = Update.Set(nameof(ThirdPartyShopCode.ShopID), thirdPartyShopCode.ShopID)
                .Set(nameof(ThirdPartyShopCode.ThirdPartyCode), thirdPartyShopCode.ThirdPartyCode)
                .Set(nameof(ThirdPartyShopCode.DevID), thirdPartyShopCode.DevID)
                .Set(nameof(ThirdPartyShopCode.UpdateID), thirdPartyShopCode.UpdateID)
                .Set(nameof(ThirdPartyShopCode.UpdateName), thirdPartyShopCode.UpdateName)
                .Set(nameof(ThirdPartyShopCode.UpdateTime), thirdPartyShopCode.UpdateTime);

            await this.UpdateOneAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = thirdPartyShopCode,
                MallID = thirdPartyShopCode.MallID,
                OperatingID = thirdPartyShopCode.UpdateID,
                OperatingName = thirdPartyShopCode.UpdateName,
                OperatingTime = thirdPartyShopCode.UpdateTime,
                TableName = TableName,
                Type = MPLogType.Update
            });

            #endregion
        }

        #endregion

        #region 批量修改 

        /// <summary>
        /// 修改 
        /// </summary>
        /// <param name="thirdPartyShopCode"></param>
        /// <returns></returns>
        public async Task UpdateByQueryCondition(ThirdPartyShopCode thirdPartyShopCode)
        {

            var filter = Filter.Empty;

            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false));

            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.MallID), thirdPartyShopCode.MallID));

            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.ShopID), thirdPartyShopCode.ShopID));

            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsInline), thirdPartyShopCode.IsInline));

            if (thirdPartyShopCode.IsInline)
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.DevID), thirdPartyShopCode.DevID));
            else
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), thirdPartyShopCode.TPSTID));

            var update = Update.Set(nameof(ThirdPartyShopCode.ThirdPartyCode), thirdPartyShopCode.ThirdPartyCode)
                .Set(nameof(ThirdPartyShopCode.UpdateID), thirdPartyShopCode.UpdateID)
                .Set(nameof(ThirdPartyShopCode.UpdateName), thirdPartyShopCode.UpdateName)
                .Set(nameof(ThirdPartyShopCode.UpdateTime), thirdPartyShopCode.UpdateTime);

            await this.UpdateManyAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                //ContentBefore = contentBefore,
                ContentAfter = thirdPartyShopCode,
                MallID = thirdPartyShopCode.MallID,
                OperatingID = thirdPartyShopCode.UpdateID,
                OperatingName = thirdPartyShopCode.UpdateName,
                OperatingTime = thirdPartyShopCode.UpdateTime,
                TableName = TableName,
                Type = MPLogType.Update
            });

            #endregion
        }

        #endregion

        #region 删除

        /// <summary>
        /// 删除(逻辑删除)
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="thirdPartyShopCode">thirdPartyShopCode</param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 14, ConnName = "MongoDB_MP_OpenPlatform_Ext", DBName = "OpenPlatform_Ext", EntityName = "Mc.OpenPlatform.Entity.ThirdPartyShopCode")]
        public async Task<bool> Delete(long id,ThirdPartyShopCode thirdPartyShopCode)
        {
            var filter = Filter.Eq(nameof(ThirdPartyShopCode.ID), thirdPartyShopCode.ID);
            var update = Update.Set(nameof(ThirdPartyShopCode.UpdateID), thirdPartyShopCode.UpdateID)
                               .Set(nameof(ThirdPartyShopCode.UpdateName), thirdPartyShopCode.UpdateName)
                               .Set(nameof(ThirdPartyShopCode.UpdateTime), thirdPartyShopCode.UpdateTime);
            update = Update.Set(nameof(ThirdPartyShopCode.IsDel), true);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);

            if (updateEn != null) return true; else return false;
        }
        #endregion

        #region 批量删除

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="thirdPartyShopCode">thirdPartyShopCode</param>
        /// <returns></returns>
        public async Task DeleteByQueryCondition(GetThirdPartyShopCodeListParam thirdPartyShopCode)
        {
            var filter = GetSelectWhere(thirdPartyShopCode);
            await this.DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                //ContentAfter = new ThirdPartyShopCode();
                MallID = thirdPartyShopCode.MallID,
                OperatingID = thirdPartyShopCode.UpdateID,
                OperatingName = thirdPartyShopCode.UpdateName,
                OperatingTime = thirdPartyShopCode.UpdateTime,
                TableName = TableName,
                Type = MPLogType.Delete
            });

            #endregion
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="thirdPartyshopCode">查询条件实体</param>
        private FilterDefinition<ThirdPartyShopCode> GetSelectWhere(GetThirdPartyShopCodeListParam thirdPartyshopCode)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false));

            if (!string.IsNullOrWhiteSpace(thirdPartyshopCode.IsInline))
            {
                if (thirdPartyshopCode.IsInline == "1")
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsInline), true));
                }
                if (thirdPartyshopCode.IsInline == "2")
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.IsInline), false));
                }
            }

            filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.MallID), thirdPartyshopCode.MallID));

            if (thirdPartyshopCode.IsInline == "1")
            {
                if (thirdPartyshopCode.DevID > 0)
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.DevID), thirdPartyshopCode.DevID));
                }
            }
            if (thirdPartyshopCode.IsInline == "2")
            {
                if (!string.IsNullOrWhiteSpace(thirdPartyshopCode.TPSTID))
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), thirdPartyshopCode.TPSTID));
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
