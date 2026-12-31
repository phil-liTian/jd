using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{

    public static class MemberCardConfigSerivce
    {
        #region 仓储
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static AliPayVipMemberCardConfigRepo aliPayVipMemberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayVipMemberCardConfigRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 初始化商场会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberCardConfigInitResponse> InitMemberCardConfig(MemberCardConfigInitRequest request)
        {
            MemberCardConfigInitResponse res = new MemberCardConfigInitResponse();
            //var userContext = ThirdPartContext.GetUserHelper(request.MallID);
            var mcs = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mcs != null && mcs.CRMType == 3)
            {
                return res;
            }
            try
            {
                //MemberCardConfig m0 = new MemberCardConfig();
                //m0.MallID = request.MallID;
                //m0.Title = "吉祥卡";
                //m0.IsDefault = true;
                //m0.CardLevel = Enum.CardLevel.Level1;
                //m0.CreateTime = DateTime.Now;
                //m0.Status = Mall.Enum.Status.Normal;

                //await memberCardConfigRepo.InsertAsync(m0);

                //await userContext.AddMemberCardConfig(m0);
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = ex.ToString();
                return res;
            }

            res.Code = CodeEnum.Success.GetValue();
            return res;
        }
        /// <summary>
        /// 查询商场会员卡集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberCardConfigResponse> GetMemberCardConfig(MemberCardConfigRequest request)
        {
            MemberCardConfigResponse response = new MemberCardConfigResponse();
            if(request.MallID< 10000)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            response.Data = new List<MemberCardConfigModel>();

            (await userContext.GetMemberCardConfigList(request.MallID)).OrderBy(t => t.CardLevel).ToList().ForEach(t => response.Data.Add(new MemberCardConfigModel()
            {
                ID = t.ID,
                Title = t.Title,
                CardLevel = t.CardLevel,
                Photo = t.Photo,
                IsDefault = t.IsDefault,
                Code = t.Code
            }));
            return response;
        }
        /// <summary>
        /// 会员卡样变化通知
        /// </summary>
        /// <param name="memberCardConfigID"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MemberCardConfigNotify(MemberCardConfigNotifyRequest request)
        {
            return await MemberCardConfigNotify(request, CRMSubject.memberCardConfigNotify,
                AliPayProjectFormSynchronizer.SyncAsync, AliPayProjectTemplateService.SaveProjectTemplate);
        }

        public static async Task<ResponseModel> MemberCardConfigNotify(MemberCardConfigNotifyRequest request,
            Func<MemberCardConfigNotifyRequest, Task> broadcast,
            Func<long, Task<ResponseModel>> syncForm,
            Func<SaveAliPayProjectTemplateRequest, Task<SaveAliPayProjectTemplateResponse>> saveTemplate)
        {
            if (request == null)
            {
                return new ResponseModel { Code = -1, Message = "通知参数无效" };
            }
            if (request.AliPayConfigType == 0)
            {
                await broadcast(request);
                return new ResponseModel();
            }
            if (request.MallID <= 0 || request.MemberCardConfigID != 0
                || (request.AliPayConfigType != 1 && request.AliPayConfigType != 2)
                || (request.AliPayConfigType == 2 && (request.AliPayProjectTemplate == null
                    || request.AliPayProjectTemplate.MallID != request.MallID)))
            {
                return new ResponseModel { Code = -1, Message = "支付宝配置通知参数无效" };
            }
            try
            {
                ResponseModel response = request.AliPayConfigType == 1
                    ? await syncForm(request.MallID)
                    : await saveTemplate(request.AliPayProjectTemplate);
                return response ?? new ResponseModel { Code = -1, Message = "支付宝配置同步无响应" };
            }
            catch (Exception ex)
            {
                NLog.LogManager.GetCurrentClassLogger().Error(ex,
                    $"支付宝配置通知失败 MallID={request.MallID} ConfigType={request.AliPayConfigType}");
                return new ResponseModel { Code = -1, Message = "支付宝配置同步失败：" + ex.Message };
            }
        }
        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        /// <param name="memberCardConfigID"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MallCardNotify(MallCardNotifyRequest request)
        {
            var h5Result = await AliPayH5ReopenService.TryHandleAsync(request);
            if (h5Result != null) return h5Result;
            ResponseModel res = new ResponseModel();

            if (!string.IsNullOrEmpty(request.OpenID))
            {
                var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
                if (projectConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—projectConfig不存在";
                    return res;
                }
                if (projectConfig != null)
                {
                    await UserBusniess.BindUserAndUserSNSInfo(projectConfig.ID, request.MallID, request.UserID, request.OpenID, request.SNSType, authToken: request.AuthToken,appID:request.AppID);
                }
            }
            //await CRMSubject.MallCardNotify(request);
            string key = request.MallID + "_" + request.UserID + "_" + request.SNSType.GetValue() + "_" + request.OpenID;
            if (!await UniqueIndexCache.Instance.Exist(5, key))
            {
                var taskAct = 2;
                if (request.Act == 1 && request.SNSType == Mall.Enum.SNSType.AliPay)
                {
                    var aliPayConfig = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(
                        t => t.MallID == request.MallID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (AliPayCardRules.ResolveCardVersion(aliPayConfig != null, aliPayConfig == null ? 0 : aliPayConfig.CardVersion)
                        == (int)AliPayCardVersion.V3_1)
                    {
                        taskAct = 1;
                    }
                }
                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = taskAct, UserID = request.UserID, MallID = request.MallID, AuthToken = request.AuthToken, Bonus = request.Bonus, OpenID = request.OpenID, RefID = request.RefID, SNSType = request.SNSType });
            }
            return res;
        }

        public static async Task<ResponseModel> AliPayMemberBenefit(AliPayMemberBenefitRequest request)
        {
            ResponseModel res = new ResponseModel();
            await CRMSubject.AliPayMemberBenefit(request);
            return res;
        }

        /// <summary>
        /// 添加支付宝付费会员卡模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddAliPayVipCardConfig(AliPayVipCardConfigRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0 | string.IsNullOrEmpty(request.TemplateID) || string.IsNullOrEmpty(request.CardName) || string.IsNullOrEmpty(request.CardType))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var cardConfig = await aliPayVipMemberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.TemplateID == request.TemplateID && t.Status == Mall.Enum.Status.Normal);
            if (cardConfig == null)
            {
                await aliPayVipMemberCardConfigRepo.InsertAsync(new Entity.AliPay.AliPayVipMemberCardConfig()
                {
                    MallID = request.MallID,
                    TemplateID = request.TemplateID,
                    CardName = request.CardName,
                    CardType = request.CardType
                });
            }

            return res;
        }

        /// <summary>
        /// 获取第三方平台关联信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMemberCardConfigSNSResponse> GetMemberCardConfigSNS(GetMemberCardConfigSNSRequest request)
        {
            GetMemberCardConfigSNSResponse res = new GetMemberCardConfigSNSResponse();
            res.Data = new List<MemberCardConfigSNSCModel>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            ///获取商场默认会员卡样信息
            var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsDefault);

            var mccList = request.SNSType == Mall.Enum.SNSType.AliPay
                ? await memberCardConfigSNSRepo.GetAliPayTemplateList(request.MallID, request.MemberCardConfigID, request.SNSType)
                : await memberCardConfigSNSRepo.GetList(request.MallID, request.MemberCardConfigID, request.SNSType);
            if (mccList != null && mccList.Count > 0)
            {
                mccList.ForEach(t => res.Data.Add(new MemberCardConfigSNSCModel()
                {
                    ID = t.ID,
                    MallID = t.MallID,
                    MemberCardConfigID = t.MemberCardConfigID,
                    RefID = t.RefID,
                    SNSType = t.SNSType,
                    CreateTime = t.CreateTime,
                    IsDefault = mcc != null && mcc.ID == t.MemberCardConfigID ? true : false
                }));
            }

            return res;
        }
    }
}
