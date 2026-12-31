using Mc.Mall.Enum;
using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    /// <summary>
    /// 维保信息
    /// </summary>
    public class MaintenanceController : BaseApiController
    {
        private MaintenanceService mainSer = new MaintenanceService();

        #region 通过商场ID查询该商场的维保信息
        /// <summary>
        /// 通过商场ID查询该商场的维保信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> GetByMallID(long mallId)
        {
            var result = new ResponseModel<bool>();
            result.Code = Code.CodeEnum.Success;
            result.Data = true;
            //var maintenanceEn = mainSer.GetByMallID(mallId: mallId);
            //if (maintenanceEn != null)
            //{
            //    //判断是否是非正常状态【强制停用、已停用、已延期且已过期】
            //    //if (maintenanceEn.IsForcedDisuse ||
            //    //    (maintenanceEn.Status & MaintenanceStatus.Deactivated) == MaintenanceStatus.Deactivated ||
            //    //    ((maintenanceEn.Status & MaintenanceStatus.Expired) == MaintenanceStatus.Expired && maintenanceEn.IsEmergencyDelay==false) ||
            //    //    ((maintenanceEn.Status & MaintenanceStatus.Expired) == MaintenanceStatus.Expired && maintenanceEn.IsEmergencyDelay == true) &&
            //    //    maintenanceEn.EndTime<=DateTime.Now || (!maintenanceEn.IsNotRelationStartTime && maintenanceEn.StartTime>=DateTime.Now))
            //    //{
            //    //    result.Data = false;
            //    //}
            //    if (maintenanceEn.IsForcedDisuse ||  // 强制停用
            //       (maintenanceEn.Status & MaintenanceStatus.Deactivated) == MaintenanceStatus.Deactivated ||   // 状态为已停用
            //       (!((maintenanceEn.Status & MaintenanceStatus.None) == MaintenanceStatus.None) && maintenanceEn.EndTime <= DateTime.Now) // 非空缺状态下 已过期都不能使用
            //                                                                                                                               //((maintenanceEn.Status & MaintenanceStatus.Expired) == MaintenanceStatus.Expired && maintenanceEn.IsEmergencyDelay == false) || // 已过期并且没开启紧急延期
            //                                                                                                                               //((maintenanceEn.Status & MaintenanceStatus.Expired) == MaintenanceStatus.Expired && maintenanceEn.IsEmergencyDelay == true && maintenanceEn.EndTime<=DateTime.Now) || // 已过期并且开启了紧急延期 且 结束时间到了
            //                                                                                                                               //((maintenanceEn.Status & MaintenanceStatus.WaitAudit) == MaintenanceStatus.WaitAudit && maintenanceEn.EndTime <= DateTime.Now) || // 已审核状态 且时间到期了
            //                                                                                                                               //((maintenanceEn.Status & MaintenanceStatus.Normal) == MaintenanceStatus.Normal && maintenanceEn.EndTime <= DateTime.Now) || // 已审核状态 且时间到期了
            //                                                                                                                               //(!maintenanceEn.IsNotRelationStartTime && maintenanceEn.StartTime >= DateTime.Now) 
            //       )
            //    {
            //        result.Data = false;
            //    }

            //}
            var checkMaintrequest = new Mallcoo.PMS.Contract.Request.GetMaintRequest();
            checkMaintrequest.MallID = mallId;
            checkMaintrequest.ProdCode = "XTSCOMS";
            var checkMaintResult = Mallcoo.PMS.Client.APIClient.GetInstance.Check(checkMaintrequest);
            if (checkMaintResult != null &&
                (int)checkMaintResult.Code == 1 &&
                checkMaintResult.Data != null &&
                (int)checkMaintResult.Data.BizCode == 1)
            {
                result.Code = Code.CodeEnum.Success;
                result.Data = true;
            }
            else
            {
                result.Code = Code.CodeEnum.MallMaintenanceError;
                result.Data = false;
            }
            return result;
        }
        #endregion

    }
}
