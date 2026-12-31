using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.ViewModel;
using System.Configuration;
using Mc.ClientUser.Enum;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.CRM3OpenApi.Impl.CRM3;
using Mc.CRM3OpenApi.Common;
using Mc.CRM3OpenApi.Model.CRM3.DTO;

namespace Mc.ClientUser.MP.Business
{
    public class AIReceiptVerifyBusiness
    {
        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private ReceiptVerifyRuleConfigRepo receiptVerifyRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRuleConfigRepo>();
            }
        }
        private ReceiptVerifyRecordRepo receiptVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRecordRepo>();
            }
        }
        private static MallReceiptSampleReVerifyTaskRepo mallReceiptSampleReVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSampleReVerifyTaskRepo>();
            }
        }
        //AIReceiptVerifyBusiness _AIReceiptVerifyBusiness = RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// AIPhotoBonus页面
        /// </summary>
        public static string SiteDomain_AIPhotoBonus= ConfigurationManager.AppSettings["SiteDomain_AIPhotoBonus"];
        /// <summary>
        /// 获取AI小票审核配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<AIReceiptVerifyConfigViewModel> GetReceiptVerifyConfig(long mallId)
        {
            ///销控-AI小票审核系统应用编号
            var aiReceiptVerifySystemNo = ConfigurationManager.AppSettings["PMS_AIReceiptVerifySystemNo"];
            ///销控-全托管小票审核服务应用编号
            var trusteeshipReceiptVerifyNo = ConfigurationManager.AppSettings["PMS_TrusteeshipReceiptVerifyNo"];
            ///销控-AI小票审核系统接口是否访问
            var isAIReceiptAccess = false;
            ///销控-全托管小票审核服务接口是否访问
            var isTrusteeshipReceiptAccess = false;
            AIReceiptVerifyConfigViewModel model = new AIReceiptVerifyConfigViewModel();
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
                    isTrusteeshipReceiptAccess = true;
                    if (pmsRes.Code == Mallcoo.PMS.Code.CodeEnum.Success
                    && pmsRes.Data != null)
                    {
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
                    isAIReceiptAccess = true;
                    if (pmsRes1.Code == Mallcoo.PMS.Code.CodeEnum.Success && pmsRes1.Data != null)
                    {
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

        /// <summary>
        /// 获取应用详情(AI小票应用服务)
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<AIRVMallPluginDetailModel> GetAppStoreDetail(long mallId)
        {
            //启用相关状态
            List<Mallcoo.PMS.Contract.Enums.MaintStatus> maintStatus = new List<Mallcoo.PMS.Contract.Enums.MaintStatus>()
            {
                Mallcoo.PMS.Contract.Enums.MaintStatus.Expired,
                Mallcoo.PMS.Contract.Enums.MaintStatus.UnStart,
                Mallcoo.PMS.Contract.Enums.MaintStatus.OnExpire,
                Mallcoo.PMS.Contract.Enums.MaintStatus.Delayed,
                Mallcoo.PMS.Contract.Enums.MaintStatus.Normal
            };
            ///销控-AI小票审核系统应用编号
            var aiReceiptVerifySystemNo = ConfigurationManager.AppSettings["PMS_AIReceiptVerifySystemNo"];
            ///销控-全托管小票审核服务应用编号
            var trusteeshipReceiptVerifyNo = ConfigurationManager.AppSettings["PMS_TrusteeshipReceiptVerifyNo"];

            AIRVMallPluginDetailModel model = null;
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            if (mallConfig == null)
            {
                return model;
            }

            #region 全托管小票审核服务获取验证
            try
            {
                var pmsRes = await Mallcoo.PMS.Client.APIClient.GetInstance.GetMaintInfoAsync(new Mallcoo.PMS.Contract.Request.GetMaintRequest()
                {
                    MallID = mallId,
                    ProdCode = trusteeshipReceiptVerifyNo
                });

                if (pmsRes?.Code == Mallcoo.PMS.Code.CodeEnum.Success
                    && pmsRes.Data != null
                    && pmsRes.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success
                    && pmsRes.Data.Data != null)
                {
                    var resData = pmsRes.Data.Data;
                    model = new AIRVMallPluginDetailModel();
                    model.ID = resData.ID;
                    model.ProdID = resData.ProdID;
                    model.ProdName = resData.ProdName;
                    model.MaintStatus = resData.MaintStatus;
                    model.ProdStatus = resData.ProdStatus;
                    model.StartTime = resData.StartTime.HasValue ? resData.StartTime.Value : DateTime.MinValue;
                    model.EndTime = resData.EndTime.HasValue ? resData.EndTime.Value : DateTime.MinValue;
                    //启用状态直接返回
                    if (resData.MaintStatus == Mallcoo.PMS.Contract.Enums.MaintStatus.Normal)
                    {
                        return model;
                    }
                    //不等于启用相关状态赋null
                    else if (!resData.MaintStatus.HasValue || !maintStatus.Contains(resData.MaintStatus.Value))
                    {
                        model = null;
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
                var pmsRes1 = await Mallcoo.PMS.Client.APIClient.GetInstance.GetMaintInfoAsync(new Mallcoo.PMS.Contract.Request.GetMaintRequest()
                {
                    MallID = mallId,
                    ProdCode = aiReceiptVerifySystemNo
                });

                if (pmsRes1?.Code == Mallcoo.PMS.Code.CodeEnum.Success
                    && pmsRes1.Data != null
                    && pmsRes1.Data.BizCode == Mallcoo.PMS.Code.CodeEnum.Success
                    && pmsRes1.Data.Data != null)
                {
                    var resData1 = pmsRes1.Data.Data;
                    //启用状态直接返回
                    if (resData1.MaintStatus.HasValue && resData1.MaintStatus == Mallcoo.PMS.Contract.Enums.MaintStatus.Normal)
                    {
                        model = new AIRVMallPluginDetailModel();
                        model.ID = resData1.ID;
                        model.ProdID = resData1.ProdID;
                        model.ProdName = resData1.ProdName;
                        model.MaintStatus = resData1.MaintStatus;
                        model.ProdStatus = resData1.ProdStatus;
                        model.StartTime = resData1.StartTime.HasValue ? resData1.StartTime.Value : DateTime.MinValue;
                        model.EndTime = resData1.EndTime.HasValue ? resData1.EndTime.Value : DateTime.MinValue;
                    }
                    //启用相关状态(已过期或者未开始)并且“全托管小票审核服务”为禁用状态时赋值
                    else if (resData1.MaintStatus.HasValue && maintStatus.Contains(resData1.MaintStatus.Value))
                    {
                        //model = new AIRVMallPluginDetailModel();
                        //model.ID = resData1.ID;
                        //model.ProdID = resData1.ProdID;
                        //model.ProdName = resData1.ProdName;
                        //model.MaintStatus = resData1.MaintStatus;
                        //model.ProdStatus = resData1.ProdStatus;
                        //model.StartTime = resData1.StartTime.HasValue ? resData1.StartTime.Value : DateTime.MinValue;
                        //model.EndTime = resData1.EndTime.HasValue ? resData1.EndTime.Value : DateTime.MinValue;
                        if (model == null)
                        {
                            model = new AIRVMallPluginDetailModel();
                            model.ID = resData1.ID;
                            model.ProdID = resData1.ProdID;
                            model.ProdName = resData1.ProdName;
                            model.MaintStatus = resData1.MaintStatus;
                            model.ProdStatus = resData1.ProdStatus;
                            model.StartTime = resData1.StartTime.HasValue ? resData1.StartTime.Value : DateTime.MinValue;
                            model.EndTime = resData1.EndTime.HasValue ? resData1.EndTime.Value : DateTime.MinValue;
                        }
                        else if (model.MaintStatus.HasValue && model.MaintStatus.Value == Mallcoo.PMS.Contract.Enums.MaintStatus.Expired
                           && resData1.MaintStatus.Value != Mallcoo.PMS.Contract.Enums.MaintStatus.Expired)
                        {
                            model = new AIRVMallPluginDetailModel();
                            model.ID = resData1.ID;
                            model.ProdID = resData1.ProdID;
                            model.ProdName = resData1.ProdName;
                            model.MaintStatus = resData1.MaintStatus;
                            model.ProdStatus = resData1.ProdStatus;
                            model.StartTime = resData1.StartTime.HasValue ? resData1.StartTime.Value : DateTime.MinValue;
                            model.EndTime = resData1.EndTime.HasValue ? resData1.EndTime.Value : DateTime.MinValue;
                        }
                    }

                    return model;
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            return model;
        }

        /// <summary>
        /// 获取待审核拍照积分单并锁定
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="mpUserID"></param>
        /// <returns></returns>
        public async Task<Entity.PosTicketBonus> GetFindOneUpdatePosTiketBonus(List<long> mallIDList, long mpUserID)
        {
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return null;
            }
            //获取小票审核规则配置
            var rvRule = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
            var verfiyNumber = rvRule != null ? rvRule.ReceiptVerifyNumber : 1;

            var rvMallRuleList = await rvMallRuleConfigRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.Status == Status.Normal && t.IsEnable && t.ReceiptVerifyNumber > 0);
            List<Entity.PosTicketBonus> posTicketBonusList = new List<Entity.PosTicketBonus>();
            foreach (var mallID in mallIDList)
            {
                var mallVerfiyNumber = verfiyNumber;
                if (rvMallRuleList?.Count > 0)
                {
                    var mallRuleConfig = rvMallRuleList.FirstOrDefault(t => t.MallID == mallID);
                    if (mallRuleConfig != null)
                    {
                        mallVerfiyNumber = mallRuleConfig.ReceiptVerifyNumber;
                    }
                }

                var posTicketBonus = await posTicketBonusRepo.GetFindOneUpdatePosTiketBonus(mallID, mpUserID, mallVerfiyNumber);
                if (posTicketBonus == null)
                {
                    continue;
                }

                posTicketBonusList.Add(posTicketBonus);
            }

            if (posTicketBonusList == null || posTicketBonusList.Count == 0)
            {
                return null;
            }

            posTicketBonusList = posTicketBonusList.OrderBy(t => t.CreateTime).ToList();

            foreach (var ptBonus in posTicketBonusList)
            {
                var mallVerfiyNumber = verfiyNumber;
                if (rvMallRuleList?.Count > 0)
                {
                    var mallRuleConfig = rvMallRuleList.FirstOrDefault(t => t.MallID == ptBonus.MallID);
                    if (mallRuleConfig != null)
                    {
                        mallVerfiyNumber = mallRuleConfig.ReceiptVerifyNumber;
                    }
                }

                var posTiketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(filterExp: t => t.ID == ptBonus.ID && !t.ApproverList.Contains(mpUserID) && t.ApproverList.Count < mallVerfiyNumber, update: PosTicketBonusRepo.Update.Push(t => t.ApproverList, mpUserID));
                if (posTiketBonus != null)
                {
                    return posTiketBonus;
                }
            }

            //return await GetFindOneUpdatePosTiketBonus(mallIDList, mpUserID);
            return null;
        }
        /// <summary>
        /// 获取待审核拍照积分单
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="mpUserID"></param>
        /// <returns></returns>
        public async Task<Entity.PosTicketBonus> GetWaitApprovePosTiketBonus(List<long> mallIDList, long mpUserID)
        {
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return null;
            }
            //获取小票审核规则配置
            var rvRule = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
            var verfiyNumber = rvRule != null ? rvRule.ReceiptVerifyNumber : 1;

            var rvMallRuleList = await rvMallRuleConfigRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.Status == Status.Normal && t.IsEnable && t.ReceiptVerifyNumber > 0);
            foreach (var mallID in mallIDList)
            {
                var mallVerfiyNumber = verfiyNumber;
                if (rvMallRuleList?.Count > 0)
                {
                    var mallRuleConfig = rvMallRuleList.FirstOrDefault(t => t.MallID == mallID);
                    if (mallRuleConfig != null)
                    {
                        mallVerfiyNumber = mallRuleConfig.ReceiptVerifyNumber;
                    }
                }

                var posTicketBonus = await posTicketBonusRepo.GetFindOneUpdatePosTiketBonus(mallID, mpUserID, mallVerfiyNumber);
                if (posTicketBonus != null)
                {
                    return posTicketBonus;
                }
            }

            return null;
        }

        public async Task<PhotoBonusStaticModel> GetPhotoBonusStatic(List<long> mallIDList, long actionType, long cmsUserID, string cmsUserName)
        {
            PhotoBonusStaticModel photoBonusStaticModel = new PhotoBonusStaticModel();

            PosTicketBonus posTicketBonus = null;

            var aiPhotoBonusRequest = new AiPhotoBonusRequest()
            {
                userId = cmsUserID,
                userName = cmsUserName,
            };
            //v1版本累计审核单数
            //当天审核单数
            DateTime currentTime = DateTime.Now;
            var count = await receiptVerifyRecordRepo.CountAsync(t => t.CreatorID == cmsUserID && t.ApprovedEndTime >= currentTime.Date && t.ApprovedEndTime <= currentTime && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), readPreference: ReadPreference.PrimaryPreferred);
            photoBonusStaticModel.VerifyCount += count;

            //v2版本单据查询
            var response = await CRM3OpenApiService.GetInstance.AIPhotoBonusInvokeOpenAPIAsync<AiPhotoBonusDTO>(aiPhotoBonusRequest, CRM3OpenApiUrlConfig.AIPhotoBonus_GetCountByUserId);
            if (response != null && response.Code == 1 && response.Data != null && response.Data.bizCode == 1 && response.Data.data != null)
            {
                photoBonusStaticModel.VerifyCount += response.Data.data.identifyCompleteCount;
                if (actionType == 1 ||actionType==2)
                {
                    photoBonusStaticModel.IsReVerify = 1;
                    photoBonusStaticModel.GoUrl = SiteDomain_AIPhotoBonus+ "identify?step=2";
                    if (response.Data.data.reIdentifyCount > 0)
                    {
                        posTicketBonus = new PosTicketBonus() { ID = 1 };
                    }
                    photoBonusStaticModel.PosTicketBonus = posTicketBonus;

                }
                else
                {
                    photoBonusStaticModel.IsReVerify = 2;
                    photoBonusStaticModel.GoUrl = SiteDomain_AIPhotoBonus + "identify";
                    if (response.Data.data.identifyCount > 0)
                    {
                        posTicketBonus = new PosTicketBonus() { ID = 1 };
                    }
                    photoBonusStaticModel.PosTicketBonus = posTicketBonus;
                }
                if (photoBonusStaticModel.PosTicketBonus !=null)
                {
                    return photoBonusStaticModel;
                }
            }

            //v1版本单据查询
            if (mallIDList != null && mallIDList.Count > 0)
            {
                //var mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                //复审
                if (actionType == 1)
                {
                    //审核中的单据
                    var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving && t.CreatorID == cmsUserID && t.ReceiptVerifyType == ReceiptVerifyType.ReVerify, readPreference: ReadPreference.PrimaryPreferred);
                    if (rvRecord != null)
                    {
                        posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus != Status.Deleted && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify && t.IsMcOutSource, readPreference: ReadPreference.PrimaryPreferred);
                    }
                    else
                    {
                        posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify && t.ReVerifyLock != true && t.IsMcOutSource && t.IsApportion != false && t.IsInvoiceAutomaticPass != true, null, sortExp: t => t.CreateTime, sortType: SortType.Ascending);
                    }
                    photoBonusStaticModel.PosTicketBonus = posTicketBonus;
                    photoBonusStaticModel.IsReVerify = 1;
                    photoBonusStaticModel.GoUrl = SiteDomain_Current + "OutSource/McPosTicketBonusEdit?type=1";

                }
                //抽样复审
                else if (actionType == 2)
                {
                    //TODO 抽样复审相关逻辑
                    var mRSRTask = await mallReceiptSampleReVerifyTaskRepo.GetAsync(t => mallIDList.Contains(t.MallID) && t.IsLock && t.LockPeopleID == cmsUserID);
                    if (mRSRTask == null)
                    {
                        mRSRTask = await mallReceiptSampleReVerifyTaskRepo.GetAsync(t => mallIDList.Contains(t.MallID) && !t.IsLock);
                    }

                    photoBonusStaticModel.MallReceiptSampleReVerifyTask = mRSRTask;
                    photoBonusStaticModel.GoUrl = SiteDomain_Current + "OutSource/ReceiptSampleReVerifyEdit?type=0";

                }
                //初审
                else
                {
                    //审核中的单据
                    var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving && t.CreatorID == cmsUserID && t.ReceiptVerifyType == ReceiptVerifyType.Verify, readPreference: ReadPreference.PrimaryPreferred);
                    if (rvRecord != null)
                    {
                        posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus != Status.Deleted && t.Status == PosTicketBonusStatus.WaitApprove && !t.IsReVerify && t.IsMcOutSource, readPreference: ReadPreference.PrimaryPreferred);
                    }
                    else
                    {
                        ////获取小票审核规则配置
                        //var rvRule = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
                        //var verfiyNumber = rvRule != null ? rvRule.ReceiptVerifyNumber : 1;

                        //锁定未审核的拍照积分记录
                        //posTicketBonus = await posTicketBonusRepo.GetWaitApprovePosPosTiketBonus(mallIDList, Identity.CMSUser.ID, verfiyNumber);
                        posTicketBonus = await GetWaitApprovePosTiketBonus(mallIDList, cmsUserID);
                    }
                    photoBonusStaticModel.PosTicketBonus = posTicketBonus;
                    photoBonusStaticModel.GoUrl = SiteDomain_Current + "OutSource/McPosTicketBonusEdit?type=0";

                }
            }
            return photoBonusStaticModel;
        }
    }
}
