using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 定制商品活动
    /// </summary>
    public class CustomActivityBusiness
    {
        #region GetInstance
        private static Lazy<CustomActivityBusiness> _instance = new Lazy<CustomActivityBusiness>(() => new CustomActivityBusiness());

        public static CustomActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 定制单
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 商品定制活动规则配置表 -  仓储
        /// </summary>
        CustomConfigRepository CustomConfRep => RepositoryContainer.Resolve<CustomConfigRepository>();


        #endregion


        /// <summary>
        /// 获取定制商品活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public List<CustomActivity> GetAct(long mallID)
        {
            var filter = CustomActivityRepository.Filter.Where(x => x.MallID == mallID  && x.Status == Status.Normal && x.IsOnline);
            var project = CustomActivityRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return customActivityRep.GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取定制商品活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public CustomActivity GetAct(long mallID,long productID) {
            var filter = CustomActivityRepository.Filter.Where(x => x.MallID == mallID && x.ProductID == productID && x.Status == Status.Normal && x.IsOnline);
            var project = CustomActivityRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x=>x.UpdateTime).Exclude(x=>x.Updator).Exclude(x=>x.UpdatorID).Exclude(x=>x.Status);
          return  customActivityRep.Get(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取定制商品活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public List<CustomActivity> GetAct(long mallID, List<long> productIds)
        {
            var filter = CustomActivityRepository.Filter.Where(x => x.MallID == mallID && productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.IsOnline);
            var project = CustomActivityRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return customActivityRep.GetList(filter: filter, projection: project);
        }


        /// <summary>
        /// 获取定制相关配置
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public List<CustomConfig> GetConfigByType(long actId, List<CustomConfigType> types)
        {
            var filter = CustomConfigRepository.Filter.Where(x => x.ActID == actId && types.Contains(x.Type) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = CustomConfigRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status);
            return CustomConfRep.GetList(filter: filter, projection: project);
        }
    }
}
