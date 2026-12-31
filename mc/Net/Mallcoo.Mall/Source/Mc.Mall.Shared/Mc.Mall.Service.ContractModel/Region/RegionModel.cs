using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    public class RegionInfoModel: ResponseModel<List<RegionModel>>
    {

    }

    /// <summary>
    /// 返回数据
    /// </summary>
    public class RegionModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 父类ID
        /// </summary>
        public long ParentID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }
        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }
        /// <summary>
        /// 是否是否已开发（Depth=2）
        /// </summary>
        public bool HasDeveloped;
        /// <summary>
        /// 是否是热门城市（Depth=2）
        /// </summary>
        public bool IsHot;
    }
    public class SearchRegionRequest : RequestModel
    {

        public string provinceName { get; set; }

        public string cityName { get; set; }

        public string dintinctName { get; set; }
    }

    public class SearchRegionResponse
    {
        public string provinceCode { get; set; }
        public string provinceName { get; set; }
        public string cityCode { get; set; }
        public string cityName { get; set; }
        public string dintinctCode { get; set; }
        public string dintinctName { get; set; }
    }
}
