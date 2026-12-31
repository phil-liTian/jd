using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.DataSync;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ZoINa;
using Mc.Custom.Entity.DataSync;
using Mc.Custom.Entity.LD;
using Mc.MVip.Contract.Model;
using MongoDB.Repository;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ZoINaSyncController : BaseController<ZoINaDataSyncService>
    {

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ProjectDataSync()
        {
            //await baseBusiness.ProjectDataSync();
            //return new ResponseModel();
            return await DoService(baseBusiness.ProjectDataSync);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CommercialDataSync()
        {
            //await baseBusiness.CommercialDataSync();
            //return new ResponseModel();
            return await DoService(baseBusiness.CommercialDataSync);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ShopDataSync()
        {
            //await baseBusiness.ShopDataSync();
            //return new ResponseModel();
            return await DoService(baseBusiness.ShopDataSync);
        }

        [HttpPost]
        public async Task<ResponseModel> UpdateShopDataStatus()
        {
            //await baseBusiness.UpdateShopDataStatus();
            //return new ResponseModel();
            return await DoService(baseBusiness.UpdateShopDataStatus);
        }
        #region 中南集团SSO
        /// <summary>
        /// 组织信息同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncOrganizations(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await DoService(baseBusiness.SyncOrganizations);
        }

        /// <summary>
        /// 同步岗位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncPosition(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await DoService(baseBusiness.SyncPosition);
        }
        /// <summary>
        /// 同步人员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncEmployee(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await DoService(baseBusiness.SyncEmployee);
        }

        /// <summary>
        /// 人员关系同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncEmployeeRelationShip(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await DoService(baseBusiness.SyncEmployeeRelationShip);
        }


        /// <summary>
        /// 初始化同步的时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> InitRelationShipTime(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await DoService(baseBusiness.InitRelationShipTime);
        }
        #endregion
    }

}