using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Param
{
    public class GetShopListParam:BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public int? FloorID { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }

        /// <summary>
        /// 一级业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 按关键字搜索
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 获取数量
        /// </summary>
        public int Count = 20;

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex =1;

        /// <summary>
        /// 页大小
        /// </summary>
        public int? PageSize;

    }
}
