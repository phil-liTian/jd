using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 图形验证码
    /// </summary>
    public class GraphicVcodeCModel
    {
        /// <summary>
        /// 图片
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// Keyword
        /// </summary>
        public string Keyword { get; set; }
    }

    public class GetGraphicVcodeResponse : ResponseModel<GraphicVcodeCModel>
    {

    }
}
