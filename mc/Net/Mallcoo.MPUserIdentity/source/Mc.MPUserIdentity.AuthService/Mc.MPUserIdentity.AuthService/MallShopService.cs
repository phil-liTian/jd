using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 商场商家Service
    /// </summary>
    public class MallShopService
    {

        #region 仓储
        /// <summary>
        /// 集团
        /// </summary>
        MallGroupRepo mallgroupRepo
        {
            get { return RepositoryContainer.Resolve<MallGroupRepo>(); }
        }
        /// <summary>
        /// 商场
        /// </summary>
        MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }
        /// <summary>
        /// 商家
        /// </summary>
        ShopRepo shopRepo
        {
            get { return RepositoryContainer.Resolve<ShopRepo>(); }
        }

        #endregion

        /// <summary>
        /// 查询商场或商户名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <returns></returns>
        public string GetNameByID(long mallID = 0, long shopID = 0)
        {
            if (mallID > 0)
            {
                var mallEntity = mallRepo.Get(mallID);
                return mallEntity != null ? mallEntity.Name : string.Empty;
            }
            if (shopID > 0)
            {
                var shopEntity = shopRepo.Get(shopID, x => new { x.Name });
                return shopEntity != null ? shopEntity.Name : string.Empty;
            }
            return string.Empty;
        }

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<string> GetNameByIDList(List<long> idList)
        {
            return mallRepo.GetNameByIDList(idList);
        }

        /// <summary>
        /// 根据ID集合查询查找商场
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetMallListByIDList(List<long> idList)
        {
            //return mallRepo.GetListByIds(idList);
            return mallRepo.GetMallListByIds(idList);
        }

        /// <summary>
        /// 根据ID查询查询商户
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Shop> GetShopListByIDList(List<long> idList)
        {
            return shopRepo.GetListByIds(idList);
        }

        /// <summary>
        /// 查询商户、商场、集团信息
        /// </summary>
        /// <param name="shopId">商场ID</param>
        /// <param name="mallId">商家ID</param>
        /// <param name="mgroupId">集团ID</param>
        /// <returns></returns>
        public PlatformModel GetPlatform(long? shopId, long? mallId, long? mgroupId)
        {
            PlatformModel model = new PlatformModel();
            if (shopId.HasValue && shopId.Value > 0)
            {
                var shopEntity = shopRepo.Get(shopId.Value, x => new { x.Name, x.MallID, x.Status });
                if (shopEntity != null)
                {
                    model.ShopName = shopEntity.Name;
                    model.ShopID = shopId.Value;
                    model.MallID = shopEntity.MallID;

                    var mallEntity = mallRepo.Get(model.MallID);
                    if (mallEntity != null)
                    {
                        model.MallName = mallEntity.Name;
                    }

                    model.IsMallEffective = true;
                    model.IsShopEffective = true;
                    if (shopEntity.Status != Mall.Enum.Status.Normal)
                    {
                        model.IsShopEffective = false;
                    }
                }
                else
                {
                    model.IsMallEffective = true;
                    model.IsShopEffective = false;
                }
            }
            else if (mallId.HasValue && mallId.Value > 0)
            {
                var mallEntity = mallRepo.Get(mallId.Value);
                if (mallEntity != null)
                {
                    model.MallName = mallEntity.Name;
                    model.MallID = mallId.Value;

                    model.IsShopEffective = true;
                    model.IsMallEffective = true;
                    if (mallEntity.Status != Mall.Enum.Status.Normal)
                    {
                        model.IsMallEffective = false;
                    }
                }
                else
                {
                    model.IsMallEffective = false;
                    model.IsShopEffective = false;
                }
            }
            else if (mgroupId.HasValue && mgroupId.Value > 0)
            {
                var mallgroupEntity = mallgroupRepo.Get(mgroupId.Value);
                if (mallgroupEntity != null)
                {
                    model.GroupID = mallgroupEntity.ID;
                    model.GroupName = mallgroupEntity.Name;
                    model.IsShopEffective = true;
                    model.IsMallEffective = true;
                }
                else
                {
                    model.IsShopEffective = false;
                    model.IsMallEffective = false;
                }
            }

            return model;
        }
    }
}
