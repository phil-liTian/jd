using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class RegionDomain
    {
        public List<Region> Shens { get; set; }

        public List<Region> Shis { get; set; }

        public List<Region> Qus { get; set; }

        public List<Region> Towns { get; set; }

        public RegionDomain()
        {
            this.Shens = new List<Region>();
            this.Shis = new List<Region>();
            this.Qus = new List<Region>();
            this.Towns = new List<Region>();
        }
    }

    /// <summary>
    /// 用于运费模板的省市区选择
    /// </summary>
    public class RegionDomainDT
    {
        public List<Region> Shens { get; set; }

        public List<Region> Shis { get; set; }

        public List<Region> Qus { get; set; }

        public long SelectProvinceID { set; get; }

        public string SelectProvinceName { get; set; }

        public List<SelectCity> SelectedCityList { get; set; }

        public RegionDomainDT()
        {
            this.Shens = new List<Region>();
            this.Shis = new List<Region>();
            this.Qus = new List<Region>();
            SelectedCityList = new List<SelectCity>();
        }

    }

    public class SelectCity
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public List<SelectCounty> SelectCountyList { get; set; }

        public SelectCity()
        {
            SelectCountyList = new List<SelectCounty>();
        }

    }

    public class SelectCounty
    {
        public long ID { get; set; }

        public string Name { get; set; }
    }    
}
