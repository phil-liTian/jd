using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.Repository.Shop;

namespace Mc.Content.MP.Business.Sales
{
    public class SalesShopGroupBusiness
    {
        #region 实例化
        /// <summary>
        /// 商户组别配置
        /// </summary>
        private static SalesShopGroupRepo salesShopGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SalesShopGroupRepo>();
            }
        }
        /// <summary>
        /// 商户信息
        /// </summary>
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取商户组别配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<List<SalesShopGroup>> GetListAsync(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            return await salesShopGroupRepo.GetListAsync(mallID, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取商户组别配置列表数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long mallID)
        {
            return await salesShopGroupRepo.GetCountAsync(mallID);
        }

        /// <summary>
        /// 获取已选择商户名单
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<long>> GetSelectedShopListAsync(long mallID, List<long> selectedShopID)
        {
            var list = await salesShopGroupRepo.GetAllListAsync(mallID);

            var shopList = new List<long>();
            foreach (var item in list)
            {
                shopList.AddRange(item.ShopIDLists);
            };
            if (selectedShopID != null)
            {
                shopList = shopList.Where(t => !selectedShopID.Contains(t)).ToList();
            }

            return shopList;
        }

        /// <summary>
        /// 新增商户组别
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<bool> InsertAsync(SalesShopGroup model)
        {
            var entity = await salesShopGroupRepo.GetByNameAsync(model.MallID, model.Name);
            if (entity != null)
                throw new Exception("组别名称已经存在");
            return await salesShopGroupRepo.InsertAsync(model);
        }

        /// <summary>
        /// 更新商户组别
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateAsync(SalesShopGroup model)
        {
            var entity = await salesShopGroupRepo.GetByNameAsync(model.MallID, model.Name);
            if (entity != null && entity.ID != model.ID)
                throw new Exception("组别名称已经存在");
            return await salesShopGroupRepo.UpdateAsync(model);
        }

        /// <summary>
        /// 通过ID获取商户组别
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<SalesShopGroup> GetByIDAsync(long id)
        {
            return await salesShopGroupRepo.GetByIDAsync(id);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static async Task<bool> DeleteAsync(long ID)
        {
            return await salesShopGroupRepo.DeleteAsync(ID);
        }

        /// <summary>
        /// 通过商户ID集合获取商户名称集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ShopIDLists"></param>
        /// <returns></returns>
        public static async Task<List<string>> GetShopNameListAsync(long mallID, List<long> ShopIDLists)
        {
            var list = await shopRepo.GetListAsync(mallID, ShopIDLists);
            var shopNameList = new List<string>();
            foreach (var item in list)
            {
                if (!string.IsNullOrWhiteSpace(item.Name))
                {
                    shopNameList.Add(item.Name);
                }
                else {
                    shopNameList.Add("null");
                }

            };
            return shopNameList;
        }

        /// <summary>
        /// 通过商户组别ID获取对应的商户ID
        /// </summary>
        /// <param name="ShopGroupID"></param>
        /// <returns></returns>
        public static async Task<List<long>> GetShopIDList(long? ShopGroupID)
        {
            List<long> shopIDList = null;
            if (ShopGroupID.HasValue)
            {
                var shopGroup = await SalesShopGroupBusiness.GetByIDAsync(ShopGroupID.Value);
                if (shopGroup != null)
                {
                    shopIDList = shopGroup.ShopIDLists;
                }
            }
            return shopIDList;
        }

    }
}
