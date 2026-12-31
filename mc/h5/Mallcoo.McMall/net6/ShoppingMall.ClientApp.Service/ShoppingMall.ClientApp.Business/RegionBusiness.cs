using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 区域
    /// </summary>
    public class RegionBusiness
    {
        #region GetInstance

        private static Lazy<RegionBusiness> _instance = new Lazy<RegionBusiness>(() => new RegionBusiness());
        public static RegionBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private RegionBusiness()
        { }

        #region

        RegionRepository RegionRep
        {
            get { return RepositoryContainer.Resolve<RegionRepository>(); }
        }


        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Region GetRegionByID(int id, int parentID = 0)
        {
            return RegionRep.Get(x => x.ID == id && x.ParentID == parentID);
        }

        /// <summary>
        /// 获取区域列表
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="type">0 全部 1 过滤港澳台以及海外</param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> GetRegionList(int parentId, int type=0)
        {
            return RegionRep.GetList(parentId,type).ToList();
        }

        /// <summary>
        /// 获取区域列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> GetRegionListByIds(IEnumerable<int> ids)
        {
            return RegionRep.GetListByIds(ids).ToList();
        }

        /// <summary>
        /// 根据名称获取省市区信息
        /// </summary>
        /// <param name="name"></param>
        /// <param name="depth"></param>
        /// <returns></returns>
        public Region GetByName(string name, int parentID, int depth)
        {
            return RegionRep.Get(x => x.Name == name && x.Depth == depth && x.ParentID == parentID);
        }

        /// <summary>
        /// 判断地址是否已经最深，从三级地址开始判断
        /// </summary>
        /// <param name="countyId"></param>
        /// <param name="townId"></param>
        /// <returns></returns>
        public bool VerifyIsDeepest(int countyId, int townId = 0)
        {
            var county = RegionRep.Get(x => x.ID == countyId);
            if (county == null)
            {
                return false;
            }
            var town = RegionRep.Get(x => x.ID == townId);
            var allTowns = GetRegionList(county.ID);

            if (town == null && allTowns.Count > 0)
            {
                return false;
            }

            return true;
        }


        /// <summary>
        /// 获取指定depth 之上的数据 不包括 海外
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> GetRegions(int depth, int[] specCity)
        {

            return RegionRep.GetRegions(depth, specCity);
        }

        /// <summary>
        /// 省市区按照名称搜索
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> Search(int depth, string keyword)
        {
            return RegionRep.Search(depth, keyword);
        }

        /// <summary>
        /// 获取指定depth 省市区
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> GetListByDepth(int depth)
        {
            return RegionRep.GetListByDepth(depth);
        }

        /// <summary>
        /// 定位根据经纬度获取省市区信息
        /// </summary>
        /// <returns></returns>
        public RegionDto GetLocation(GetLocationRequest request)
        {
            var location = GISService.GetInstance.InvokeLocat(request.Lat, request.Ing);
            if (location.status != 0)
            {
                return null;
            }
            var result = new RegionDto();
            result.Prce = location.result.ad_info.province;
            result.City = location.result.ad_info.city;
            result.Area = location.result.ad_info.district;
            result.PrceId = Convert.ToInt32(location.result.ad_info.adcode.Substring(0, 2) + "0000");
            result.CityId = Convert.ToInt32(location.result.ad_info.adcode.Substring(0, 4) + "00");
            result.AreaId = Convert.ToInt32(location.result.ad_info.adcode);
            return result;
        }
    }
}
