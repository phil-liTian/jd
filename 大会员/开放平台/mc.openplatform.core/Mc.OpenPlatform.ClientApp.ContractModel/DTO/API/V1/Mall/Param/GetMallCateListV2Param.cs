using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param
{
    /// <summary>
    /// 获取业态入参
    /// </summary>
    public class GetMallCateListV2Param
    {
        /// <summary>
        /// 业态级别
        /// </summary>
        public int? Level { get; set; }

        /// <summary>
        /// 父级业态ID(code)
        /// </summary>
        public int? ParentID { get; set; }

        /// <summary>
        /// 页数 ，默认为1
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 分页大小，不填默认20
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
