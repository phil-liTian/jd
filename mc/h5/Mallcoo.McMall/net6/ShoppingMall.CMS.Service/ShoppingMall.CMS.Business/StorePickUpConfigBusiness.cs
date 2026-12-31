using MallCoo.Framework.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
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
        StorePickUpConfigRepository storePickUpConfigRep => RepositoryContainer.Resolve<StorePickUpConfigRepository>();
        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取自提地址列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public List<StorePickUpConfigResponse> GetList(long mallID, long shopID, long groupID = 0)
        {

            List<StorePickUpConfig> query = new List<StorePickUpConfig>();
            if (groupID > 0)
            {
                query = storePickUpConfigRep.GetList(o => o.GroupID == groupID && o.Status == Mc.Mall.Enum.Status.Normal, sortExp: o => o.CreateTime, sortType: SortType.Ascending);
            }
            else
            {
                query = storePickUpConfigRep.GetList(o => o.MallID == mallID && o.ShopID == shopID && o.Status == Mc.Mall.Enum.Status.Normal, sortExp: o => o.CreateTime, sortType: SortType.Ascending);
            }
            if (query == null || query.Count == 0)
            {
                return new List<StorePickUpConfigResponse>();
            }
            var pids = query.Select(o => (int)o.ProvinceID);
            var cids = query.Select(o => (int)o.CityID);
            var aids = query.Select(o => (int)o.DistrictID);
            var regionList = regionRep.GetList(o => pids.Contains(o.ID) || cids.Contains(o.ID) || aids.Contains(o.ID));
            var list = from a in query
                       join p in regionList on a.ProvinceID equals p.ID
                       join c in regionList on a.CityID equals c.ID
                       join d in regionList on a.DistrictID equals d.ID
                       select new StorePickUpConfigResponse
                       {
                           ID = a.ID,
                           PID = p.ID,
                           PText = p.Name,
                           CID = c.ID,
                           CText = c.Name,
                           AID = d.ID,
                           AText = d.Name,
                           Address = a.Address,
                           Latitude=a.Latitude,
                           Longitude=a.Longitude,
                       };

            return list.ToList();
        }

        #endregion

        #region 保存数据

        /// <summary>
        /// 自提自提保存
        /// </summary>
        /// <param name="request"></param>
        public void Save(StorePickUpConfigRequest request)
        {
            var m = new StorePickUpConfig();
            if (request.ID != 0)
            {
                m = storePickUpConfigRep.Get(o => o.ID == request.ID);
                if (m == null)
                {
                    throw new Exception("参数有误");
                }
            }
            else
            {
                m.CreateTime = DateTime.Now;
                m.Creator = request.Operator;
                m.CreatorID = request.OperateID;
            }
            m.UpdateTime = DateTime.Now;
            m.Updator = request.Operator;
            m.UpdatorID = request.OperateID;

            m.MallID = request.MallID;
            m.ShopID = request.ShopID;
            m.GroupID = request.GroupID;
            m.ProvinceID = request.PID;
            m.CityID = request.CID;
            m.DistrictID = request.AID;
            m.Address = request.Address;
            m.Latitude = request.Latitude;
            m.Longitude = request.Longitude;
            m.Status = Mc.Mall.Enum.Status.Normal;
            if (request.ID == 0)
            {
                storePickUpConfigRep.InsertOne(m);
            }
            else
            {
                storePickUpConfigRep.UpdateOne(o => o.ID == m.ID, m);
            }

        }

        #endregion


        /// <summary>
        /// 根据ID集合获取自提信息
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        public List<StorePickUpConfigResponse> GetListByIds(IEnumerable<long> Ids)
        {
            var query = storePickUpConfigRep.GetList(o => Ids.Contains(o.ID));
            if (query == null || query.Count == 0)
            {
                return new List<StorePickUpConfigResponse>();
            }
            var pids = query.Select(o => (int)o.ProvinceID);
            var cids = query.Select(o => (int)o.CityID);
            var aids = query.Select(o => (int)o.DistrictID);
            var regionList = regionRep.GetList(o => pids.Contains(o.ID) || cids.Contains(o.ID) || aids.Contains(o.ID));
            var list = from a in query
                       join p in regionList on a.ProvinceID equals p.ID
                       join c in regionList on a.CityID equals c.ID
                       join d in regionList on a.DistrictID equals d.ID
                       select new StorePickUpConfigResponse
                       {
                           ID = a.ID,
                           PID = p.ID,
                           PText = p.Name,
                           CID = c.ID,
                           CText = c.Name,
                           AID = d.ID,
                           AText = d.Name,
                           Address = a.Address
                       };

            return list.ToList();
        }

        /// <summary>
        /// 删除自提配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pickUpConfigID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result DelPickUpConfig(long groupId, long mallID, long pickUpConfigID, CMSUserSModel user)
        {
            if (groupId > 0)
            {
                storePickUpConfigRep.UpdateOne(x => x.GroupID == groupId && x.ID == pickUpConfigID && x.Status == Mc.Mall.Enum.Status.Normal, x => x
               .Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
               .Set(t => t.UpdateTime, DateTime.Now)
               .Set(t => t.Updator, user.NickName)
               .Set(t => t.UpdatorID, user.ID));
            }
            else
            {
                storePickUpConfigRep.UpdateOne(x => x.MallID == mallID && x.ID == pickUpConfigID && x.Status == Mc.Mall.Enum.Status.Normal, x => x
                .Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, user.NickName)
                .Set(t => t.UpdatorID, user.ID));
            }
            return new Result();
        }
    }
}
