using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Agreement;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///商户协议
    /// </summary>
    public class MallAgreementController : BaseApiController
    {
        #region 查询
        /// <summary>
        /// 获取商场协议
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.MallAgreenmentConfig)]
        [CheckUltraVires]
        public Result<MallAgreement> GetInfo(long mallId)
        {
            return MallAgreementBusiness.GetInstance.GetInfo(mallId);
        }

        #endregion

        #region 保存数据
        /// <summary>
        /// 保存协议
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallAgreenmentConfig)]
        [HttpPost]
        [CheckUltraVires]
        public Result<long> Save(MallAgreement model)
        {
            if (model.ID == 0)
            {
                model.CreateTime = DateTime.Now;
                model.Creator = CurrentCMSUser.Name;
                model.CreatorID = CurrentCMSUser.ID;
            }
            model.UpdateTime = DateTime.Now;
            model.Updator = CurrentCMSUser.Name;
            model.UpdatorID = CurrentCMSUser.ID;
            return MallAgreementBusiness.GetInstance.SaveModel(model);
        }
        /// <summary>
        /// 保存用户点击记录
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result SetRecord(MallAgreement m)
        {
            return MallAgreementBusiness.GetInstance.SetRecord(m.MallID, m.Records.FirstOrDefault(), CurrentCMSUser);
        }

        #endregion
    }
}