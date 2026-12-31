using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 保存资质接口入参
    /// </summary>
    public class SaveQualifyRequest
    {
        public long MallId { get; set; }

        public long ShopId { get; set; }

        /// <summary>
        /// 资质类型
        /// </summary>
        public QualifyType Type { get; set; }

        /// <summary>
        /// 是否开启前端展示
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 资质内容
        /// </summary>
        public string Desc { get; set; }
    }
}
