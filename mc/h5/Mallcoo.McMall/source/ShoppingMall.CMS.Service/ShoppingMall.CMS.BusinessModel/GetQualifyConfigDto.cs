using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取资质 信息 接口出参
    /// </summary>
    public class GetQualifyConfigDto
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 是否开启前端展示
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 资质内容
        /// </summary>
        public string Desc { get; set; }


        public GetQualifyConfigDto() { }

        public GetQualifyConfigDto(long mallId,long shopId) {
            this.MallId = mallId;
            this.ShopId = shopId;
        }
    }
}
