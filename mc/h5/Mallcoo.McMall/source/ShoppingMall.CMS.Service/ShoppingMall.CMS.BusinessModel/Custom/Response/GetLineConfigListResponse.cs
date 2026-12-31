using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 产线配置返回
    /// </summary>
    public class GetLineConfigListResponse
    {
        /// <summary>
        /// 产线配置集合
        /// </summary>
        public List<GetLineConfigListDto> LineConfigDtos { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount;
        /// <summary>
        /// 无参构造
        /// </summary>
        public GetLineConfigListResponse()
        {
            LineConfigDtos = new List<GetLineConfigListDto>();
            TotalCount = 0;
        }
    }
}
