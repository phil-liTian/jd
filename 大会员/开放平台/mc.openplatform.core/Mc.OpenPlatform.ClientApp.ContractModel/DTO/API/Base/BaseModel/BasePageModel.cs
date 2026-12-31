using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API
{
    /// <summary>
    /// 基础分页回参
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BasePageModel<T>
    {
        /// <summary>
        /// 总数
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 当前查询返回
        /// </summary>
        public List<T> DataList { get; set; }

        public BasePageModel()
        {
            DataList = new List<T>();
        }
    }
}
