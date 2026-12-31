using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Threading.Tasks;
using System.Web.Http;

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
        public Result AddUpdate(MallConfig model)
        {
            return MallConfigBusiness.GetInstance.AddUpdate(model, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取商场基础配置 以及 积分金额换算比率调整记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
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
        public Result AdjustBonusRate(AdjustBonusRateRequest request)
        {
            return MallConfigBusiness.GetInstance.AdjustBonusRate(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取商场 消息推送配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result GetMessageConfig(long mallID) {
            return MessageConfigBusiness.GetInstance.GetConfigs(mallID);
        }

        /// <summary>
        /// 保存商场消息推送配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SaveMessageConfig(SaveMessageConfigRequest request) {
            return MessageConfigBusiness.GetInstance.SaveMessageConfigs(request,this.CurrentCMSUser);
        }



        /// <summary>
        /// 重置积分金额调整记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallConfigEdit)]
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
        public Result GetMallFloors(long mallID) {
            return MallConfigBusiness.GetInstance.GetMallFloors(mallID);
        }


        /// <summary>
        ///  保存专属客服 企业微信配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.KfQyWxConfig)]
        public Result SaveQyWxConfig(SaveQyWxConfigRequest request) {
            return MallConfigBusiness.GetInstance.SaveQyWxConfig(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 设置营销活动是否叠加
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        public Result SavePromotionFold(SavePromotionFoldRequest request) {
            return MallConfigBusiness.GetInstance.SavePromotionFold(request, this.CurrentCMSUser);
        }
    }
}