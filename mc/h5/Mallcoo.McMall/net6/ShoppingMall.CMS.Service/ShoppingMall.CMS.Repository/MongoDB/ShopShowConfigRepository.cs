using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商户展示配置 仓储
    /// </summary>
    public class ShopShowConfigRepository : ShoppingMallBaseRepository_Mongo<ShopShowConfig, long>
    {
        #region 获取商场下所有商户的展示配置
        /// <summary>
        /// 获取商场下所有商户的展示配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="status">状态</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <param name="authShopIds">权限商户</param>
        /// <returns></returns>
        public List<ShopShowConfig> GetListByMallID(out long count, long mallID, string shopName, int status, int isConsume, int canApproveReturn, bool isUsePCL, long virtulShopID, bool isUseGroup, string floor, int pageIndex = 1, int pageSize = 10, List<long>? authShopIds = null)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            //商户名
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }

            //状态
            if (status != 0)
            {
                bool IsShowOnShopList = status == 1 ? true : false;
                filter = Filter.And(filter, Filter.Where(x => x.IsShowOnShopList == IsShowOnShopList));
            }

            //消费积分
            if (isConsume != 0)
            {
                bool IsConsume = isConsume == 1 ? true : false;
                filter = Filter.And(filter, Filter.Where(x => x.IsConsume == IsConsume));
            }

            //商场审核退款
            if (canApproveReturn != 0)
            {
                bool CanApproveReturn = canApproveReturn == 1 ? true : false;
                filter = Filter.And(filter, Filter.Where(x => x.CanApproveReturn == CanApproveReturn));
            }
            if (!isUsePCL)
            {
                filter &= Filter.Where(x => x.ShopID != virtulShopID);
            }
            //if (!isUseGroup)
            //{
            //    filter &= Filter.Where(x => x.ShopID <= virtulShopID);
            //}
            if (!string.IsNullOrWhiteSpace(floor))
            {
                filter &= Filter.Where(x => x.FloorList != null && x.FloorList.Any(t => t.FloorName == floor));
            }
            if (authShopIds != null)
            {
                filter &= Filter.Where(x => authShopIds.Contains(x.ShopID));
            }
            var projection = Projection
                .Include(x => x.MallID).Include(x => x.MallName).Include(x => x.ShopID).Include(x => x.ShopName)
                .Include(x => x.IsShowOnShopList).Include(x => x.ShowOnShopListSortNum).Include(x => x.IsConsume)
                .Include(x => x.CanApproveReturn).Include(x => x.ContractNo).Include(x => x.IsMallShop)
                .Include(x => x.MallBrokerageScale).Include(x => x.IsProductChangeOnSale)
                .Include(x => x.OpenWxExpress).Include(x => x.WxExpressType).Include(x => x.DeliveryIdList)
                .Include(x => x.QwKfID).Include(c => c.OpenQwKf);

            count = Count(filter);

            int skipCount = (pageIndex - 1) * pageSize;
            var sort = Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
                         Sort.Descending(t=>t.ShowOnShopListSortNum),
                        Sort.Descending(t=>t.CreatorTime) });
            return GetList(filter, projection, limit: pageSize, skip: skipCount, sort: sort);
        }

        /// <summary>
        /// 获取商户总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopName"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public long GetShopsCount(long mallID, string shopName, int status)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            //商户名
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }

            //状态
            if (status != 0)
            {
                bool IsShowOnShopList = status == 1 ? true : false;
                filter = Filter.And(filter, Filter.Where(x => x.IsShowOnShopList == IsShowOnShopList));
            }


            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID).Include(x => x.ShopName)
                .Include(x => x.IsShowOnShopList).Include(x => x.ShowOnShopListSortNum)
                .Include(x => x.IsConsume).Include(x => x.CanApproveReturn).Include(x => x.ContractNo)
                .Include(x => x.IsMallShop);

            return Count(filter);
        }

        #endregion
        /// <summary>
        /// 获取商场下商户的展示配置集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public ShopShowConfig GetShopConfigByShopID(long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID);

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID)
                .Include(x => x.IsConsume).Include(x => x.CanApproveReturn).Include(x => x.ContractNo).Include(x => x.IsMallShop)
                .Include(x => x.Source3TP);

            return Get(filter, projection);
        }

        // <summary>
        /// 获取商场下商户的展示配置集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopConfigByShopIDs(long mallID, List<long> shopIDs)
        {
            var filter = Filter.Where(x => x.MallID == mallID && shopIDs.Contains(x.ShopID));

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID).Include(x => x.CanApproveReturn)
                .Include(x => x.IsShowOnShopList).Include(x => x.ShopName).Include(x => x.MallName);

            return GetList(filter, projection);
        }

        #region 新增指定商户的展示配置（有则修改）
        /// <summary>
        /// 新增指定商户的展示配置（有则修改）
        /// </summary>
        /// <param name="entity">商户的展示配置实体</param>
        public void AddOrUpdate(ShopShowConfig entity)
        {
            var filter = Filter.Where(x => x.MallID == entity.MallID && x.ShopID == entity.ShopID);
            var oldEntity = base.Get(filter);

            //有则修改
            var update = Update
                .Set(x => x.Updater, entity.Updater)
                .Set(x => x.UpdaterID, entity.UpdaterID)
                .Set(x => x.UpdaterTime, entity.UpdaterTime);
            if (oldEntity.IsShowOnShopList != entity.IsShowOnShopList)
            {
                update = update.Set(x => x.IsShowOnShopList, entity.IsShowOnShopList);
            }
            if (oldEntity.ShowOnShopListSortNum != entity.ShowOnShopListSortNum)
            {
                update = update.Set(x => x.ShowOnShopListSortNum, entity.ShowOnShopListSortNum);
            }
            if (oldEntity.IsConsume != entity.IsConsume)
            {
                update = update.Set(x => x.IsConsume, entity.IsConsume);
            }
            if (oldEntity.CanApproveReturn != entity.CanApproveReturn)
            {
                update = update.Set(x => x.CanApproveReturn, entity.CanApproveReturn);
            }
            if (oldEntity.ContractNo != entity.ContractNo)
            {
                update = update.Set(x => x.ContractNo, entity.ContractNo);
            }
            if (oldEntity.IsMallShop != entity.IsMallShop)
            {
                update = update.Set(x => x.IsMallShop, entity.IsMallShop);
            }

            UpdateOne(filter, update);
        }
        #endregion

        /// <summary>
        /// 更新商场下的商户抽佣比例
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallBrokerageScale"></param>
        public void UpdateBrokerageScaleByMallID(long mallID, double mallBrokerageScale)
        {
            UpdateMany(x => x.MallID == mallID, o => o.Set(x => x.MallBrokerageScale, mallBrokerageScale));
        }

        public void UpdateMallBrokerageScale(long mallID, long shopID, double mallBrokerageScale)
        {
            UpdateOne(x => x.MallID == mallID && x.ShopID == shopID, o => o.Set(x => x.MallBrokerageScale, mallBrokerageScale));
        }

        public List<ShopShowConfig> GetListByName(string shopName)
        {
            var filter = Filter.Where(x => x.ShopName == shopName);

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID).Include(x => x.ShopName);

            return GetList(filter, projection);
        }


        #region 商户所属第三方渠道类别标记
        /// <summary>
        /// 商户所属第三方渠道类别标记
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void ClearSourceTpByMall(long mallID, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var update = Update.Set(x => x.Source3TP, Enum.ProductSource3TP.None)
                .Set(x => x.UpdaterID, updateID).Set(x => x.Updater, updateName).Set(x => x.UpdaterTime, DateTime.Now);

            UpdateMany(filter, update);
        }

        /// <summary>
        /// 批量设置指定商户的第三方类别
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIDs"></param>
        /// <param name="source3tp"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateSource(long mallID, IEnumerable<long> shopIDs, ProductSource3TP source3tp, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.MallID == mallID && shopIDs.Contains(x.ShopID));
            var update = Update.Set(x => x.Source3TP, source3tp)
                .Set(x => x.UpdaterID, updateID).Set(x => x.Updater, updateName).Set(x => x.UpdaterTime, DateTime.Now);

            UpdateMany(filter, update);
        }
        #endregion


        /// <summary>
        /// 批量修改配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDList">商户ID集合</param>
        /// <param name="status">状态</param>
        /// <param name="consumeBonus">用户消费积分</param>
        /// <param name="auditRefund">商场审核退款</param>
        /// <param name="self">商场自营商户</param>
        /// <param name="putawayAutid">商品上架审核</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        public void BatchUpdateSettings(long mallID, List<long> shopIDList, int? status, int? consumeBonus, int? auditRefund, int? self, int? putawayAutid
            , long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.MallID == mallID && shopIDList.Contains(x.ShopID));
            var update = Update.Set(x => x.UpdaterID, updateID).Set(x => x.Updater, updateName).Set(x => x.UpdaterTime, DateTime.Now);

            if (status.HasValue)
            {
                update = update.Set(x => x.IsShowOnShopList, status.Value == 1);
            }
            if (consumeBonus.HasValue)
            {
                update = update.Set(x => x.IsConsume, consumeBonus.Value == 1);
            }
            if (auditRefund.HasValue)
            {
                update = update.Set(x => x.CanApproveReturn, auditRefund.Value == 1);
            }
            if (self.HasValue)
            {
                update = update.Set(x => x.IsMallShop, self.Value == 1);
            }
            if (putawayAutid.HasValue)
            {
                update = update.Set(x => x.IsProductChangeOnSale, putawayAutid.Value == 1);
            }

            UpdateMany(filter, update);
        }

        /// <summary>
        /// 获取商户的楼层信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="virtulShopID"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetListForFloor(long mallId, long virtulShopID)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.ShopID != virtulShopID && x.IsShowOnShopList);

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID)
                .Include(x => x.ShopName).Include(x => x.FloorList).Include(x => x.Floors);
            return GetList(filter, projection);
        }
    }
}
