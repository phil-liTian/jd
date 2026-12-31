using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 绿地定制
    /// </summary>
    public class LDController : BaseController<LDService>
    {
        /// <summary>
        /// 商户同步(废弃)
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> LD_ShopSyncJob()
        {
            return await DoService(baseBusiness.LD_ShopSyncJob);
        }

        /// <summary>
        /// 绿地销售数据/商户数据重新同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> LD_RetryDataSyncJob()
        {
            DataSyncService.ShopRetrySyncJob();
            return await DoService(baseBusiness.LD_RetrySalesDataSyncJob);
        }

        /// <summary>
        /// 绿地销售数据同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SalesDataSyncJob()
        {
            return await DoService(baseBusiness.LD_SalesDataSyncJob);
        }
    }
}
