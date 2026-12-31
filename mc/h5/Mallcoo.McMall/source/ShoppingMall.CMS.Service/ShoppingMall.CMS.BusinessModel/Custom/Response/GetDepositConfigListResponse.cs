using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetDepositConfigListResponse
    {

        /// <summary>
        /// 寄存配置集合
        /// </summary>
        public List<DepositConfigListViewDto> DepositConfigDtos { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount;

        public GetDepositConfigListResponse()
        {
            TotalCount = 0;
            this.DepositConfigDtos = new List<DepositConfigListViewDto>();
        }
    }
}
