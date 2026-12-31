using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class OperationController : BaseApiController
    {
        /// <summary>
        /// 获取商场信息
        /// </summary>
        [HttpPost]
        public Task<ResponseModel> UpdateMaintenanceInfo()
        {
            return MallInfoService.UpdateMaintenanceInfo();
        }


    }
}
