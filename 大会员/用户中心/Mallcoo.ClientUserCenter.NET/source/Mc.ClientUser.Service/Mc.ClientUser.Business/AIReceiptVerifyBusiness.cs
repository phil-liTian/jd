using Mc.ClientUser.Business.Model;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class AIReceiptVerifyBusiness
    {
        #region 仓储
        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取AI小票审核配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<AIReceiptVerifyConfigModel> GetReceiptVerifyConfig(long mallId)
        {
            ///销控-AI小票审核系统应用编号
            var aiReceiptVerifySystemNo = ConfigurationManager.AppSettings["PMS_AIReceiptVerifySystemNo"];
            ///销控-全托管小票审核服务应用编号
            var trusteeshipReceiptVerifyNo = ConfigurationManager.AppSettings["PMS_TrusteeshipReceiptVerifyNo"];
            ///销控-AI小票审核系统接口是否访问
            var isAIReceiptAccess = false;
            ///销控-全托管小票审核服务接口是否访问
            var isTrusteeshipReceiptAccess = false;
            AIReceiptVerifyConfigModel model = new AIReceiptVerifyConfigModel();
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            if (mallConfig == null)
            {
                return model;
            }

            #region 全托管小票审核服务获取验证
            try
            {
                var pmsRes = await Mallcoo.PMS.Client.APIClient.GetInstance.CheckAsync(new Mallcoo.PMS.Contract.Request.GetMaintRequest()
                {
                    MallID = mallId,
                    ProdCode = trusteeshipReceiptVerifyNo
                });

                if (pmsRes != null)
                {
                    if (pmsRes.Code == Mallcoo.PMS.Code.CodeEnum.Success
                    && pmsRes.Data != null)
                    {
                        isTrusteeshipReceiptAccess = true;
                        //商场配置猫酷众包审核&&全托管小票审核服务授权
                        if (mallConfig.IsMallcooOutSource && pmsRes.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success)
                        {
                            model.IsMallcooOutSource = true;
                        }

                        //全托管小票审核服务授权
                        if (pmsRes.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success)
                        {
                            model.IsAppStoreGranted = true;

                            //全托管小票审核服务授权后直接获取商场配置"是否支持小票识别"&&返回
                            model.IsOpenInvoiceDiscern = mallConfig.IsOpenInvoiceDiscern;
                            return model;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            #region AI小票审核系统获取验证
            try
            {
                var pmsRes1 = await Mallcoo.PMS.Client.APIClient.GetInstance.CheckAsync(new Mallcoo.PMS.Contract.Request.GetMaintRequest()
                {
                    MallID = mallId,
                    ProdCode = aiReceiptVerifySystemNo
                });

                if (pmsRes1 != null)
                {
                    if (pmsRes1.Code == Mallcoo.PMS.Code.CodeEnum.Success && pmsRes1.Data != null)
                    {
                        isAIReceiptAccess = true;
                        //AI小票审核系统授权
                        if (pmsRes1.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success)
                        {
                            model.IsAppStoreGranted = true;
                        }
                        //商场配置支持小票识别&&(AI小票审核系统授权||全托管小票审核服务授权)
                        if (mallConfig.IsOpenInvoiceDiscern && (pmsRes1.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success || model.IsAppStoreGranted))
                        {
                            model.IsOpenInvoiceDiscern = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            ///销控-全托管小票审核服务接口无效访问直接取商场配置
            if (!isTrusteeshipReceiptAccess)
            {
                model.IsMallcooOutSource = mallConfig.IsMallcooOutSource;
            }

            ///销控-全托管小票审核服务接口&&营销中心-AI小票审核系统接口都无效访问直接取商场配置
            if (!isTrusteeshipReceiptAccess && !isAIReceiptAccess)
            {
                model.IsOpenInvoiceDiscern = mallConfig.IsOpenInvoiceDiscern;
            }
            //销控-全托管小票审核服务接口有效访问&&营销中心-AI小票审核系统接口无效访问
            else if (isTrusteeshipReceiptAccess && !isAIReceiptAccess)
            {
                //商场配置支持小票识别&&全托管小票审核服务授权
                if (mallConfig.IsOpenInvoiceDiscern && model.IsAppStoreGranted)
                {
                    model.IsOpenInvoiceDiscern = true;
                }
            }
            return model;
        }
    }
}
