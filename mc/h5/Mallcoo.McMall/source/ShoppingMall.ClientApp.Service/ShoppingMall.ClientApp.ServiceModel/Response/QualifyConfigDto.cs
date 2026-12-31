using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取资质接口返回出参
    /// </summary>
    public class QualifyConfigDto
    {
        /// <summary>
        /// 是否开启展示 资质
        /// </summary>
        public bool ShowQualify { get; set; }

        /// <summary>
        /// 资质内容
        /// </summary>
        public string Desc { get; set; }
    }
}
