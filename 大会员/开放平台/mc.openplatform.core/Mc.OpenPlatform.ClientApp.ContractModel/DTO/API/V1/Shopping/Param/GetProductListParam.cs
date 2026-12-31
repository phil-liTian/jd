using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param
{
    /// <summary>
    /// 获取商品列表接口 入参
    /// </summary>
    public class GetProductListParam
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long CategoryId { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        public GetProductListParam()
        {
            PageIndex = 1;
            PageSize = 20;
        }
    }
}
