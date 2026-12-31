using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分账配置管理
    /// </summary>
    public class RebateConfigController : BaseApiController
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckPermission(PermissionType.RebateConfig)]
        [CheckUltraVires]
        public Result<RebateConfig> Get(long mallId, long shopId)
        {
            return RebateConfigBusiness.GetInstance.GetByShopID(mallId, shopId);
        }

        /// <summary>
        /// 保存实体
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.RebateConfig)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddOrUpdate(RebateConfig m)
        {
            Result result = new Result();

            #region 基础数据校验
            if (m.ShopID <= 0 || m.MallID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = CodeEnum.ParamError.GetDescription();
                return result;
            }

            #endregion

            m.UpdateTime = DateTime.Now;
            m.Updator = CurrentCMSUser.Name;
            m.UpdatorID = CurrentCMSUser.ID;
            if (m.ID == 0)
            {
                m.CreateTime = DateTime.Now;
                m.Creator = CurrentCMSUser.Name;
                m.CreatorID = CurrentCMSUser.ID;
            }

            return RebateConfigBusiness.GetInstance.AddOrUpdate(m);
        }

        /// <summary>
        /// 保存实体
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.RebateConfig)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddOrUpdateMallcooAccount(RebateConfig m)
        {
            Result result = new Result();

            #region 基础数据校验
            if (m.ShopID > 0 || m.MallID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = CodeEnum.ParamError.GetDescription();
                return result;
            }

            #endregion

            m.UpdateTime = DateTime.Now;
            m.Updator = CurrentCMSUser.Name;
            m.UpdatorID = CurrentCMSUser.ID;
            if (m.ID == 0)
            {
                m.CreateTime = DateTime.Now;
                m.Creator = CurrentCMSUser.Name;
                m.CreatorID = CurrentCMSUser.ID;
            }

            return RebateConfigBusiness.GetInstance.AddOrUpdate(m);
        }
    }
}
