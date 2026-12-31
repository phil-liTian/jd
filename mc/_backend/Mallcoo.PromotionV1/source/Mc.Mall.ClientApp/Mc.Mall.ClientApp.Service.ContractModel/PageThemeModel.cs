using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class PageThemeModel
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 皮肤code：1是默认皮肤1，2是默认皮肤2，依此3、4，x是自定义皮肤
        /// </summary>
        public string ThemeCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ThemeCssURL { get; set; }
    }

    public class PageThemeRequest : RequestModel
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class PageThemeResponse : ResponseModel<PageThemeModel>
    { 
    }
}
