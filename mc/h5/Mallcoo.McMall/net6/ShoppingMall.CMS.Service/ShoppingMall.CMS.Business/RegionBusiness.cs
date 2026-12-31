using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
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

        RegionRepository RegionRepositoryRep
        {
            get { return RepositoryContainer.Resolve<RegionRepository>(); }
        }


        private RegionBusiness()
        {

        }


        public Result<RegionDomain> Get(int depth, int parentID)
        {
            var result = new Result<RegionDomain>();
            try
            {
                var regionDomain = new RegionDomain();
                if (depth > 0)
                {
                    if (depth == 1)
                    {
                        regionDomain.Shens = this.RegionRepositoryRep.GetList(r => r.Depth == 1).ToList();
                    }
                    if (depth == 2)
                    {
                        if (parentID > 0)
                        {
                            regionDomain.Shens = this.RegionRepositoryRep.GetList(r => r.Depth == 2 && r.ParentID == parentID).ToList();
                        }
                        else
                        {
                            regionDomain.Shens = this.RegionRepositoryRep.GetList(r => r.Depth == 2).ToList();
                        }
                    }
                    if (depth == 3)
                    {
                        if (parentID > 0)
                        {
                            regionDomain.Qus = this.RegionRepositoryRep.GetList(r => r.Depth == 3 && r.ParentID == parentID).ToList();
                        }
                        else
                        {
                            regionDomain.Qus = this.RegionRepositoryRep.GetList(r => r.Depth == 3).ToList();
                        }
                    }
                    if (depth == 4)
                    {
                        if (parentID > 0)
                        {
                            regionDomain.Towns = this.RegionRepositoryRep.GetList(r => r.Depth == 4 && r.ParentID == parentID).ToList();
                        }
                        else
                        {
                            //regionDomain.Towns = this.RegionRepositoryRep.GetList(r => r.Depth == 4).ToList();//数据量太多，不建议一次性全部返回
                        }
                    }
                }
                else
                {
                    if (parentID > 0)
                    {
                        var item = this.RegionRepositoryRep.Get(parentID);
                        if (item.Depth == 1)
                        {
                            regionDomain.Shens = this.RegionRepositoryRep.GetList(r => r.Depth == 2 && r.ParentID == parentID).ToList();
                        }
                        if (item.Depth == 2)
                        {
                            regionDomain.Qus = this.RegionRepositoryRep.GetList(r => r.Depth == 3 && r.ParentID == parentID).ToList();
                        }
                        if (item.Depth == 3)
                        {
                            regionDomain.Towns = this.RegionRepositoryRep.GetList(r => r.Depth == 4 && r.ParentID == parentID).ToList();
                        }
                    }
                    else
                    {
                        var all = this.RegionRepositoryRep.GetList(null).ToList();
                        regionDomain.Shens = all.Where(r => r.Depth == 1).ToList();
                        regionDomain.Shis = all.Where(r => r.Depth == 2).ToList();
                        regionDomain.Qus = all.Where(r => r.Depth == 3).ToList();
                        //regionDomain.Towns = all.Where(r => r.Depth == 4).ToList();//数据量太大，不建议一次性返回
                    }
                }
                result.Data = regionDomain;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        public Result<RegionDomain> GetByIDs(string ids)
        {
            var result = new Result<RegionDomain>() { Data = new RegionDomain() };
            try
            {
                if (!string.IsNullOrWhiteSpace(ids))
                {
                    var arr = ids.Split(',').Select(r => Convert.ToInt32(r)).ToList();
                    if (arr.Count > 0)
                    {
                        var regions = this.RegionRepositoryRep.GetList(r => arr.Contains(r.ID)).ToList();
                        var region = regions.FirstOrDefault();
                        if (region.Depth == 1)
                        {
                            var shis = this.RegionRepositoryRep.GetList(r => r.Depth == 2 && r.ParentID == region.ID).ToList();
                            result.Data.Shens.Add(region);
                            result.Data.Shis.AddRange(shis);
                        }
                        if (region.Depth == 2)
                        {
                            var shen = this.RegionRepositoryRep.Get(region.ParentID);
                            var shis = this.RegionRepositoryRep.GetList(r => r.ParentID == region.ParentID && r.Depth == 2).ToList();
                            result.Data.Shens.Add(shen);
                            result.Data.Shis.AddRange(shis);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        public Result<RegionDomainDT> GetBySelectForDT(string ids)
        {
            var result = new Result<RegionDomainDT>() { Data = new RegionDomainDT() };
            try
            {
                if (!string.IsNullOrWhiteSpace(ids))
                {
                    var arr = ids.Split(',').Select(r => Convert.ToInt32(r)).ToList();
                    if (arr.Count > 0)
                    {
                        var regions = this.RegionRepositoryRep.GetList(r => arr.Contains(r.ID)).ToList();

                        var province = regions.Where(x => x.Depth == 1).FirstOrDefault();
                        var cities = regions.Where(x => x.Depth == 2).ToList();
                        var counties = regions.Where(x => x.Depth == 3).ToList();

                        //1.说明仅选择了省，未选择市区
                        if (province != null)
                        {
                            var shis = this.RegionRepositoryRep.GetList(r => r.Depth == 2 && r.ParentID == province.ID).ToList();
                            var qu= this.RegionRepositoryRep.GetList(r => r.Depth == 3 && r.ParentID == shis.FirstOrDefault().ID).ToList();
                            result.Data.Shens.Add(province);
                            result.Data.Shis.AddRange(shis);
                            result.Data.Qus.AddRange(qu);
                            result.Data.SelectProvinceID = province.ID;
                            result.Data.SelectProvinceName = province.Name;
                            return result;
                        }

                        var selectCityIds = counties.Select(x => x.ParentID).ToList();
                        selectCityIds.AddRange(cities.Select(x => x.ID).ToList());
                        selectCityIds = selectCityIds.Distinct().ToList();
                        var selectCities = this.RegionRepositoryRep.GetList(r => selectCityIds.Contains(r.ID)).ToList();

                        List<SelectCity> selectCityList = new List<SelectCity>();
                        foreach (var selectCity in selectCities)
                        {
                            SelectCity selectCityItem = new SelectCity()
                            {
                                ID = selectCity.ID,
                                Name = selectCity.Name
                            };

                            var selectCounties = counties.Where(x => x.ParentID == selectCity.ID).ToList();
                            if (selectCounties.Count > 0)
                            {
                                List<SelectCounty> selectCountylist = new List<SelectCounty>();
                                foreach (var selectCounty in selectCounties)
                                {
                                    SelectCounty selectCountyItem = new SelectCounty()
                                    {
                                        ID = selectCounty.ID,
                                        Name = selectCounty.Name
                                    };
                                    selectCountylist.Add(selectCountyItem);
                                }
                                selectCityItem.SelectCountyList = selectCountylist;
                            }

                            selectCityList.Add(selectCityItem);
                        }
                        
                       
                        var defaultProvice = this.RegionRepositoryRep.Get(x => x.Depth == 1 && x.ID == selectCities.FirstOrDefault().ParentID);
                        var defaultCitis = this.RegionRepositoryRep.GetList(r => r.Depth == 2 && r.ParentID == defaultProvice.ID).ToList();
                        var defaultCounties = this.RegionRepositoryRep.GetList(r => r.Depth == 3 && r.ParentID == selectCities.FirstOrDefault().ID).ToList();

                        result.Data.Shens.Add(defaultProvice);
                        result.Data.Shis.AddRange(defaultCitis);
                        result.Data.Qus.AddRange(defaultCounties);
                        result.Data.SelectProvinceID = defaultProvice.ID;
                        result.Data.SelectProvinceName = defaultProvice.Name;
                        result.Data.SelectedCityList = selectCityList;
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
    }
}
