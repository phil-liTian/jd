using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Config.MallAccount;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository.MongoDB.Config;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// MallConfig
    /// </summary>
    public class MallConfigController : BaseApiController
    {
        #region 修改商户在首页展示的配置信息
        /// <summary>
        /// 修改商户在首页展示的配置信息
        /// </summary>
        /// <param name="request">接口入参</param>
        [CheckPermission(PermissionType.ShopShowList)]
        [HttpPost]
        [CheckUltraVires]
        public Result UpdateShopShowSetting(UpdateShopShowSettingModel request)
        {
            request.Updater = CurrentCMSUser.Name;
            request.UpdaterID = CurrentCMSUser.ID;
            request.UpdaterTime = DateTime.Now;
            return MallConfigBusiness.GetInstance.UpdateShopShowSetting(request);
        }

        #endregion

        /// <summary>
        /// 根据MallID获取MallConfig
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result Get(long mallID)
        {
            return MallConfigBusiness.GetInstance.Get(mallID);
        }

        /// <summary>
        /// 保存更新MallConfig
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallConfigEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddUpdate(MallConfig model)
        {
            return MallConfigBusiness.GetInstance.AddUpdate(model, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取商场基础配置 以及 积分金额换算比率调整记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraVires]
        [CheckPermissions]
        public async Task<Result> GetMallconfig(long mallID)
        {
            return await MallConfigBusiness.GetInstance.GetMallConfig(mallID);
        }

        /// <summary>
        /// 添加积分金额调整记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallConfigEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result AdjustBonusRate(AdjustBonusRateRequest request)
        {
            return MallConfigBusiness.GetInstance.AdjustBonusRate(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取商场 消息推送配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.MallConfigEdit)]
        public Result GetMessageConfig(long mallID)
        {
            return MessageConfigBusiness.GetInstance.GetConfigs(mallID);
        }

        /// <summary>
        /// 保存商场消息推送配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.MallConfigEdit)]
        [CheckUltraVires]
        public Result SaveMessageConfig(SaveMessageConfigRequest request)
        {
            return MessageConfigBusiness.GetInstance.SaveMessageConfigs(request, this.CurrentCMSUser);
        }



        /// <summary>
        /// 重置积分金额调整记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallConfigEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result ResetBonusRate(AdjustBonusRateRequest request)
        {
            return MallConfigBusiness.GetInstance.ResetBonusRate(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取商场楼层信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraVires]
        [CheckPermissions]
        public Result GetMallFloors(long mallID)
        {
            return MallConfigBusiness.GetInstance.GetMallFloors(mallID);
        }


        /// <summary>
        ///  保存专属客服 企业微信配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.KfQyWxConfig)]
        [HttpPost]
        [CheckUltraVires]
        public Result SaveQyWxConfig(SaveQyWxConfigRequest request)
        {
            return MallConfigBusiness.GetInstance.SaveQyWxConfig(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 设置营销活动是否叠加
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result SavePromotionFold(SavePromotionFoldRequest request)
        {
            return MallConfigBusiness.GetInstance.SavePromotionFold(request, this.CurrentCMSUser);
        }


        #region 商场账号权限配置

        /// <summary>
        /// 获取商场账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="preName"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ShopAuthManage)]
        public Result<List<ShopCMSUserModel>> GetMallAccount(long mallId)
        {
            return MallConfigBusiness.GetInstance.GetMallAccount(mallId);
        }


        /// <summary>
        /// 获取商场楼层
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ShopAuthManage)]
        public Result<List<FloorModel>> GetMallFloor(long mallId)
        {
            return MallConfigBusiness.GetInstance.GetMallFloor(mallId);
        }

        /// <summary>
        /// 获取楼层商铺集合数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        public Result<List<FloorShopModel>> GetMallShopList(long mallId)
        {
            return MallConfigBusiness.GetInstance.GetMallShopList(mallId);
        }

        /// <summary>
        /// 获取账号配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ShopAuthManage)]
        public PageResult<List<MallAccountConfigModel>> GetAccountList(GetAccountConfigRequest request)
        {
            return MallConfigBusiness.GetInstance.GetAccountList(request);
        }

        /// <summary>
        /// 账号权限保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ShopAuthManage)]
        public Result SaveAccountAuth(SaveAccountAuthRequest request)
        {
            return MallConfigBusiness.GetInstance.SaveAccountAuth(request, CurrentCMSUser);
        }

        /// <summary>
        /// 状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ShopAuthManage)]
        public Result AuthStatusChange(StatusChangeRequest request)
        {
            return MallConfigBusiness.GetInstance.AuthStatusChange(request, CurrentCMSUser);
        }

        /// <summary>
        /// 账号权限点导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ShopAuthManage)]
        public async Task<Result> AccountAuthExport(GetAccountConfigRequest request)
        {
            return await MallConfigBusiness.GetInstance.AccountAuthExport(request, CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }


        /// <summary>
        /// 判断用户是否在配置中
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        public Result<bool> CheckInAccountAuth(long mallId)
        {
            return MallConfigBusiness.GetInstance.CheckInAccountAuth(mallId, CurrentCMSUser);
        }
        #endregion
    }
}