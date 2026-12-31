using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Response
{
    /// <summary>
    /// 获取省市区数据
    /// </summary>
    public class GetRegionDTO
    {
        /// <summary>
        /// 省
        /// </summary>
        public List<RegionSModel> ProvinceList { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public List<RegionSModel> CityList { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        public List<RegionSModel> CountyList { get; set; }

        /// <summary>
        /// 乡镇、街道
        /// </summary>
        public List<RegionSModel> TownList { get; set; }
    }


    /// <summary>
    /// 省市区
    /// </summary>
    public class RegionSModel {

        /// <summary>
        /// 主键
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }

    }
}
