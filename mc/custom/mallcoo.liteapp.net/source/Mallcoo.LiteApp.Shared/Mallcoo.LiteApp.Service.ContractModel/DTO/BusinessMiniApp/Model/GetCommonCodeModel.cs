using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取通用码相关信息
    /// </summary>
    public class GetCommonCodeModel
    {
        /// <summary>
        /// 转换出来的链接规则
        /// </summary>
        public List<GetCommonCodeUrlResponseModel> GetCommonCodeUrlResponseModels { get; set; }

        /// <summary>
        /// 通用地址
        /// </summary>
        public string CommonUrl { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetCommonCodeUrlResponseModel
    {
        /// <summary>
        /// 请保证key不重复
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 通用码链接
        /// </summary>
        public string Url { get; set; }
    }
}
