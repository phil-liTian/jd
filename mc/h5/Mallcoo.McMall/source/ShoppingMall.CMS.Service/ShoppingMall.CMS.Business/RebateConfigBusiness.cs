using Mall.Entity;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class RebateConfigBusiness
    {
        #region GetInstance

        private static Lazy<RebateConfigBusiness> _instance = new Lazy<RebateConfigBusiness>(() => new RebateConfigBusiness());
        public static RebateConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        RebateConfigRepository RebateConfigRep
        {
            get { return RepositoryContainer.Resolve<RebateConfigRepository>(); }
        }

        /// <summary>
        ///根据商户ID列表，获取所有的配置
        /// </summary>
        /// <param name="shopIDs"></param>
        /// <returns></returns>
        public Result<List<RebateConfig>> GetByShopIDs(List<long> shopIDs)
        {
            var result = new Result<List<RebateConfig>>();

            result.Data = RebateConfigRep.GetList(x => shopIDs.Contains(x.ShopID));

            return result;
        }

        /// <summary>
        /// 获取商户的分账比例配置
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public Result<RebateConfig> GetByShopID(long mallID,long shopID)
        {
            var result = new Result<RebateConfig>();

            result.Data = RebateConfigRep.Get(x =>x.MallID==mallID && x.ShopID==shopID && x.Status==Mallcoo.Lib.Enum.Status.Normal);

            return result;
        }

        /// <summary>
        /// 新增或者编辑分账配置
        /// </summary>
        /// <param name="entity"></param>
        public Result AddOrUpdate(RebateConfig entity)
        {
            //编辑
            if (entity.ID>0)
            {
                RebateConfigRep.FindOneAndUpdate(x => x.ID == entity.ID, u => u.Set(x => x.ShopID, entity.ShopID)
                                .Set(x => x.MallID, entity.MallID)
                                .Set(x => x.RebateRateList, entity.RebateRateList));
            }
            //新增
            else
            {
                RebateConfigRep.Insert(entity);
            }

            return new Result();
        }

        /// <summary>
        /// 新增一条猫酷账号
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result AddOrUpdateMallcooAccount(RebateConfig entity)
        {
            //编辑
            if (entity.ID > 0)
            {
                RebateConfigRep.FindOneAndUpdate(x => x.ID == entity.ID, u => u.Set(x => x.RebateRateList, entity.RebateRateList));
            }
            //新增
            else
            {
                RebateConfigRep.Insert(entity);
            }

            return new Result();
        }
    }
}
