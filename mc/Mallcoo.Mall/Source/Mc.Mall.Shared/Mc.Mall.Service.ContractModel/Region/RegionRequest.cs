using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 省市区入参
    /// </summary>
    public class RegionRequest : RequestModel
    {
        /// <summary>
        /// 省市区ID
        /// </summary>
        public long ID { get; set; }
    }

    /// <summary>
    /// 省市区父类ID查询入参
    /// </summary>
    public class GetRegionSubSetRequest:RequestModel
    {
        /// <summary>
        /// 父级ID【0:查询所有父类，其他查询对应子类】
        /// </summary>
        public long ParentID { get; set; }
    }

    public class GetRegionListRequest : RequestModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }
    }

}
