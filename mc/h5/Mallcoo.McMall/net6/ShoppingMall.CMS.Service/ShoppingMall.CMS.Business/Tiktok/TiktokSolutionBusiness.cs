using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Tiktok.Request;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request.Solution;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service.Solution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Tiktok
{
    /// <summary>
    /// 抖音开发能力构建
    /// </summary>
    public class TiktokSolutionBusiness
    {
        #region GetInstance

        private static Lazy<TiktokSolutionBusiness> _instance = new Lazy<TiktokSolutionBusiness>(() => new TiktokSolutionBusiness());
        public static TiktokSolutionBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 抖音小程序配置
        /// </summary>
        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();

        #endregion

        List<OpenAbilityImplModel> openAbilityImplList = new List<OpenAbilityImplModel> {
            new OpenAbilityImplModel("/msg/common/goods/product_audit_notify",BusinessConfig.Shopping_OpenService+"/TiktokApplet/ProductNotify",2,"商品审核回调"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fmsg%2Fcommon%2Fgoods%2Fproduct_audit_notify
            new OpenAbilityImplModel("/common/order/create_order_callback_url",BusinessConfig.Shopping_OpenService+"/TiktokApplet/PreCreateOrder",1,"预下单扩展点"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fcommon%2Forder%2Fcreate_order_callback_url
            new OpenAbilityImplModel("/msg/trade/payment/notify",BusinessConfig.Shopping_OpenService+"/TiktokApplet/PayNotify",2,"支付结果通知"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fmsg%2Ftrade%2Fpayment%2Fnotify
            new OpenAbilityImplModel("/common/order/refund_callback",BusinessConfig.Shopping_OpenService+"/TiktokApplet/RefundCallback",1,"退款扩展点"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fcommon%2Forder%2Frefund_callback
            new OpenAbilityImplModel("/msg/trade/refund/notify",BusinessConfig.Shopping_OpenService+"/TiktokApplet/RefundNotify",2,"退款结果通知"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fmsg%2Ftrade%2Frefund%2Fnotify
            new OpenAbilityImplModel("/msg/trade/coupon_verify/notify",BusinessConfig.Shopping_OpenService+"/TiktokApplet/VerifyNotify",2,"券核销通知"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fmsg%2Ftrade%2Fcoupon_verify%2Fnotify
            new OpenAbilityImplModel("/msg/trade/coupon_verify_cancel/notify",BusinessConfig.Shopping_OpenService+"/TiktokApplet/VerifyCancelNotify",2,"撤销券核销通知"),//https://developer.open-douyin.com/solution/extension-implement/doc?AbilityIdentity=%2Fmsg%2Ftrade%2Fcoupon_verify_cancel%2Fnotify
        };  

        /// <summary>
        /// 1 配置开放能力
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public async Task<Result> SetTemplate(TiktokSetTemplateRequest request)
        {
            if (request.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "请填写商场ID");
            }
            if (string.IsNullOrWhiteSpace(request.SolutionId))
            {
                return Result.Error(CodeEnum.ParamError, "请填写解决方案ID");
            }
            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                return Result.Error(CodeEnum.ParamError, "请填写操作人");
            }
            if (string.IsNullOrWhiteSpace(request.ReleaseReason))
            {
                return Result.Error(CodeEnum.ParamError, "请填写发布原因");
            }
            var config = tiktokAppletConfigRep.GetByMallID(request.MallID);
            if (config == null)
            {
                return Result.Error(CodeEnum.ParamError, "请先配置对应商场的抖音小程序配置");
            }
            var req = new SetTemplateRequest
            {
                Operator = request.Operator,
                ReleaseReason = request.ReleaseReason,
                IndustryImplList = new List<IndustryImplModel> {
                    new IndustryImplModel{
                        SolutionId= request.SolutionId,
                        OpenAbilityImplList=openAbilityImplList
                    }
                },
                AppConfigItemList=new List<AppConfigItem>()
            };
            var res = await SetTemplateService.GetInstance.Execute(req, request.MallID, config.ClientToken);
            if (!res.Data.IsSuccess())
            {
                return Result.Error(CodeEnum.Error, res.Data.Description);
            }
            return Result.Success();
        }

        /// <summary>
        /// 2 构建开放能力接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public async Task<Result<string>> BuildTemplate(TiktokBuildTemplateRequest request, CMSUserSModel currentCMSUser)
        {
            if (request.MallID <= 0)
            {
                return Result<string>.Error(CodeEnum.ParamError, "请填写商场ID");
            }
            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                return Result<string>.Error(CodeEnum.ParamError, "请填写操作人");
            }
            if (string.IsNullOrWhiteSpace(request.ReleaseReason))
            {
                return Result<string>.Error(CodeEnum.ParamError, "请填写发布原因");
            }
            var config = tiktokAppletConfigRep.GetByMallID(request.MallID);
            if (config == null)
            {
                return Result<string>.Error(CodeEnum.ParamError, "请先配置对应商场的抖音小程序配置");
            }
            var res = await BuildTemplateService.GetInstance.Execute(new BuildTemplateRequest
            {
                Operator = request.Operator,
                ReleaseReason = request.ReleaseReason,
            }, request.MallID, config.ClientToken);
            if (!res.Data.IsSuccess())
            {
                return Result<string>.Error(CodeEnum.Error, res.Data.Description);
            }
            tiktokAppletConfigRep.UpdateOne(x => x.ID == config.ID, x => x.Set(t => t.PublishID, res.PublishId)
            .Set(t => t.IsPublish, false)
            .Set(t => t.Updator, currentCMSUser.Name)
            .Set(t => t.UpdatorID, currentCMSUser.ID)
            .Set(t => t.UpdateTime, DateTime.Now));
            return Result<string>.Success(res.PublishId);
        }

        /// <summary>
        /// 3 部署开放能力
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public async Task<Result> DeployTemplate(TiktokDeployTemplateRequest request, CMSUserSModel currentCMSUser)
        {
            if (request.MallID <= 0)
            {
                return Result<string>.Error(CodeEnum.ParamError, "请填写商场ID");
            }
            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                return Result<string>.Error(CodeEnum.ParamError, "请填写操作人");
            }
            if (string.IsNullOrWhiteSpace(request.ReleaseReason))
            {
                return Result<string>.Error(CodeEnum.ParamError, "请填写发布原因");
            }
            if (string.IsNullOrWhiteSpace(request.PublishId))
            {
                return Result<string>.Error(CodeEnum.ParamError, "缺少构建记录ID");
            }
            var config = tiktokAppletConfigRep.GetByMallID(request.MallID);
            if (config == null)
            {
                return Result<string>.Error(CodeEnum.ParamError, "请先配置对应商场的抖音小程序配置");
            }
            var res = await DeployTemplateService.GetInstance.Execute(new DeployTemplateRequest
            {
                Operator = request.Operator,
                PublishId = request.PublishId,
                ReleaseReason = request.ReleaseReason,
            }, request.MallID, config.ClientToken);
            if (!res.Data.IsSuccess())
            {
                return Result.Error(CodeEnum.Error, res.Data.Description);
            }
            tiktokAppletConfigRep.UpdateOne(x => x.ID == config.ID, x => x.Set(t => t.IsPublish, true)
            .Set(t => t.Updator, currentCMSUser.Name)
            .Set(t => t.UpdatorID, currentCMSUser.ID)
            .Set(t => t.UpdateTime, DateTime.Now));
            return Result.Success();
        }


    }
}
