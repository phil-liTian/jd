using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class StorePickUpConfigBusiness
    {
        #region GetInstance

        private static Lazy<StorePickUpConfigBusiness> _instance = new Lazy<StorePickUpConfigBusiness>(() => new StorePickUpConfigBusiness());
        public static StorePickUpConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        #region 仓储
        StorePickUpConfigRepository storePickUpConfigRep=> RepositoryContainer.Resolve<StorePickUpConfigRepository>();
        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();
        #endregion
        /// <summary>
        /// 根据ID集合获取自提信息
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        public List<StorePickUpConfigBModel> GetListByIds(IEnumerable<long> Ids,bool filterDel=false) {
            var query = storePickUpConfigRep.GetList(o =>Ids.Contains(o.ID));
            if (query == null || query.Count == 0)
            {
                return new List<StorePickUpConfigBModel>();
            }
            if (filterDel) {
                query = query.Where(x => x.Status != Mc.Mall.Enum.Status.Deleted).ToList();
            }
            var pids = query.Select(o => (int)o.ProvinceID);
            var cids = query.Select(o => (int)o.CityID);
            var aids = query.Select(o => (int)o.DistrictID);
            var regionList = regionRep.GetList(o => pids.Contains(o.ID) || cids.Contains(o.ID) || aids.Contains(o.ID));
            var list = from a in query
                       join p in regionList on a.ProvinceID equals p.ID
                       join c in regionList on a.CityID equals c.ID
                       join d in regionList on a.DistrictID equals d.ID
                       select new StorePickUpConfigBModel
                       {
                           ID = a.ID,
                           PID = p.ID,
                           PText = p.Name,
                           CID = c.ID,
                           CText = c.Name,
                           AID = d.ID,
                           AText = d.Name,
                           Address = a.Address,
                           Latitude = a.Latitude,
                           Longitude=a.Longitude,
                       };

            return list.ToList();
        }
    }
}
