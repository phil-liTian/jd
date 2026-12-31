using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MPUser
{
    public class SearchUserParam : BaseParam
    {
        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 搜索数量，默认10个
        /// </summary>
        public int SearchCount { get; set; } = 10;
    }
}
