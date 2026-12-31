using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Mall.Controllers.V1
{
    /// <summary>
    /// 商场-楼层
    /// </summary>
    [Route("Mall/Floor/v1")]
    public class FloorController : BaseController
    {
        /// <summary>
        /// 获取楼层列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/List/")]
        public async Task<APIResponse> GetList()
        {
            return null;
        }
    }
}
