using ICSharpCode.SharpZipLib.Zip;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Enum.OcrTemplate;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.ViewModel;
using Mc.CRM3OpenApi.Common;
using Mc.CRM3OpenApi.Impl.CRM3;
using Mc.CRM3OpenApi.Model.CRM3.DTO;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public class OutSourceController : BaseController
    {
        #region 仓储
        private PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        private MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        private ReceiptVerifyQuickReplyRepo receiptVerifyQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyQuickReplyRepo>();
            }
        }

        private ReceiptDiscernResultRepo receiptDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptDiscernResultRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private ReceiptVerifyRecordRepo receiptVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRecordRepo>();
            }
        }

        private ReceiptVerifyRuleConfigRepo receiptVerifyRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRuleConfigRepo>();
            }
        }

        private QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
            }
        }

        private RVBaseQuickReplyRepo rvBaseQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVBaseQuickReplyRepo>();
            }
        }

        private RVMallQuickReplyRepo rvMallQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallQuickReplyRepo>();
            }
        }
        private RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private RVShopRuleConfigRepo rvShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }
        private ReceiptPersonnelRepo receiptPersonnelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptPersonnelRepo>();
            }
        }
        private RVMallGroupingRepo rVMallGroupingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallGroupingRepo>();
            }
        }
        private static RVApproveActionLogRepo rvApproveActionLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVApproveActionLogRepo>();
            }
        }
        private static OcrBasicRepo selfDevelopDiscernBasicRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBasicRepo>();
            }
        }
        private static OCRShopTemplateRepo _OCRShopTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OCRShopTemplateRepo>();
            }
        }

        private static MallReceiptSampleReVerifyTaskRepo mallReceiptSampleReVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSampleReVerifyTaskRepo>();
            }
        }

        private static MallReceiptSampleReVerifyRecordRepo mallReceiptSampleReVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSampleReVerifyRecordRepo>();
            }
        }
        private static OcrDiscernResultDetailRepo ocrDiscernResultDetailRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrDiscernResultDetailRepo>();
            }
        }

        AIReceiptVerifyBusiness _AIReceiptVerifyBusiness = RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
        #endregion
        /// <summary>
        /// 众包审核-获取审核商场集合
        /// </summary>
        /// <returns></returns>
        private async Task<List<long>> GetReceiptMallIDList(bool isCheckApportionTimes = false)
        {
            DateTime curTime = DateTime.Now;
            List<long> mallIDList = new List<long>();
            //获取审核人员配置信息
            var receiptPersonnel = await receiptPersonnelRepo.GetAsync(t => t.Account == Identity.CMSUser.Name && t.Status == Status.Normal && t.IsEnable);
            if (receiptPersonnel == null || receiptPersonnel.MallGroupingList == null || receiptPersonnel.MallGroupingList.Count == 0)
            {
                return mallIDList;
            }
            //获取商场分组信息
            var mallGroupList = await rVMallGroupingRepo.GetListAsync(t => receiptPersonnel.MallGroupingList.Contains(t.ID));
            if (mallGroupList == null || mallGroupList.Count == 0)
            {
                return mallIDList;
            }

            foreach (var mg in mallGroupList)
            {
                if (mg.MallIDList != null && mg.MallIDList.Count > 0)
                {
                    mallIDList.AddRange(mg.MallIDList);
                }
            }
            //mallGroupList.ForEach(t => mallIDList.AddRange(t.MallIDList));
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return mallIDList;
            }
            //获取商场配置信息
            var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource && mallIDList.Contains(t.MallID));
            if (mallConfigList == null || mallConfigList.Count == 0)
            {
                mallIDList = new List<long>();
                return mallIDList;
            }
            mallIDList = new List<long>();
            mallConfigList.ForEach(t => mallIDList.Add(t.MallID));
            //获取商场规则配置信息
            var rvMallRuleConfigList = await rvMallRuleConfigRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.IsEnable && t.Status == Status.Normal);
            if (rvMallRuleConfigList == null || rvMallRuleConfigList.Count == 0)
            {
                mallIDList = new List<long>();
                return mallIDList;
            }
            mallIDList = new List<long>();
            //判断不需要检查派单时段直接放回
            if (!isCheckApportionTimes)
            {
                rvMallRuleConfigList.ForEach(t => mallIDList.Add(t.MallID));
                return mallIDList;
            }

            foreach (var mallRule in rvMallRuleConfigList)
            {
                //当前商场没有开启人工审核派单时段
                if (!mallRule.IsOpenApportionTimes)
                {
                    mallIDList.Add(mallRule.MallID);
                }
                else
                {
                    //开启人工审核派单时段&&时段有值
                    if (mallRule.ApportionStartTime > DateTime.MinValue && mallRule.ApportionEndTime > DateTime.MinValue)
                    {
                        var startTime = Convert.ToDateTime(string.Format("{0} {1}:00", curTime.Date.ToShortDateString(), mallRule.ApportionStartTime.ToShortTimeString()));
                        var endTime = Convert.ToDateTime(string.Format("{0} {1}:00", curTime.Date.ToShortDateString(), mallRule.ApportionEndTime.ToShortTimeString()));
                        //当前时间在时段内添加到商场权限组
                        if (curTime >= startTime && curTime <= endTime)
                        {
                            mallIDList.Add(mallRule.MallID);
                        }
                    }
                }
            }

            return mallIDList;
        }
        /// <summary>
        /// 猫酷众包-拍照积分审核和工作台
        /// </summary>
        /// <returns></returns>
        public ActionResult McReceiptVerifyPlatform()
        {
            return View();
        }

        /// <summary>
        ///猫酷众包- 拍照积分审核监控台
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerifyMonitor)]
        public async Task<ActionResult> McReceiptVerifyMonitor()
        {
            var mallIDList = await GetReceiptMallIDList();

            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource && midList.Contains(t.MallID));
            if (mallIDList != null && mallIDList.Count > 0)
            {
                //var mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                //即将超时工单 拍照积分
                var posTicketBonusList = await posTicketBonusRepo.GetListAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.WaitApprove && t.IsMcOutSource && t.IsApportion != false && t.IsInvoiceAutomaticPass != true, readPreference: ReadPreference.PrimaryPreferred);
                var posTicketTimeOutCount = posTicketBonusList.Where(t => DateTime.Now >= t.CreateTime.AddMinutes(10)).Count();
                ViewBag.PosTicketTimeOutCount = posTicketTimeOutCount;
                //锁单耗时过长工单 小票积分审核记录
                var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving, readPreference: ReadPreference.PrimaryPreferred);
                var rvRecordCount = rvRecordList.Where(t => DateTime.Now >= t.CreateTime.AddMinutes(5)).Count();
                ViewBag.RvRecordCount = rvRecordCount;
                //待复审工单 拍照积分(V1+V2)
                long reVerifyCount = 0;
                //v2版本复审单数
                var aiPhotoBonusRequest = new AiPhotoBonusRequest()
                {
                    userId = Identity.CMSUser.ID,
                    userName = Identity.CMSUser.Name
                };
                var response = await CRM3OpenApiService.GetInstance.AIPhotoBonusInvokeOpenAPIAsync<AiPhotoBonusDTO>(aiPhotoBonusRequest, CRM3OpenApiUrlConfig.AIPhotoBonus_GetCountByUserId);
                if (response != null && response.Code == 1 && response.Data != null && response.Data.bizCode == 1 && response.Data.data != null)
                {
                    reVerifyCount+=response.Data.data.reIdentifyCount;
                }
                //v1版本复审单数
                 reVerifyCount += await posTicketBonusRepo.CountAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify && t.IsMcOutSource && t.IsApportion != false, readPreference: ReadPreference.PrimaryPreferred);
                ViewBag.ReVerifyCount = reVerifyCount;
                //失败工单 拍照积分
                var posTicketFailCount = await posTicketBonusRepo.CountAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.Fail && t.IsMcOutSource && t.IsApportion != false, readPreference: ReadPreference.PrimaryPreferred);
                ViewBag.PosTicketFailCount = posTicketFailCount;
                //跳过工单 拍照积分
                var posTicketJumpOverCount = await posTicketBonusRepo.CountAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.WaitApprove && t.IsMcOutSource && t.IsApportion == false && t.ErrorOrderType == PosTicketErrorOrderType.JumpOver, readPreference: ReadPreference.PrimaryPreferred);
                ViewBag.PosTicketJumpOverCount = posTicketJumpOverCount;
                //抽样复审工单
                var mallSampleReVerifyCount = await mallReceiptSampleReVerifyTaskRepo.CountAsync(t => mallIDList.Contains(t.MallID));
                ViewBag.MallSampleReVerifyCount = mallSampleReVerifyCount;
                //今日抽样复审总数
                var mallSRRDayCount = await mallReceiptSampleReVerifyRecordRepo.CountAsync(t => mallIDList.Contains(t.MallID) && t.CreateTime > DateTime.Now.Date);
                //今日抽样复审错误数
                var mallSRRDayFailCount = await mallReceiptSampleReVerifyRecordRepo.CountAsync(t => mallIDList.Contains(t.MallID) && t.ReceiptSampleReVerifyStatus == ReceiptSampleReVerifyStatus.Error && t.CreateTime > DateTime.Now.Date);
                //今日抽样复审错误比率
                var failRatio = mallSRRDayCount == 0 ? 0 : Math.Floor(((decimal)mallSRRDayFailCount / (decimal)mallSRRDayCount) * 100);
                ViewBag.SampleReVerifyFailRatio = failRatio;

            }
            return View();
        }
        /// <summary>
        /// 猫酷众包-拍照积分列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McPosTicketBonusList)]
        public async Task<ActionResult> McPosTicketBonusList()
        {
            var mallIDList = await GetReceiptMallIDList();

            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource && midList.Contains(t.MallID));
            if (mallIDList != null && mallIDList.Count > 0)
            {
                //var mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                var mallList = await mallRepo.GetListAsync(t => mallIDList.Contains(t.ID) && t.Status == Status.Normal);
                ViewBag.MallList = mallList;
            }

            return View();
        }

        /// <summary>
        /// 猫酷众包-拍照积分列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.McPosTicketBonusList)]
        public async Task<ActionResult> McPosTicketBonusListView(long? mid, DateTime? applytimestart, DateTime? applytimeend, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isInvoiceAutomaticPass, PosTicketErrorOrderType? errorOrderType, bool? isAssignOrIntervene, string mobile, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //if (mallId.HasValue && mallId.Value == 0)
            //{
            //    mallId = null;
            //}
            var mallIDList = await GetReceiptMallIDList();

            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource && midList.Contains(t.MallID));
            if (mallIDList != null && mallIDList.Count > 0)
            {
                //List<long> mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                var posTicketBonusList = await posTicketBonusRepo.OutSourceGetList(mallIDList, mid, applytimeStart: applytimestart, applytimeEnd: applytimeend, tradetimestart: tradetimestart, tradetimeend: tradetimeend, approvedtimestart: approvedtimestart, approvedtimeend: approvedtimeend, status: status, verifyErrCode: verifyErrCode, isInvoiceAutomaticPass: isInvoiceAutomaticPass, errorOrderType: errorOrderType, isAssignOrIntervene: isAssignOrIntervene, mobile: mobile, receiptActionStatus: receiptActionStatus, receiptSampleReVerifyStatus: receiptSampleReVerifyStatus, pageIndex: pageIndex, pageSize: pageSize);
                long count = await posTicketBonusRepo.OutSourceGetCount(mallIDList, mid, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus);
                var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

                if (posTicketBonusList?.Count > 0)
                {
                    var posIDList = posTicketBonusList.Select(t => t.ID).ToList();
                    var mRSRRRecordList = await mallReceiptSampleReVerifyRecordRepo.GetListAsync(t => posIDList.Contains(t.RefID));
                    ViewBag.MallReceiptSampleReVerifyRecordList = mRSRRRecordList;
                }
                ViewBag.PosTicketBonusList = posTicketBonusList;
                ViewBag.pager = pager;
            }

            return View();
        }

        /// <summary>
        /// 猫酷众包-拍照积分批量驳回
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McPosTicketBonusEdit)]
        public async Task<ActionResult> DoMcPosTicketBonusBatchRejectSubmit(List<int> idList, string rvReplyReason, string reason, RVReplyMaxType rvReplyMaxType,BillTypeEnum billType)
        {
            DateTime curTime = DateTime.Now;
            int isSuccessNumber = 0;
            int isErrNumber = 0;
            try
            {
                if (idList?.Count > 0)
                {
                    foreach (var item in idList)
                    {
                        //调用代理
                        var entity = await posTicketBonusRepo.GetAsync(x => x.ID == item);
                        if (entity != null)
                        {
                            if (entity.DelStatus == Status.Deleted)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                            }

                            if (entity.Status != PosTicketBonusStatus.Fail)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                            }

                            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == item,
                                 PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject)
                                 .Set(t => t.Reason, reason)
                                 .Set(t => t.VerifyTime, null)
                                 .Set(t => t.VerifyMsg, "")
                                 .Set(t => t.RVReplyMaxType, rvReplyMaxType)
                                 .Set(t => t.RVReplyReason, rvReplyReason)
                                 .Set(t => t.ApprovedTime, curTime)
                                 .Set(t => t.ApproverID, Identity.CMSUser.ID)
                                 .Set(t => t.Approver, Identity.CMSUser.Name));

                            if (posTicketBonus == null)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }

                            #region 消息中心推送1.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", posTicketBonus.Reason);
                                parameters.Add("applyTime", posTicketBonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "point",
                                    BusinessNodeId = "pointcheckfail",
                                    MallId = (int)posTicketBonus.MallID,
                                    Parameters = parameters,
                                    UserId = posTicketBonus.UID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAsync(templateMessage);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                            #region 消息中心推送2.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", posTicketBonus.Reason);
                                parameters.Add("applyTime", posTicketBonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "point",
                                    Event = "pointcheckfail",
                                    MallId = posTicketBonus.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = posTicketBonus.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {
                            }
                            #endregion

                            var rvRecord = new Entity.OutSourcing.ReceiptVerifyRecord()
                            {
                                MallID = posTicketBonus.MallID,
                                MallName = posTicketBonus.MallName,
                                PosTicketBonusID = posTicketBonus.ID,
                                PosTicketBonusUploadTime = posTicketBonus.CreateTime,
                                CreatorID = Identity.CMSUser.ID,
                                Creator = Identity.CMSUser.Name,
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,

                                ReceiptVerifyType = ReceiptVerifyType.AgainVerify,
                                ReceiptVerifyStatus = ReceiptVerifyStatus.Reject,
                                RejectReason = reason,
                                RVReplyMaxType = rvReplyMaxType,
                                RVReplyReason = rvReplyReason,
                                FinalReceiptVerifyStatus = ReceiptVerifyStatus.Reject,
                                FinalRejectReason = reason,
                                FinalRVReplyMaxType = rvReplyMaxType,
                                FinalRVReplyReason = rvReplyReason,
                                IsAgainVerify = true,

                                ApprovedStartTime = curTime,
                                ApprovedEndTime = curTime,
                                AuditBillType=billType
                            };

                            await receiptVerifyRecordRepo.InsertAsync(rvRecord);

                            isSuccessNumber = isSuccessNumber + 1;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            if (idList != null && idList.Count > 0)
            {
                if (isSuccessNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 1 } });
                }
                else if (isErrNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 2 } });
                }
                else
                {
                    return Json(new { success = true, data = new { type = 3, isSuccessNumber = isSuccessNumber, isErrNumber = isErrNumber } });
                }

            }
            return Json(new { success = true, data = new { type = 1 } });
        }

        /// <summary>
        /// 猫酷众包-根据商场ID获取商场快捷回复
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetMcMallQuickReplyListByMallID(long mallID)
        {
            //快捷回复
            var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
            if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
            {
                var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                {
                    rvMallQuickReplyList = new List<RVMallQuickReply>();
                    foreach (var item in rvBaseQuickReplyList)
                    {
                        rvMallQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = item.ReplyType,
                            ReplyContent = item.ReplyContent,
                            ReplyMaxType = item.ReplyMaxType
                        });
                    }
                }
            }

            return Json(new { data = rvMallQuickReplyList });
        }

        /// <summary>
        /// 猫酷众包-指派介入审核动作列表--根据RefID
        /// </summary>
        /// <param name="refID"></param>
        /// <returns></returns>
        public async Task<ActionResult> RVApproveActionLogByRefIDListView(long refID)
        {
            ViewBag.list = await rvApproveActionLogRepo.GetListAsync(t => t.RefID == refID, sortExp: t => t.ID, sortType: SortType.Ascending);
            return View();
        }

        /// <summary>
        /// 猫酷众包-导出拍照积分列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.McPosTicketBonusListExcel)]
        public async Task<JsonResult> ExportMcPosTicketBonusByCondition(long? mid, DateTime? applytimestart, DateTime? applytimeend, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isInvoiceAutomaticPass, PosTicketErrorOrderType? errorOrderType, bool? isAssignOrIntervene, string mobile, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int exportCount = 200000)
        {
            var mallIDList = await GetReceiptMallIDList();

            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource && midList.Contains(t.MallID));
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            //var mallIDList = mallConfigList.Select(t => t.MallID).ToList();

            long count = await posTicketBonusRepo.OutSourceGetCount(mallIDList, mid, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus);

            if (count > 0)
            {
                var search = new
                {
                    MallIDList = mallIDList,
                    MallID = mid,
                    ApplyTimeStart = applytimestart,
                    ApplyTimeEnd = applytimeend,
                    TradeTimeStart = tradetimestart,
                    TradeTimeEnd = tradetimeend,
                    ApprovedTimeStart = approvedtimestart,
                    ApprovedTimeEnd = approvedtimeend,
                    Status = status,
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = 0;
                exportexcel.ExportExcelType = ExportExcelType.McPosTicketBonusList;
                exportexcel.FilterExp = search.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    int pagesize = 2000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    var list = await posTicketBonusRepo.OutSourceGetListExport(mallIDList, mid, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus, pagesize, null);
                    DataTable filedt = new DataTable();
                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "猫酷众包拍照积分列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/PosTicketBonus/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                        //string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        //var shoplist = await shopRepo.GetListAsync(x => x.MallID == mallId.Value && x.Status == Status.Normal);
                        var idList = list.Select(t => t.ID).ToList();
                        var rdList = await receiptDiscernResultRepo.GetListAsync(t => idList.Contains(t.RefID));
                        if (list.Count < pagesize)
                        {
                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetMcPosTicketBonusDataTable(list, rdList), filePath, fileName);
                        }
                        else
                        {
                            var firstdt = DownExcelBLL.GetMcPosTicketBonusDataTable(list, rdList);
                            filedt.Merge(firstdt);
                            var tempid = list[list.Count - 1].ID;
                            int fileindex = 1;
                            for (int i = 1; i < pagecount; i++)
                            {
                                var _list = await posTicketBonusRepo.OutSourceGetListExport(mallIDList, mid, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus, pagesize, tempid);
                                if (_list != null && _list.Count() > 0)
                                {
                                    int index = i + 1;
                                    var _idList = _list.Select(t => t.ID).ToList();
                                    var _rdList = await receiptDiscernResultRepo.GetListAsync(t => _idList.Contains(t.RefID));

                                    tempid = _list[_list.Count() - 1].ID;

                                    var tempdt = DownExcelBLL.GetMcPosTicketBonusDataTable(_list, _rdList);
                                    filedt.Merge(tempdt);

                                    if (filedt.Rows.Count == exportCount)
                                    {
                                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                        fileindex++;
                                        filedt.Clear();
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }

                            if (filedt.Rows.Count > 0)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                filedt.Clear();
                            }
                        }

                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/PosTicketBonus/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Request.GetServerMapPath("~/Temp/PosTicketBonus/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "PosTicketBonus/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "PosTicketBonus", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

        }
        /// <summary>
        /// 导出自研AI识别详细信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.McPosTicketBonusListExcel)]
        public async Task<JsonResult> ExporttMcPosTicketSelfDevAI(long? mallid, DateTime? applytimestart, DateTime? applytimeend, int exportCount = 200000)
        {
            long count = 0;

            count = await selfDevelopDiscernBasicRepo.SelfDevelopDiscernGetCount(mallid, applytimestart, applytimeend);
            if (count > 0)
            {
                var vm = Json(new
                {
                    MallID = mallid,
                    ApplyTimeStart = applytimestart,
                    ApplyTimeEnd = applytimeend,
                });

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = 0;
                exportexcel.ExportExcelType = ExportExcelType.McPosTicketSelfDevAI;
                exportexcel.FilterExp = vm.ToString();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);


                try
                {
                    int pagesize = 2000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    DataTable filedt = new DataTable();
                    List<OcrBasic> list;

                    list = await selfDevelopDiscernBasicRepo.SelfDevelopDiscernExport(mallid, applytimestart, applytimeend, pagesize, null);
                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "自研AI识别详细信息";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/SelfDevelopDiscern/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        if (list.Count < pagesize)
                        {
                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetMcPosTicketSelfDevAIDataTable(list), filePath, fileName);
                        }
                        else
                        {
                            var firstdt = DownExcelBLL.GetMcPosTicketSelfDevAIDataTable(list);
                            filedt.Merge(firstdt);
                            var tempid = list[list.Count - 1].ID;
                            int fileindex = 1;
                            for (int i = 1; i < pagecount; i++)
                            {
                                List<OcrBasic> _list;
                                _list = await selfDevelopDiscernBasicRepo.SelfDevelopDiscernExport(mallid, applytimestart, applytimeend, pagesize, tempid);
                                if (_list != null && _list.Count() > 0)
                                {
                                    tempid = _list[_list.Count() - 1].ID;

                                    var tempdt = DownExcelBLL.GetMcPosTicketSelfDevAIDataTable(_list);
                                    filedt.Merge(tempdt);

                                    if (filedt.Rows.Count == exportCount)
                                    {
                                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                        fileindex++;
                                        filedt.Clear();
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }
                            if (filedt.Rows.Count > 0)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                filedt.Clear();
                            }
                        }
                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/SelfDevelopDiscern/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Request.GetServerMapPath("~/Temp/SelfDevelopDiscern/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "SelfDevelopDiscern/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "SelfDevelopDiscern", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }

                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
        }
        /// <summary>
        /// 导出抽样复审信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.McPosTicketBonusListExcel)]
        public async Task<JsonResult> ExporttMcPosTicketReVerify(long? mallid, DateTime? applytimestart, DateTime? applytimeend, int exportCount = 200000)
        {
            long count = 0;

            count = await mallReceiptSampleReVerifyRecordRepo.GetCount(mallid, applytimestart, applytimeend);
            if (count > 0)
            {
                var vm = Json(new
                {
                    MallID = mallid,
                    ApplyTimeStart = applytimestart,
                    ApplyTimeEnd = applytimeend,
                });

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = 0;
                exportexcel.ExportExcelType = ExportExcelType.McPosTicketReVerify;
                exportexcel.FilterExp = vm.ToString();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);


                try
                {
                    int pagesize = 2000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    DataTable filedt = new DataTable();
                    List<MallReceiptSampleReVerifyRecord> list;

                    list = await mallReceiptSampleReVerifyRecordRepo.GetExportList(mallid, applytimestart, applytimeend, pagesize, null);
                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "抽样复审列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/ReVerifyRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        if (list.Count < pagesize)
                        {
                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetMcPosTicketReVerifyDataTable(list), filePath, fileName);
                        }
                        else
                        {
                            var firstdt = DownExcelBLL.GetMcPosTicketReVerifyDataTable(list);
                            filedt.Merge(firstdt);
                            var tempid = list[list.Count - 1].ID;
                            int fileindex = 1;
                            for (int i = 1; i < pagecount; i++)
                            {
                                List<MallReceiptSampleReVerifyRecord> _list;
                                _list = await mallReceiptSampleReVerifyRecordRepo.GetExportList(mallid, applytimestart, applytimeend, pagesize, tempid);
                                if (_list != null && _list.Count() > 0)
                                {
                                    tempid = _list[_list.Count() - 1].ID;

                                    var tempdt = DownExcelBLL.GetMcPosTicketReVerifyDataTable(_list);
                                    filedt.Merge(tempdt);

                                    if (filedt.Rows.Count == exportCount)
                                    {
                                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                        fileindex++;
                                        filedt.Clear();
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }
                            if (filedt.Rows.Count > 0)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                filedt.Clear();
                            }
                        }
                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/ReVerifyRecord/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Request.GetServerMapPath("~/Temp/ReVerifyRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "SelfDevelopDiscern/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "ReVerifyRecord", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //if (isFlag)
                            //{
                            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            //}
                            //else
                            //{
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            //}

                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
        }
        /// <summary>
        /// 猫酷众包-获取拍照积分审核记录数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> McReceiptVerifyRecordCount()
        {
            DateTime currentTime = DateTime.Now;
            var count = await receiptVerifyRecordRepo.CountAsync(t => t.CreatorID == Identity.CMSUser.ID && t.CreateTime >= currentTime.Date && t.CreateTime <= currentTime && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), readPreference: ReadPreference.PrimaryPreferred);

            return Json(new { success = true, count = count });
        }

        /// <summary>
        /// 退出审核
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ReturnReceiptVerify(long id, long? type, long curRVRecordID)
        {
            var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == id, readPreference: ReadPreference.PrimaryPreferred);
            if (posTicketBonus != null)
            {
                var rvRecord = await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.PosTicketBonusID == posTicketBonus.ID && t.ID == curRVRecordID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving,
                         ReceiptVerifyRecordRepo.Update.Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                         .Set(t => t.ApprovedEndTime, DateTime.Now)
                         .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                         .Set(t => t.Updator, Identity.CMSUser.Name)
                         .Set(t => t.UpdateTime, DateTime.Now));

                if (rvRecord == null)
                {
                    return Json(new { success = false, e = "你当前拍照积分的审核任务已被处理！" });
                }

                if (type.HasValue && type.Value == 1)
                {
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.ReVerifyLock, false));
                }
                else
                {
                    var approverList = posTicketBonus.ApproverList;
                    approverList.Remove(Identity.CMSUser.ID);
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.ApproverList, approverList));
                }

            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 退出审核
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CancelReceiptVerifyRecord(long id)
        {
            var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => t.ID == id && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving, readPreference: ReadPreference.PrimaryPreferred);
            if (rvRecord == null)
            {
                return Json(new { success = false, err = "你当前拍照积分的审核任务已被处理！" });
            }

            if (rvRecord.ReceiptVerifyType == ReceiptVerifyType.AgainVerify || rvRecord.ReceiptVerifyType == ReceiptVerifyType.ErrorVerify)
            {

            }
            else if (rvRecord.ReceiptVerifyType == ReceiptVerifyType.ReVerify)
            {
                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus != Status.Deleted && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify, PosTicketBonusRepo.Update.Set(t => t.ReVerifyLock, false));
            }
            else
            {
                var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus != Status.Deleted && t.Status == PosTicketBonusStatus.WaitApprove, readPreference: ReadPreference.PrimaryPreferred);
                if (posTicketBonus != null)
                {
                    var approverList = posTicketBonus.ApproverList;
                    approverList.Remove(rvRecord.CreatorID);
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.ApproverList, approverList));
                }
            }

            await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.ID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving,
                   ReceiptVerifyRecordRepo.Update.Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                   .Set(t => t.ApprovedEndTime, DateTime.Now)
                   .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                   .Set(t => t.Updator, Identity.CMSUser.Name)
                   .Set(t => t.UpdateTime, DateTime.Now));

            return Json(new { success = true });
        }

        /// <summary>
        /// 小票拍照积分详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> McPosTicketBonusDetail(long? id)
        {
            var currentuser = "";
            if (id.HasValue)
            {
                var posTicketBonus = await posTicketBonusRepo.GetAsync(id.Value);

                if (posTicketBonus != null)
                {
                    currentuser = posTicketBonus.Approver;
                    List<ReceiptVerifyStatus> rvStatusList = new List<ReceiptVerifyStatus>() { ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject, ReceiptVerifyStatus.JumpOver, ReceiptVerifyStatus.AssignMallApprove };
                    var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == id.Value && rvStatusList.Contains(t.ReceiptVerifyStatus));
                    //var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == id.Value && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject));
                    ViewBag.ReceiptVerifyRecordList = rvRecordList;

                    var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.RefID == id.Value && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    ViewBag.ReceiptDiscernResult = rdResult;
                }
                ViewBag.PosTicketBonus = posTicketBonus;
                //ViewBag.currentuser = ; //!string.IsNullOrEmpty(currentuser) ? currentuser : Identity.CMSUser.Name;
            }

            return View();
        }

        /// <summary>
        /// 没有待审核记录
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerify, PermissionList.McReReceiptVerify)]
        public async Task<ActionResult> McNotReceiptVerify(long? type)
        {
            bool isCheckApportionTimes = false;
            //行动类型(0:初审；1:复审；2:抽样复审)
            var actionType = 0;
            //复审
            if (type.HasValue && type.Value == 1)
            {
                actionType = 1;
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.McReReceiptVerify);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
            }
            //抽样复审
            else if (type.HasValue && type.Value == 2)
            {
                actionType = 2;
                //TODO 判断抽样复审权限判断
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.RVReceiptSampleReVerifyEdit);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
            }
            //初审
            else
            {
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.McReceiptVerify);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
                isCheckApportionTimes = true;
            }

            var mallIDList = await GetReceiptMallIDList(isCheckApportionTimes);
            PhotoBonusStaticModel photoBonusStaticModel = null;
           
            //v2AI版本
            photoBonusStaticModel = await _AIReceiptVerifyBusiness.GetPhotoBonusStatic(mallIDList, actionType, Identity.CMSUser.ID, Identity.CMSUser.Name);
           
            ViewBag.IsReVerify = photoBonusStaticModel.IsReVerify;
            ViewBag.MallReceiptSampleReVerifyTask = photoBonusStaticModel.MallReceiptSampleReVerifyTask;
            ViewBag.VerifyCount = photoBonusStaticModel.VerifyCount;
            ViewBag.PosTicketBonus = photoBonusStaticModel.PosTicketBonus;
            ViewBag.ActionType = actionType;
            ViewBag.GoUrl = photoBonusStaticModel.GoUrl;
            ViewBag.currentuser = Identity.CMSUser.Name;
            return View();
        }

        /// <summary>
        /// 猫酷众包-小票拍照积分编辑
        /// </summary>
        /// <param name="type">类型(1:复审,其他:审核)</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerify, PermissionList.McReReceiptVerify)]
        public async Task<ActionResult> McPosTicketBonusEdit(long? type)
        {
            bool isCheckApportionTimes = false;
            if (type.HasValue && type.Value == 1)
            {
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.McReReceiptVerify);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
            }
            else
            {
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.McReceiptVerify);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
                isCheckApportionTimes = true;
            }
            ViewBag.currentuser = Identity.CMSUser.Name;
            //开启配置的商场
            var mallIDList = await GetReceiptMallIDList(isCheckApportionTimes);
            int isReVerify = 0;
            PosTicketBonus posTicketBonus = null;
            Entity.OutSourcing.ReceiptVerifyRecord rvRecord = null;
            //开启配置的商场
            if (mallIDList == null || mallIDList.Count == 0)
            {
                if (type.HasValue && type.Value == 1)
                {
                    //return RedirectToAction("McNotReceiptVerify", "OutSource",new { type=1});
                    return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McNotReceiptVerify?type=1");
                }
                else
                {
                    return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McNotReceiptVerify");
                    //return RedirectToAction("McNotReceiptVerify", "OutSource");
                }
            }

            //复审
            if (type.HasValue && type.Value == 1)
            {
                isReVerify = 1;

                //审核中的单据
                rvRecord = await receiptVerifyRecordRepo.GetAsync(t => mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving && t.CreatorID == Identity.CMSUser.ID && t.ReceiptVerifyType == ReceiptVerifyType.ReVerify, readPreference: ReadPreference.PrimaryPreferred);
                if (rvRecord != null)
                {
                    posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus != Status.Deleted && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify && t.IsMcOutSource && t.IsApportion != false, readPreference: ReadPreference.PrimaryPreferred);
                    //posTicketBonus = posTicketBonusList.FirstOrDefault(t => t.ID == rvRecord.PosTicketBonusID && t.IsReVerify);
                    if (posTicketBonus == null)
                    {
                        await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.ID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving,
                           ReceiptVerifyRecordRepo.Update.Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                           .Set(t => t.ApprovedEndTime, DateTime.Now)
                           .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                           .Set(t => t.Updator, Identity.CMSUser.Name)
                           .Set(t => t.UpdateTime, DateTime.Now));

                        return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McPosTicketBonusEdit?type=1");
                    }
                }
                else
                {
                    posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify && t.ReVerifyLock != true && t.IsMcOutSource && t.IsApportion != false && t.IsInvoiceAutomaticPass != true, PosTicketBonusRepo.Update.Set(t => t.ReVerifyLock, true), sortExp: t => t.CreateTime, sortType: SortType.Ascending);

                    if (posTicketBonus == null)
                    {
                        return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McNotReceiptVerify?type=1");
                    }
                }

                //当前需要复审的拍照积分记录的审核记录
                List<ReceiptVerifyStatus> rvStatusList = new List<ReceiptVerifyStatus>() { ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject, ReceiptVerifyStatus.JumpOver, ReceiptVerifyStatus.AssignMallApprove };
                var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == posTicketBonus.ID && rvStatusList.Contains(t.ReceiptVerifyStatus), readPreference: ReadPreference.PrimaryPreferred);
                //var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == posTicketBonus.ID && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), readPreference: ReadPreference.PrimaryPreferred);
                ViewBag.ReceiptVerifyRecordList = rvRecordList;

                //所有需要复审的拍照积分记录
                var posTicketBonusList = await posTicketBonusRepo.GetListAsync(t => t.DelStatus != Status.Deleted && mallIDList.Contains(t.MallID) && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify && t.ReVerifyLock != true && t.IsMcOutSource, null, sortExp: t => t.CreateTime, sortType: SortType.Ascending, readPreference: ReadPreference.PrimaryPreferred);
                //所有需要复审的拍照积分数
                ViewBag.ReVerifyCount = posTicketBonusList.Count;
            }
            else//初审
            {
                //审核中的单据
                rvRecord = await receiptVerifyRecordRepo.GetAsync(t => mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving && t.CreatorID == Identity.CMSUser.ID && t.ReceiptVerifyType == ReceiptVerifyType.Verify, readPreference: ReadPreference.PrimaryPreferred);
                if (rvRecord != null)
                {
                    posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus != Status.Deleted && t.Status == PosTicketBonusStatus.WaitApprove && !t.IsReVerify && t.IsMcOutSource && t.IsApportion != false, readPreference: ReadPreference.PrimaryPreferred);
                    if (posTicketBonus == null)
                    {
                        await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.ID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving,
                           ReceiptVerifyRecordRepo.Update.Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                           .Set(t => t.ApprovedEndTime, DateTime.Now)
                           .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                           .Set(t => t.Updator, Identity.CMSUser.Name)
                           .Set(t => t.UpdateTime, DateTime.Now));

                        //return RedirectToAction("McNotReceiptVerify", "OutSource");
                        return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McPosTicketBonusEdit");
                    }
                }
                else
                {
                    ////获取小票审核规则配置
                    //var rvRule = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
                    //var verfiyNumber = rvRule != null ? rvRule.ReceiptVerifyNumber : 1;

                    ////锁定未审核的拍照积分记录
                    //posTicketBonus = await posTicketBonusRepo.GetFindOneUpdatePosTiketBonus(mallIDList, Identity.CMSUser.ID, verfiyNumber);
                    posTicketBonus = await _AIReceiptVerifyBusiness.GetFindOneUpdatePosTiketBonus(mallIDList, Identity.CMSUser.ID);

                    if (posTicketBonus == null)
                    {
                        //return RedirectToAction("McNotReceiptVerify", "OutSource");
                        return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McNotReceiptVerify");
                    }
                }

                //当天审核单数
                DateTime currentTime = DateTime.Now;
                var count = await receiptVerifyRecordRepo.CountAsync(t => t.CreatorID == Identity.CMSUser.ID && t.ApprovedEndTime >= currentTime.Date && t.ApprovedEndTime <= currentTime && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), readPreference: ReadPreference.PrimaryPreferred);
                ViewBag.VerifyCount = count;
            }

            if (posTicketBonus == null)
            {
                return View();
            }
            ///获取商场配置
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == posTicketBonus.MallID);
            ///是否显示AI小票识别结果
            bool isShowResult = true;
            if (mallConfig != null && mallConfig.IsNotShowReceiptDiscernResult)
            {
                isShowResult = false;
            }

            if (isShowResult)
            {
                ///小票AI识别结果记录
                var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.RefID == posTicketBonus.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                {
                    var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                    if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                    {
                        var shopList = await shopRepo.GetShopListByCondition(posTicketBonus.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                        if (shopList != null && shopList.Count > 0)
                        {
                            ViewBag.orcShop = shopList[0];
                            ViewBag.ocrShopID = shopList[0].ID;
                        }
                    }
                }
                ViewBag.ReceiptDiscernResult = rdResult;
                ViewBag.IsShowResult = 1;
            }

            if (rvRecord == null)
            {
                rvRecord = new Entity.OutSourcing.ReceiptVerifyRecord()
                {
                    MallID = posTicketBonus.MallID,
                    MallName = posTicketBonus.MallName,
                    PosTicketBonusID = posTicketBonus.ID,
                    PosTicketBonusUploadTime = posTicketBonus.CreateTime,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name
                };

                if (isReVerify == 1)
                {
                    rvRecord.IsReVerify = true;
                    rvRecord.ReceiptVerifyType = ReceiptVerifyType.ReVerify;
                }
                await receiptVerifyRecordRepo.InsertAsync(rvRecord);
            }

            //当前小票审核记录
            ViewBag.CurrentReceiptVerifyRecord = rvRecord;
            ViewBag.IsReVerify = isReVerify;

            //快捷回复
            var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == posTicketBonus.MallID && t.Status == Status.Normal);
            if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
            {
                var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                {
                    rvMallQuickReplyList = new List<RVMallQuickReply>();
                    foreach (var item in rvBaseQuickReplyList)
                    {
                        rvMallQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = item.ReplyType,
                            ReplyContent = item.ReplyContent,
                            ReplyMaxType = item.ReplyMaxType
                        });
                    }
                }
            }

            ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;

            ViewBag.PosTicketBonus = posTicketBonus;

            return View();
        }

        /// <summary>
        /// 猫酷众包-小票拍照积分编辑
        /// </summary>
        /// <param name="type">类型(1:复审,其他:审核)</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McAgainReceiptVerify)]
        public async Task<ActionResult> McPosTicketBonusAgainEdit(long id)
        {
            var mallIDList = await GetReceiptMallIDList();
            //开启配置的商场
            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource);
            if (mallIDList != null && mallIDList.Count > 0)
            {
                List<RVApprovedActionRole> appActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
                //var mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal && t.Status == PosTicketBonusStatus.Fail && !appActionList.Contains(t.RVApprovedActionRole), readPreference: ReadPreference.PrimaryPreferred);
                if (posTicketBonus != null)
                {
                    ///小票AI识别结果记录
                    var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.RefID == posTicketBonus.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                    {
                        var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                        if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                        {
                            var shopList = await shopRepo.GetShopListByCondition(posTicketBonus.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                            if (shopList != null && shopList.Count > 0)
                            {
                                ViewBag.orcShop = shopList[0];
                            }
                        }
                    }
                    ViewBag.ReceiptDiscernResult = rdResult;
                    var rvrsList = new List<ReceiptVerifyStatus> { ReceiptVerifyStatus.Approving, ReceiptVerifyStatus.Reject };
                    var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => t.PosTicketBonusID == posTicketBonus.ID && t.ReceiptVerifyType == ReceiptVerifyType.AgainVerify && rvrsList.Contains(t.ReceiptVerifyStatus), readPreference: ReadPreference.PrimaryPreferred);
                    //if (rvRecord != null && rvRecord.CreatorID != Identity.CMSUser.ID)
                    //{
                    //    ViewBag.PosTicketBonus = posTicketBonus;
                    //    ViewBag.IsExeAgainVerify = 1;
                    //    return View();
                    //}
                    if (rvRecord != null)
                    {
                        if (rvRecord.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving && rvRecord.CreatorID == Identity.CMSUser.ID)
                        {

                        }
                        else
                        {
                            ViewBag.PosTicketBonus = posTicketBonus;
                            ViewBag.IsExeAgainVerify = 1;
                            return View();
                        }
                    }
                    if (rvRecord == null)
                    {
                        rvRecord = new Entity.OutSourcing.ReceiptVerifyRecord()
                        {
                            MallID = posTicketBonus.MallID,
                            MallName = posTicketBonus.MallName,
                            PosTicketBonusID = posTicketBonus.ID,
                            PosTicketBonusUploadTime = posTicketBonus.CreateTime,
                            CreatorID = Identity.CMSUser.ID,
                            Creator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID,
                            Updator = Identity.CMSUser.Name,
                            ReceiptVerifyType = ReceiptVerifyType.AgainVerify,
                            IsAgainVerify = true
                        };

                        await receiptVerifyRecordRepo.InsertAsync(rvRecord);
                    }

                    //当前小票审核记录
                    ViewBag.CurrentReceiptVerifyRecord = rvRecord;

                    //当前需要复审的拍照积分记录的审核记录
                    List<ReceiptVerifyStatus> rvStatusList = new List<ReceiptVerifyStatus>() { ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject, ReceiptVerifyStatus.JumpOver, ReceiptVerifyStatus.AssignMallApprove };
                    var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == posTicketBonus.ID && rvStatusList.Contains(t.ReceiptVerifyStatus), readPreference: ReadPreference.PrimaryPreferred);
                    //var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == posTicketBonus.ID && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), readPreference: ReadPreference.PrimaryPreferred);
                    ViewBag.ReceiptVerifyRecordList = rvRecordList;

                    //快捷回复
                    //var qrlist = await receiptVerifyQuickReplyRepo.GetListAsync(x => x.IsDel == false, null, t => t.ID, SortType.Descending);
                    //var qrlist = await quickReplyRepo.GetListAsync(x => x.MallID == posTicketBonus.MallID && x.IsDel == false, null, t => t.ID, SortType.Descending);
                    //ViewBag.qrlist = qrlist;

                    var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == posTicketBonus.MallID && t.Status == Status.Normal);
                    if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
                    {
                        var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                        if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                        {
                            rvMallQuickReplyList = new List<RVMallQuickReply>();
                            foreach (var item in rvBaseQuickReplyList)
                            {
                                rvMallQuickReplyList.Add(new RVMallQuickReply()
                                {
                                    ReplyType = item.ReplyType,
                                    ReplyContent = item.ReplyContent
                                });
                            }
                        }
                    }

                    ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
                }
                ViewBag.PosTicketBonus = posTicketBonus;
            }

            ViewBag.currentuser = Identity.CMSUser.Name;

            return View();
        }

        /// <summary>
        /// 小票拍照积分编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerify, PermissionList.McReReceiptVerify, PermissionList.McJumpOverReceiptVerify)]
        public async Task<ActionResult> DoMcPosTicketBonusEdit(string op, string postData, long rvRecordID)
        {
            var flag = false;
            try
            {
                var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => t.ID == rvRecordID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving, readPreference: ReadPreference.PrimaryPreferred);
                if (rvRecord == null)
                {
                    return Json(new { success = flag, isGotoDetailPage = true, err = "你当前拍照积分的审核任务已被处理！" });
                }

                if (string.IsNullOrWhiteSpace(postData))
                {
                    return Json(new { success = flag, err = "需要提交小票数据！" });
                }

                var model = JsonConvert.DeserializeObject<PosTicketBonus>(postData, settings);
                //调用代理
                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == model.ID);

                if (entity == null)
                {
                    return Json(new { success = flag, err = "查询不到当前小票！" });
                }

                if (entity != null && entity.DelStatus == Status.Deleted)
                {
                    return Json(new { success = flag, err = "已被用户撤销，请审核下一个" });
                }
                if (op == "1" && entity != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                {
                    return Json(new { success = flag, err = "消费时间不能大于当前时间" });
                }

                entity.BonusAction = BonusAction.Cost;

                if (op != "0")
                {
                    IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                    var card = await userAgent.GetMallCard(mallID: model.MallID, userID: model.UID);

                    if (card == null)
                    {
                        return Json(new { success = flag, err = "该会员卡不存在(调用代理)" });
                    }
                    entity.UID = card.UID;
                    entity.CardNo = card.CardNo;
                    entity.Mobile = card.Mobile;
                }

                //var request = new Service.ContractModel.AddReceiptVerifyRecordRequest()
                //{
                //    ID = rvRecordID,
                //    MallID = entity.MallID,
                //    PosTicketBonusID = model.ID,
                //    ApprovedEndTime = DateTime.Now,
                //    ReceiptVerifyStatus = ReceiptVerifyStatus.Approved,
                //    TradeTime = model.TradeTime,
                //    Amount = model.Amount,
                //    ShopID = model.ShopID,
                //    ShopName = model.ShopName,
                //    DeviceID = model.DeviceID,
                //    SerialNo = model.SerialNo,
                //    Desc = model.Desc,
                //    RejectReason = model.Reason,
                //    RVReplyMaxType = model.RVReplyMaxType
                //};

                //if (op == "1")//审核通过
                //{
                //    request.ReceiptVerifyStatus = ReceiptVerifyStatus.Approved;
                //}
                //else if (op == "0")//驳回
                //{
                //    request.ReceiptVerifyStatus = ReceiptVerifyStatus.Reject;
                //}
                //else if (op == "2")
                //{
                //    request.ReceiptVerifyStatus = ReceiptVerifyStatus.AssignMallApprove;
                //}

                entity = await posTicketBonusRepo.GetAsync(x => x.ID == model.ID);
                if (entity != null && (entity.Status == PosTicketBonusStatus.Approved || entity.Status == PosTicketBonusStatus.Reject))
                {
                    await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.ID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving, ReceiptVerifyRecordRepo.Update
                        .Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                        .Set(t => t.UpdateTime, DateTime.Now)
                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                        .Set(t => t.Updator, Identity.CMSUser.Name));
                    return Json(new { success = flag, isGotoDetailPage = true, err = "当前拍照积分的审核任务已被处理！" });
                }

                //拍照积分单与小票审核单状态匹配检查
                var isPass = await PosTicketBonusStatusChecked(entity, rvRecord);
                if (!isPass)
                {
                    return Json(new { success = flag, isGotoDetailPage = true, err = "你提交的小票审核任务与当前拍照积分单状态不符，已被直接取消！" });
                }

                //之前调用接口形式修改小票审核记录，现改为直接修改
                rvRecord.MallID = entity.MallID;
                rvRecord.PosTicketBonusID = model.ID;
                rvRecord.ApprovedEndTime = DateTime.Now;
                rvRecord.ReceiptVerifyStatus = ReceiptVerifyStatus.Approved;
                rvRecord.TradeTime = model.TradeTime;
                rvRecord.Amount = model.Amount;
                rvRecord.ShopID = model.ShopID;
                rvRecord.ShopName = model.ShopName;
                rvRecord.DeviceID = model.DeviceID;
                rvRecord.SerialNo = model.SerialNo;
                rvRecord.Desc = model.Desc;
                rvRecord.RejectReason = model.Reason;
                rvRecord.RVReplyMaxType = model.RVReplyMaxType;
                rvRecord.RVReplyReason = model.RVReplyReason;
                rvRecord.AuditBillType = model.AuditBillType;

                if (op == "1")//审核通过
                {
                    rvRecord.ReceiptVerifyStatus = ReceiptVerifyStatus.Approved;
                }
                else if (op == "0")//驳回
                {
                    rvRecord.ReceiptVerifyStatus = ReceiptVerifyStatus.Reject;
                }
                else if (op == "2")
                {
                    rvRecord.ReceiptVerifyStatus = ReceiptVerifyStatus.AssignMallApprove;
                }

                await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvRecord.ID, rvRecord, writeConcern: WriteConcern.Acknowledged);

                //复审
                if (rvRecord.ReceiptVerifyType == ReceiptVerifyType.ReVerify)
                {
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.PosTicketBonusID, PosTicketBonusRepo.Update.Set("IsReVerify", false), writeConcern: WriteConcern.Acknowledged);
                }

                return Json(new { success = true });
                //Service.ContractModel.ResponseModel response = null;
                //try
                //{
                //    response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddReceiptVerifyRecordAsync(request);
                //}
                //catch { }

                //if (response.Code == 1)
                //{
                //    return Json(new { success = true });
                //}
                //else
                //{
                //    return Json(new { success = false, err = "积分操作失败，" + response.Message });
                //}

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });

        }

        #region 拍照积分单与小票审核单状态匹配检查
        /// <summary>
        /// 拍照积分单与小票审核单状态匹配检查
        /// </summary>
        /// <param name="posTicketBonus"></param>
        /// <param name="rvRecord"></param>
        /// <returns></returns>
        private async Task<bool> PosTicketBonusStatusChecked(PosTicketBonus posTicketBonus, ReceiptVerifyRecord rvRecord)
        {
            if (posTicketBonus == null || rvRecord == null)
            {
                return false;
            }
            var flag = true;
            //重审判断
            if (posTicketBonus.Status == PosTicketBonusStatus.Fail && rvRecord.ReceiptVerifyType != ReceiptVerifyType.AgainVerify)
            {
                flag = false;
            }
            //初审判断
            if (posTicketBonus.Status == PosTicketBonusStatus.WaitApprove && !posTicketBonus.IsReVerify && posTicketBonus.IsApportion && rvRecord.ReceiptVerifyType != ReceiptVerifyType.Verify)
            {
                flag = false;
            }
            //复审判断
            if (posTicketBonus.Status == PosTicketBonusStatus.WaitApprove && posTicketBonus.IsReVerify && posTicketBonus.IsApportion && rvRecord.ReceiptVerifyType != ReceiptVerifyType.ReVerify)
            {
                flag = false;
            }
            //异常审核判断(跳过审核)
            if (posTicketBonus.Status == PosTicketBonusStatus.WaitApprove && !posTicketBonus.IsApportion && posTicketBonus.RVApprovedActionRole == 0 && rvRecord.ReceiptVerifyType != ReceiptVerifyType.ErrorVerify)
            {
                flag = false;
            }
            //审核动作角色判断(不等于0属于指派介入)
            if (posTicketBonus.RVApprovedActionRole != 0)
            {
                flag = false;
            }

            //拍照积分单状态与小票审核单不一致直接取消掉小票审核单
            if (!flag)
            {
                await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.ID, ReceiptVerifyRecordRepo.Update
                        .Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                        .Set(t => t.UpdateTime, DateTime.Now)
                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                        .Set(t => t.Updator, Identity.CMSUser.Name));
                return false;
            }

            return true;
        }
        #endregion
        /// <summary>
        /// 小票拍照积分重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McPosTicketBonusEdit)]
        public async Task<ActionResult> DoMcPosTicketBonusReSubmit(long id)
        {
            try
            {
                //调用代理
                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == id);
                if (entity != null)
                {
                    if (entity.DelStatus == Status.Deleted)
                    {
                        return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                    }

                    if (entity.TradeTime.HasValue && DateTime.Now < entity.TradeTime.Value)
                    {
                        return Json(new { success = false, err = "消费时间不能大于当前时间" });
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == entity.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }
                    if (entity.TradeTime.HasValue && entity.TradeTime.Value.AddDays(day) < entity.CreateTime)
                    {
                        return Json(new { success = false, err = "提交时间超出消费时间" + day + "天，审核失败！" });
                    }

                    Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                    {
                        MallID = entity.MallID,
                        ShopID = entity.ShopID ?? entity.ShopID.Value,
                        Amount = entity.Amount,
                        TradeSerialNo = entity.SerialNo,
                        TradeTime = entity.TradeTime.Value,
                        UserID = entity.UID,
                        DeviceID = entity.DeviceID,
                        Channel = 4,
                        BonusChannel = ConsBonusOrigin.PhotoBonus,
                        IsComplate = true,
                        OpreateUserID = Identity.CMSUser.ID,
                        OpreateUserName = Identity.CMSUser.Name,
                        RefID = entity.ID.ToString(),
                        PayType = entity.PayType
                    };

                    var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(request);
                    if (response.Code == 1)
                    {
                        await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                    }
                    else
                    {
                        if (response.Code == 1001)
                        {
                            return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                        }
                        else if (response.Code == 3 || response.Code == 8)
                        {
                            await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject).Set(t => t.Reason, response.Message).Set(t => t.VerifyErrCode, 0).Set(t => t.VerifyMsg, "").Set(t => t.VerifyTime, null).Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                            return Json(new { success = true, data = new { type = 2, Reason = response.Message, Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
                        }
                        else
                        {
                            return Json(new { success = false, err = "积分操作失败，" + response.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true, data = new { type = 1, Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
        }

        /// <summary>
        /// 小票拍照积分重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McPosTicketBonusEdit)]
        public async Task<ActionResult> DoMcPosTicketBonusBatchReSubmit(List<int> idList)
        {
            int isSuccessNumber = 0;
            int isErrNumber = 0;
            try
            {
                if (idList != null && idList.Count > 0)
                {
                    foreach (var item in idList)
                    {
                        //调用代理
                        var entity = await posTicketBonusRepo.GetAsync(x => x.ID == item);
                        if (entity != null)
                        {
                            if (entity.DelStatus == Status.Deleted)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                            }

                            if (entity.TradeTime.HasValue && DateTime.Now < entity.TradeTime.Value)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "消费时间不能大于当前时间" });
                            }

                            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == entity.MallID);
                            int day = 7;
                            if (mallconfig != null)
                            {
                                day = mallconfig.ConsumeDay;
                            }
                            if (entity.TradeTime.HasValue && entity.TradeTime.Value.AddDays(day) < entity.CreateTime)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "提交时间超出消费时间" + day + "天，审核失败！" });
                            }

                            Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                            {
                                MallID = entity.MallID,
                                ShopID = entity.ShopID ?? entity.ShopID.Value,
                                Amount = entity.Amount,
                                TradeSerialNo = entity.SerialNo,
                                TradeTime = entity.TradeTime.Value,
                                UserID = entity.UID,
                                DeviceID = entity.DeviceID,
                                Channel = 4,
                                BonusChannel = ConsBonusOrigin.PhotoBonus,
                                IsComplate = true,
                                OpreateUserID = Identity.CMSUser.ID,
                                OpreateUserName = Identity.CMSUser.Name,
                                RefID = entity.ID.ToString(),
                                PayType = entity.PayType
                            };

                            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(request);
                            if (response.Code == 1)
                            {
                                isSuccessNumber = isSuccessNumber + 1;
                                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                            }
                            else
                            {
                                if (response.Code == 1001)
                                {
                                    isErrNumber = isErrNumber + 1;
                                    //return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                                }
                                else if (response.Code == 3 || response.Code == 8)
                                {
                                    await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject).Set(t => t.Reason, response.Message).Set(t => t.VerifyErrCode, 0).Set(t => t.VerifyMsg, "").Set(t => t.VerifyTime, null).Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                                    isErrNumber = isErrNumber + 1;
                                    //return Json(new { success = true, data = new { type = 2, Reason = response.Message, Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
                                }
                                else
                                {
                                    isErrNumber = isErrNumber + 1;
                                    //return Json(new { success = false, err = "积分操作失败，" + response.Message });
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            if (idList != null && idList.Count > 0)
            {
                if (isSuccessNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 1 } });
                }
                else if (isErrNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 2 } });
                }
                else
                {
                    return Json(new { success = true, data = new { type = 3, isSuccessNumber = isSuccessNumber, isErrNumber = isErrNumber } });
                }

            }
            return Json(new { success = true, data = new { type = 1 } });
        }

        #region 小票审核记录列表
        /// <summary>
        /// 猫酷众包-小票审核记录列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerifyRecordList)]
        public async Task<ActionResult> McReceiptVerifyRecordList()
        {
            var mallIDList = await GetReceiptMallIDList();

            if (mallIDList != null && mallIDList.Count > 0)
            {
                var mallList = await mallRepo.GetListAsync(t => mallIDList.Contains(t.ID) && t.Status == Status.Normal);
                ViewBag.MallList = mallList;
            }
            return View();
        }

        /// <summary>
        /// 猫酷众包-拍照积分列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerifyRecordList)]
        public async Task<ActionResult> McReceiptVerifyRecordListView(long? mid, DateTime? approvedStartTime, DateTime? approvedStartTimeEnd, DateTime? approvedEndTime, DateTime? approvedEndTimeEnd, ReceiptVerifyStatus? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            bool hasMcRVRListAll = Util.CheckLoginUtil.IsHasPermission(PermissionList.McRVRListAll);
            long currentUser = Identity.CMSUser.ID;
            if (hasMcRVRListAll)
            {
                currentUser = 0;
            }
            var mallIDList = await GetReceiptMallIDList();
            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource);
            if (mallIDList != null && mallIDList.Count > 0)
            {
                //List<long> mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                var receiptVerifyRecordList = await receiptVerifyRecordRepo.OutSourceGetList(mallIDList, mid, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, pageIndex, pageSize);
                long count = await receiptVerifyRecordRepo.OutSourceGetCount(mallIDList, mid, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser);
                var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

                ViewBag.ReceiptVerifyRecordList = receiptVerifyRecordList;
                ViewBag.pager = pager;
            }

            return View();
        }

        /// <summary>
        /// 小票审核记录导出
        /// </summary>
        /// <param name="approvedStartTime"></param>
        /// <param name="approvedStartTimeEnd"></param>
        /// <param name="approvedEndTime"></param>
        /// <param name="approvedEndTimeEnd"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.McReceiptVerifyRecordListExcel)]
        public async Task<JsonResult> McExportRVRecordByCondition(long? mid, DateTime? approvedStartTime, DateTime? approvedStartTimeEnd, DateTime? approvedEndTime, DateTime? approvedEndTimeEnd, ReceiptVerifyStatus? status, int exportCount = 200000)
        {
            bool hasMcRVRListAll = Util.CheckLoginUtil.IsHasPermission(PermissionList.McRVRListAll);
            long currentUser = Identity.CMSUser.ID;
            if (hasMcRVRListAll)
            {
                currentUser = 0;
            }
            var mallIDList = await GetReceiptMallIDList();
            //var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource);
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            //var mallIDList = mallConfigList.Select(t => t.MallID).ToList();

            long count = await receiptVerifyRecordRepo.OutSourceGetCount(mallIDList, mid, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser);
            if (count > 0)
            {
                var search = new
                {
                    MallIDList = mallIDList,
                    ApprovedStartTime = approvedStartTime,
                    ApprovedStartTimeEnd = approvedStartTimeEnd,
                    ApprovedEndTime = approvedEndTime,
                    ApprovedEndTimeEnd = approvedEndTimeEnd,
                    Status = status,
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = 0;
                exportexcel.ExportExcelType = ExportExcelType.McReceiptVerifyRecordList;
                exportexcel.FilterExp = search.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    int pagesize = 2000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    DataTable filedt = new DataTable();
                    var list = await receiptVerifyRecordRepo.OutSourceGetListExport(mallIDList, mid, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, pagesize, null);
                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "猫酷众包小票审核记录列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/ReceiptVerifyRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                        //string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        //Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetMcReceiptVerifyRecordDataTable(list), filePath, fileName);
                        if (list.Count < pagesize)
                        {
                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetMcReceiptVerifyRecordDataTable(list), filePath, fileName);
                        }
                        else
                        {
                            var firstdt = DownExcelBLL.GetMcReceiptVerifyRecordDataTable(list);
                            filedt.Merge(firstdt);
                            var tempid = list[list.Count - 1].ID;
                            int fileindex = 1;
                            for (int i = 1; i < pagecount; i++)
                            {
                                var _list = await receiptVerifyRecordRepo.OutSourceGetListExport(mallIDList, mid, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, pagesize, tempid);
                                if (_list != null && _list.Count() > 0)
                                {
                                    tempid = _list[_list.Count() - 1].ID;
                                    var tempdt = DownExcelBLL.GetMcReceiptVerifyRecordDataTable(_list);
                                    filedt.Merge(tempdt);

                                    if (filedt.Rows.Count == exportCount)
                                    {
                                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                        fileindex++;
                                        filedt.Clear();
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }

                            if (filedt.Rows.Count > 0)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                filedt.Clear();
                            }
                        }

                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/ReceiptVerifyRecord/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Request.GetServerMapPath("~/Temp/ReceiptVerifyRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "ReceiptVerifyRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "ReceiptVerifyRecord", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //if (isFlag)
                            //{
                            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            //}
                            //else
                            //{
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            //}
                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
        }
        #endregion

        #region 拍照积分快捷回复
        //[CheckPermission(PermissionList.PosTicketQuickReplyList)]
        //public ActionResult QuickReply(long mallID)
        //{
        //    return View();
        //}

        //[CheckPermission(PermissionList.PosTicketQuickReplyList)]
        //public async Task<ActionResult> QuickReplyListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 20)
        //{
        //    var list = await quickReplyRepo.GetList(mallID, pageIndex, pageSize);
        //    long count = await quickReplyRepo.GetCount(mallID);
        //    var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

        //    ViewBag.list = list;
        //    ViewBag.pager = pager;
        //    return View();
        //}

        //[HttpPost]
        //[CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        //public async Task<JsonResult> DoQuickReplySave(string postData)
        //{
        //    bool flag = false;
        //    string msg = string.Empty;

        //    try
        //    {
        //        if (!string.IsNullOrEmpty(postData))
        //        {
        //            var model = JsonConvert.DeserializeObject<QuickReply>(postData, settings);
        //            model.UpdatorID = Identity.CMSUser.ID;
        //            model.Updator = Identity.CMSUser.Name;
        //            model.UpdateTime = DateTime.Now;
        //            if (model.ID == 0)
        //            {
        //                var temp = await quickReplyRepo.GetListAsync(x => x.MallID == model.MallID && x.ReplyType == model.ReplyType && x.IsDel == false);
        //                if (temp != null && temp.Count > 0)
        //                {
        //                    return Json(new { success = flag, err = "回复类型已存在！" });
        //                }

        //                model.CreatorID = Identity.CMSUser.ID;
        //                model.Creator = Identity.CMSUser.Name;
        //                model.CreateTime = DateTime.Now;
        //                await quickReplyRepo.InsertAsync(model);
        //            }
        //            else
        //            {
        //                var temp = await quickReplyRepo.GetListAsync(x => x.MallID == model.MallID && x.ReplyType == model.ReplyType && x.IsDel == false && x.ID != model.ID);
        //                if (temp != null && temp.Count > 0)
        //                {
        //                    return Json(new { success = flag, err = "回复类型已存在！" });
        //                }

        //                var orginModel = await quickReplyRepo.GetAsync(model.ID);
        //                var oldomcc = orginModel.ToBsonDocument();
        //                await quickReplyRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
        //            }

        //            //成功
        //            flag = true;
        //            return Json(new { success = flag });
        //        }
        //        else
        //        {
        //            return Json(new { success = flag, err = "数据错误，请重试！" });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = flag, err = ex.Message });
        //    }

        //}

        //[HttpPost]
        //[CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        //public async Task<JsonResult> DoDelQuickReply(long id, long mallId)
        //{
        //    var flag = false;
        //    try
        //    {
        //        if (id > 0)
        //        {
        //            var model = await quickReplyRepo.GetAsync(t => t.ID == id);
        //            if (model != null)
        //            {
        //                var oldmcc = model.ToBsonDocument();

        //                model.IsDel = true;
        //                model.UpdatorID = Identity.CMSUser.ID;
        //                model.Updator = Identity.CMSUser.Name;
        //                model.UpdateTime = DateTime.Now;

        //                await quickReplyRepo.UpdateAsync(t => t.ID == id, model, oldmcc);

        //                flag = true;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = flag, err = ex.Message });
        //    }
        //    return Json(new { success = flag });
        //}

        //[HttpPost]
        //[CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        //public async Task<JsonResult> CheckReplyTypeIsExist(long id, long mallId, string replytype)
        //{
        //    try
        //    {
        //        if (!string.IsNullOrEmpty(replytype))
        //        {
        //            var model = await quickReplyRepo.GetAsync(t => t.MallID == mallId && t.ReplyType == replytype && t.ID != id && t.IsDel == false);
        //            if (model != null)
        //            {
        //                return Json(new { success = false, err = "回复类型已存在" });
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, err = ex.Message });
        //    }

        //    return Json(new { success = true });
        //}
        #endregion

        #region 小票规则配置
        /// <summary>
        /// 猫酷众包-小票规则配置-平台层
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerifyRuleConfig)]
        public async Task<ActionResult> McReceiptVerifyRuleConfig()
        {
            var config = await receiptVerifyRuleConfigRepo.GetAsync(t => t.ID > 0 && t.Status == Status.Normal);
            var quickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
            ViewBag.ReceiptVerifyRuleConfig = config;
            ViewBag.RVBaseQuickReplyList = quickReplyList;
            return View();
        }

        /// <summary>
        /// 猫酷众包-小票规则配置编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="quickReplyData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptVerifyRuleConfig)]
        public async Task<ActionResult> DoMcReceiptVerifyRuleConfig(string postData, string quickReplyData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ReceiptVerifyRuleConfig>(postData, settings);
                    //调用代理
                    var entity = await receiptVerifyRuleConfigRepo.GetAsync(x => x.ID == model.ID);
                    var oldentity = entity.ToBsonDocument();
                    if (entity != null)
                    {
                        entity.ReceiptVerifyNumber = model.ReceiptVerifyNumber;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.UpdateTime = DateTime.Now;
                        await receiptVerifyRuleConfigRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                    }
                    else
                    {
                        return Json(new { success = false, err = "参数错误，不存在该数据" });
                    }
                }

                if (!string.IsNullOrEmpty(quickReplyData))
                {
                    var quickReplyList = JsonConvert.DeserializeObject<List<RVBaseQuickReply>>(quickReplyData, settings);
                    if (quickReplyList != null && quickReplyList.Count > 0)
                    {
                        foreach (var item in quickReplyList)
                        {
                            await rvBaseQuickReplyRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                                RVBaseQuickReplyRepo.Update.Set(t => t.ReplyContent, item.ReplyContent)
                                .Set(t => t.UpdateTime, DateTime.Now)
                                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                .Set(t => t.Updator, Identity.CMSUser.Name)
                                );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 猫酷众包-小票商场层规则列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallRuleConfigList)]
        public async Task<ActionResult> McRVMallRuleConfigList()
        {
            var mallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal);
            ViewBag.MallList = mallList;
            return View();
        }

        /// <summary>
        /// 猫酷众包-小票商场层规则列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallRuleConfigList)]
        public async Task<ActionResult> McRVMallRuleConfigListView(long? mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await rvMallRuleConfigRepo.GetList(mallID, pageIndex, pageSize);
            long count = await rvMallRuleConfigRepo.GetCount(mallID);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            if (list?.Count > 0)
            {
                var rvMallRuleConfigList = Mc.ClientUser.Util.ModelConverter.ConvertObject<List<RVMallRuleConfig>, List<McRVMallRuleConfigViewModel>>(list);
                //启用相关状态
                List<Mallcoo.PMS.Contract.Enums.MaintStatus> maintStatus = new List<Mallcoo.PMS.Contract.Enums.MaintStatus>()
                {
                    Mallcoo.PMS.Contract.Enums.MaintStatus.OnExpire,
                    Mallcoo.PMS.Contract.Enums.MaintStatus.Delayed,
                    Mallcoo.PMS.Contract.Enums.MaintStatus.Normal
                };

                foreach (var item in rvMallRuleConfigList)
                {
                    var appStoreDetail = await _AIReceiptVerifyBusiness.GetAppStoreDetail(item.MallID);
                    if (appStoreDetail == null)
                    {
                        item.MaintTypeName = "无";
                        item.MaintStatus = 0;
                        continue;
                    }

                    item.MaintTypeName = appStoreDetail.ProdName;
                    item.MaintStatus = 3;
                    if (appStoreDetail.MaintStatus.HasValue && maintStatus.Contains(appStoreDetail.MaintStatus.Value))
                    {
                        item.MaintStatus = 1;
                        if (appStoreDetail.EndTime>DateTime.Now&&appStoreDetail.EndTime.AddDays(-30) < DateTime.Now)
                        {
                            item.MaintStatus = 2;
                        }
                    }
                }

                ViewBag.RVMallRuleConfigList = rvMallRuleConfigList;
            }

            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 猫酷众包-小票商场层规则修改是否启用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> UpdateMallRuleIsEnable(long id, int type)
        {
            var config = await rvMallRuleConfigRepo.GetAsync(t => t.ID == id && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (config == null)
            {
                return Json(new { success = false, err = "参数错误，不存在此配置" });
            }

            var oldomcc = config.ToBsonDocument();
            if (type == 1)
            {
                config.IsEnable = true;
            }
            else
            {
                config.IsEnable = false;
            }
            config.UpdateTime = DateTime.Now;
            config.UpdatorID = Identity.CMSUser.ID;
            config.Updator = Identity.CMSUser.Name;

            await rvMallRuleConfigRepo.UpdateAsync(t => t.ID == config.ID, config, oldomcc);
            return Json(new { success = true });
        }

        /// <summary>
        /// 猫酷众包-小票规则配置-商场层
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallRuleConfig)]
        public async Task<ActionResult> McRVMallRuleConfig(long? id)
        {
            //平台快捷回复
            List<RVMallQuickReply> baseQuickReplyList = null;
            if (id.HasValue && id.Value > 0)
            {
                //商场规则配置
                var config = await rvMallRuleConfigRepo.GetAsync(t => t.ID == id.Value && t.Status == Status.Normal);
                if (config != null)
                {
                    var mall = await mallRepo.GetAsync(t => t.ID == config.MallID && t.Status == Status.Normal);
                    if (mall != null)
                    {
                        config.MallName = mall.Name;
                    }
                    //商场快捷回复
                    var quickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == config.MallID && t.Status == Status.Normal);
                    if (quickReplyList != null && quickReplyList.Count > 0)
                    {
                        //平台快捷回复
                        baseQuickReplyList = quickReplyList.Where(t => t.IsBase).ToList();

                        //商场自定义快捷回复
                        var rvMallQuickReplyList = quickReplyList.Where(t => !t.IsBase).ToList();
                        ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
                    }
                    ViewBag.RVMallRuleConfig = config;
                }
            }
            else
            {
                var rvMallRuleConfigList = await rvMallRuleConfigRepo.GetListAsync(t => t.Status == Status.Normal);
                var mallIDList = new List<long>();
                if (rvMallRuleConfigList != null && rvMallRuleConfigList.Count > 0)
                {
                    mallIDList = rvMallRuleConfigList.Select(t => t.MallID).ToList();
                }
                var mallList = await mallRepo.GetListAsync(t => !mallIDList.Contains(t.ID) && t.Status == Status.Normal);
                ViewBag.MallList = mallList;
            }

            //平台快捷回复
            var baseQRList = await rvBaseQuickReplyRepo.GetListAsync();
            if (baseQRList != null && baseQRList.Count > 0)
            {
                if (baseQuickReplyList == null || baseQuickReplyList.Count == 0)
                {
                    baseQuickReplyList = new List<RVMallQuickReply>();
                    baseQRList.ForEach(t => baseQuickReplyList.Add(new RVMallQuickReply()
                    {
                        ReplyType = t.ReplyType,
                        ReplyMaxType = t.ReplyMaxType,
                        ReplyContent = t.ReplyContent
                    }));
                }
                else
                {
                    var replyTypeList = baseQuickReplyList.Select(t => t.ReplyType).ToList();
                    var notExistQRList = baseQRList.Where(t => !replyTypeList.Contains(t.ReplyType)).ToList();
                    if (notExistQRList != null && notExistQRList.Count > 0)
                    {
                        notExistQRList.ForEach(t => baseQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = t.ReplyType,
                            ReplyMaxType = t.ReplyMaxType,
                            ReplyContent = t.ReplyContent
                        }));
                    }
                }
            }

            ViewBag.BaseQuickReplyList = baseQuickReplyList;
            //获取小票审核规则配置
            var rvRule = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
            ViewBag.ReceiptVerifyRuleConfig = rvRule;
            return View();
        }
        /// <summary>
        /// 猫酷众包-小票规则配置-商场层-获取商场配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallRuleConfig)]
        public async Task<ActionResult> GetMallConfig(long mallId)
        {
            var mallConfig = await mallConfigRepo.GetAsync(x => x.MallID == mallId, includeFieldExp: t => new { t.IsMallcooOutSource, t.ConsumeDay, t.IsUserInfo, t.IsManyPhoto, t.PhotoNumber });
            if (mallConfig == null)
                mallConfig = new MallConfig();
            return Json(new { data = mallConfig });
        }

        /// <summary>
        /// 猫酷众包-小票规则配置—商场层编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="quickReplyData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallRuleConfig, PermissionList.ReceiptMallRuleConfig)]
        public async Task<ActionResult> DoMcRVMallRuleConfig(string postData, string quickReplyData, bool? isMall = false)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<RVMallRuleConfig>(postData, settings);
                    if (model.ID > 0)
                    {
                        //调用代理
                        var entity = await rvMallRuleConfigRepo.GetAsync(x => x.ID == model.ID);
                        var oldentity = entity.ToBsonDocument();
                        if (entity != null)
                        {
                            //运营层（众包层）修改时
                            if (!isMall.HasValue || !isMall.Value)
                            {
                                entity.IsOpenApportionTimes = model.IsOpenApportionTimes;
                                entity.ApportionStartTime = model.ApportionStartTime;
                                entity.ApportionEndTime = model.ApportionEndTime;
                                entity.UserDayReceiptDiscernLimit = model.UserDayReceiptDiscernLimit;
                                entity.UserDayReceiptSubmitLimit = model.UserDayReceiptSubmitLimit;
                                entity.ReceiptVerifyNumber = model.ReceiptVerifyNumber;
                            }
                            entity.IsInvoiceAutomaticPass = model.IsInvoiceAutomaticPass;
                            entity.MaxAmonut = model.MaxAmonut;
                            entity.SynthesizeConfidence = model.SynthesizeConfidence;
                            entity.TradeTimeConfidence = model.TradeTimeConfidence;
                            entity.AmountConfidence = model.AmountConfidence;
                            entity.ShopConfidence = model.ShopConfidence;
                            entity.SerialNoConfidence = model.SerialNoConfidence;
                            entity.WholeConfidence = model.WholeConfidence;
                            entity.ReceiptTemplateConfidence = model.ReceiptTemplateConfidence;
                            entity.SubSynthesizeConfidence = model.SubSynthesizeConfidence;
                            entity.SubTradeTimeConfidence = model.SubTradeTimeConfidence;
                            entity.SubAmountConfidence = model.SubAmountConfidence;
                            entity.SubShopConfidence = model.SubShopConfidence;
                            entity.SubSerialNoConfidence = model.SubSerialNoConfidence;
                            entity.SubWholeConfidence = model.SubWholeConfidence;
                            entity.SubReceiptTemplateConfidence = model.SubReceiptTemplateConfidence;
                            //entity.ArtificialAuditLimitAmonut = model.ArtificialAuditLimitAmonut;
                            entity.AssignShopLimitAmonut = model.AssignShopLimitAmonut;
                            entity.ReceptionBonusLimitAmonut = model.ReceptionBonusLimitAmonut;
                            entity.BonusTicketTypeDefinition = model.BonusTicketTypeDefinition;
                            entity.IncludedBonusAmountTypeDefinition = model.IncludedBonusAmountTypeDefinition;
                            entity.ConsumeAmountDefinition = model.ConsumeAmountDefinition;
                            entity.ConsumeTimeDefinition = model.ConsumeTimeDefinition;
                            entity.SerialNumberDefinition = model.SerialNumberDefinition;
                            entity.OtherSpecialDefinition = model.OtherSpecialDefinition;
                            entity.IsPrevSelectShop = model.IsPrevSelectShop;
                            entity.MallName = model.MallName;
                            entity.DiscernServiceType = model.DiscernServiceType;
                            entity.IsSupplementVoucherPic = model.IsSupplementVoucherPic;
                            entity.IsOpenSuboptimalConfidence = model.IsOpenSuboptimalConfidence;
                            entity.SupplementVoucherGuide = model.SupplementVoucherGuide;

                            entity.PassSampleReVerifyProprotion = model.PassSampleReVerifyProprotion;
                            entity.ShopSampleReVerifyConfigList = model.ShopSampleReVerifyConfigList;
                            entity.SampleReVerifyMinAmount = model.SampleReVerifyMinAmount;
                            entity.IsSkipConfirmPage = model.IsSkipConfirmPage;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.UpdateTime = DateTime.Now;
                            await rvMallRuleConfigRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数错误，不存在该数据" });
                        }
                    }
                    else
                    {
                        //新增时判断该商场规则是否已存在
                        var rvMallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == model.MallID, readPreference: ReadPreference.PrimaryPreferred);
                        if (rvMallRule != null)
                        {
                            return Json(new { success = false, err = "该商场规则已存在。" });
                        }
                        //如果是SaaS商场层新增默认设置启用状态
                        if (isMall.HasValue && isMall.Value)
                        {
                            model.IsEnable = true;
                        }
                        var mall = await mallRepo.GetAsync(t => t.ID == model.MallID && t.Status == Status.Normal);
                        if (mall != null)
                        {
                            model.MallName = mall.Name;
                        }
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.UpdateTime = DateTime.Now;
                        await rvMallRuleConfigRepo.InsertAsync(model);
                    }

                    if (!string.IsNullOrEmpty(quickReplyData))
                    {
                        var quickReplyList = JsonConvert.DeserializeObject<List<RVMallQuickReply>>(quickReplyData, settings);
                        if (quickReplyList != null && quickReplyList.Count > 0)
                        {
                            var updateList = quickReplyList.Where(t => t.ID > 0).ToList();
                            var insertList = quickReplyList.Where(t => t.ID == 0).ToList();
                            if (updateList != null && updateList.Count > 0)
                            {
                                var updateIDList = updateList.Select(t => t.ID).ToList();
                                await rvMallQuickReplyRepo.DeleteManyAsync(t => t.MallID == model.MallID && !updateIDList.Contains(t.ID) && t.Status == Status.Normal);
                                foreach (var item in updateList)
                                {
                                    var posUpdate = RVMallQuickReplyRepo.Update.Set(t => t.ReplyType, item.ReplyType)
                                        .Set(t => t.ReplyContent, item.ReplyContent)
                                        .Set(t => t.UpdateTime, DateTime.Now)
                                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                        .Set(t => t.Updator, Identity.CMSUser.Name);

                                    if (!item.IsBase)
                                    {
                                        posUpdate = posUpdate.Set(t => t.ReplyMaxType, item.ReplyMaxType);
                                    }
                                    await rvMallQuickReplyRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, posUpdate);
                                    //await rvMallQuickReplyRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                                    //    RVMallQuickReplyRepo.Update.Set(t => t.ReplyType, item.ReplyType)
                                    //    .Set(t => t.ReplyContent, item.ReplyContent)
                                    //    .Set(t => t.UpdateTime, DateTime.Now)
                                    //    .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                    //    .Set(t => t.Updator, Identity.CMSUser.Name)
                                    //    );
                                }
                            }

                            if (insertList != null && insertList.Count > 0)
                            {
                                //await rvMallQuickReplyRepo.InsertBatchAsync(insertList);
                                foreach (var item in insertList)
                                {
                                    item.CreatorID = Identity.CMSUser.CreatorID;
                                    item.Creator = Identity.CMSUser.Creator;
                                    item.UpdatorID = Identity.CMSUser.CreatorID;
                                    item.Updator = Identity.CMSUser.Creator;
                                    await rvMallQuickReplyRepo.InsertAsync(item);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 猫酷众包-小票商户层规则列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVShopRuleConfigList)]
        public async Task<ActionResult> McRVShopRuleConfigList()
        {
            var mallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal);
            ViewBag.MallList = mallList;
            return View();
        }

        /// <summary>
        /// 猫酷众包-小票商户层规则列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVShopRuleConfigList)]
        public async Task<ActionResult> McRVShopRuleConfigListView(long? mallID, long? shopID, string shopName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var rvShopRuleConfigList = await rvShopRuleConfigRepo.GetList(mallID, shopID, shopName, pageIndex, pageSize);
            long count = await rvShopRuleConfigRepo.GetCount(mallID, shopID, shopName);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.RVShopRuleConfigList = rvShopRuleConfigList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 猫酷众包-小票商户层规则修改是否启用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> UpdateShopRuleIsEnable(long id, int type)
        {
            var config = await rvShopRuleConfigRepo.GetAsync(t => t.ID == id && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (config == null)
            {
                return Json(new { success = false, err = "参数错误，不存在此配置" });
            }

            var oldomcc = config.ToBsonDocument();
            if (type == 1)
            {
                config.IsEnable = true;
            }
            else
            {
                config.IsEnable = false;
            }
            config.UpdateTime = DateTime.Now;
            config.UpdatorID = Identity.CMSUser.ID;
            config.Updator = Identity.CMSUser.Name;

            await rvShopRuleConfigRepo.UpdateAsync(t => t.ID == config.ID, config, oldomcc);
            return Json(new { success = true });
        }


        /// <summary>
        /// 猫酷众包-小票规则配置-商户层
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVShopRuleConfig)]
        public async Task<ActionResult> McRVShopRuleConfig(long? id, long mId = 0, long shopId = 0)
        {

            if ((id.HasValue && id.Value > 0) || (mId > 0 && shopId > 0))
            {
                RVShopRuleConfig config;

                if (id.HasValue && id.Value > 0)
                {
                    //商场规则配置
                    config = await rvShopRuleConfigRepo.GetAsync(t => t.ID == id.Value && t.Status == Status.Normal);
                }
                else
                {
                    config = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == mId && t.ShopID == shopId && t.Status == Status.Normal);
                }
                if (config != null)
                {
                    var mall = await mallRepo.GetAsync(t => t.ID == config.MallID && t.Status == Status.Normal);
                    if (mall != null)
                    {
                        config.MallName = mall.Name;
                    }
                    var shop = await shopRepo.GetAsync(t => t.ID == config.ShopID && t.Status == Status.Normal);
                    if (shop != null)
                    {
                        config.ShopName = shop.Name;
                    }
                    var templateList = await _OCRShopTemplateRepo.GetListAsync(x => x.MallID == config.MallID && x.ShopID == config.ShopID && x.Status != Status.Deleted, sortExp: s => s.TemplateCode, sortType: SortType.Ascending);
                    if (templateList == null)
                        templateList = new List<Entity.OCRTemplate.OcrShopTemplate>();
                    ViewBag.TemplateList = templateList;
                    var rvMallRuleConfig = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == config.MallID);
                    ViewBag.RvMallRuleConfig = rvMallRuleConfig;
                }
                ViewBag.RVShopRuleConfig = config;
            }
            else
            {
                var mallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal);
                ViewBag.MallList = mallList;
            }

            return View();
        }

        /// <summary>
        /// 获取商家列表数据
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopListByMallID(long? mallId)
        {
            List<object> dataList = new List<object>();
            if (mallId.HasValue && mallId.Value > 0)
            {
                var rvShopRuleConfigList = await rvShopRuleConfigRepo.GetListAsync(t => t.MallID == mallId.Value && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                var shopIDList = new List<long>();
                if (rvShopRuleConfigList != null && rvShopRuleConfigList.Count > 0)
                {
                    shopIDList = rvShopRuleConfigList.Select(t => t.ShopID).ToList();
                }
                var shopList = await shopRepo.GetListAsync(t => t.MallID == mallId && !shopIDList.Contains(t.ID) && t.Status == Status.Normal);
                if (shopList != null)
                {
                    foreach (var shop in shopList)
                    {
                        dataList.Add(new
                        {
                            ID = shop.ID,
                            Name = shop.Name,
                            //Floor = shop.FloorName,
                            Logo = shop.Logo ?? "",
                        });
                    }
                }
            }

            return Json(new { total = dataList.Count(), shops = dataList });
        }
        /// <summary>
        /// 猫酷众包-小票规则配置-商户层-获取商场配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVShopRuleConfig, PermissionList.ReceiptShopRuleConfig)]
        public async Task<JsonResult> GetRVMallRuleConfig(long? mallId)
        {
            var result = new RVMallRuleConfig();
            if (mallId.HasValue && mallId.Value > 0)
            {
                result = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mallId.Value && t.Status == Status.Normal);
            }
            return Json(new { data = result });
        }
        /// <summary>
        /// 猫酷众包-小票规则配置-商户层编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVShopRuleConfig, PermissionList.ReceiptShopRuleConfig)]
        public async Task<ActionResult> DoMcRVShopRuleConfig(string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<RVShopRuleConfig>(postData, settings);

                    //流水号去重开关关闭时,验证商场是否添加强单号商户
                    if (!model.IsSerialNumRemoveDuplicate)
                    {
                        var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == model.MallID);
                        if (mallConfig != null && mallConfig.StrongSerialNumberShopList?.Count > 0 && mallConfig.StrongSerialNumberShopList.Contains(model.ShopID))
                        {
                            return Json(new { success = false, err = "该商户已开启小票强单号模式，需开启流水号去重" });
                        }
                    }

                    if (model.ID > 0)
                    {
                        //调用代理
                        var entity = await rvShopRuleConfigRepo.GetAsync(x => x.ID == model.ID);
                        var oldentity = entity.ToBsonDocument();
                        if (entity != null)
                        {
                            //entity.IsParticipateBonus = model.IsParticipateBonus;
                            entity.ShopCanBonusReceiptList = model.ShopCanBonusReceiptList;
                            entity.ShopNoBonusReceiptList = model.ShopNoBonusReceiptList;
                            entity.ShopTicketGuideList = model.ShopTicketGuideList;
                            //entity.ReplyRuleDesc = model.ReplyRuleDesc;
                            entity.ShopBonusType = model.ShopBonusType;
                            entity.NoMoreLimitAmonut = model.NoMoreLimitAmonut;
                            entity.NoMoreShopBonusType = model.NoMoreShopBonusType;
                            entity.NoMoreLimitAmonutDesc = model.NoMoreLimitAmonutDesc;
                            entity.MoreLimitAmonut = model.MoreLimitAmonut;
                            entity.MoreShopBonusType = model.MoreShopBonusType;
                            entity.MoreLimitAmonutDesc = model.MoreLimitAmonutDesc;
                            entity.IsSerialNumRemoveDuplicate = model.IsSerialNumRemoveDuplicate;
                            entity.BonusRuleGuideDefinition = model.BonusRuleGuideDefinition;
                            entity.BonusTicketTypeDefinition = model.BonusTicketTypeDefinition;
                            entity.IncludedBonusAmountTypeDefinition = model.IncludedBonusAmountTypeDefinition;
                            entity.ConsumeAmountDefinition = model.ConsumeAmountDefinition;
                            entity.ConsumeTimeDefinition = model.ConsumeTimeDefinition;
                            entity.SerialNumberDefinition = model.SerialNumberDefinition;
                            entity.SerialNumLimit = model.SerialNumLimit;
                            entity.MallName = model.MallName;
                            entity.ShopName = model.ShopName;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.UpdateTime = DateTime.Now;
                            await rvShopRuleConfigRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数错误，不存在该数据" });
                        }
                    }
                    else
                    {
                        //新增时判断该商户规则是否已存在
                        var rvShopRule = await rvShopRuleConfigRepo.GetAsync(x => x.ShopID == model.ShopID && x.MallID == model.MallID, readPreference: ReadPreference.PrimaryPreferred);
                        if (rvShopRule != null)
                        {
                            return Json(new { success = false, err = "该商户规则已存在。" });
                        }
                        var mall = await mallRepo.GetAsync(t => t.ID == model.MallID && t.Status == Status.Normal);
                        if (mall != null)
                        {
                            model.MallName = mall.Name;
                        }
                        var shop = await shopRepo.GetAsync(t => t.ID == model.ShopID && t.Status == Status.Normal);
                        if (shop != null)
                        {
                            model.ShopName = shop.Name;
                        }
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.UpdateTime = DateTime.Now;
                        await rvShopRuleConfigRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }
        #endregion

        /// <summary>
        /// 猫酷众包-获取商户规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetShopRuleConfig(long mid, long sid)
        {
            var shopConfig = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == mid && t.ShopID == sid && t.Status == Status.Normal && t.IsEnable, readPreference: ReadPreference.PrimaryPreferred);
            return Json(new { data = shopConfig });
        }

        ///// <summary>
        ///// 猫酷众包-获取商场规则
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <returns></returns>
        //public async Task<ActionResult> GetRVMallRuleConfig(long mid)
        //{
        //    var mallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mid && t.Status == Status.Normal && t.IsEnable, readPreference: ReadPreference.PrimaryPreferred);
        //    return Json(new { data = mallRuleConfig });
        //}

        #region 审核人员管理
        /// <summary>
        /// 猫酷众包-审核人员列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptPersonnelList)]
        public ActionResult McReceiptPersonnelList()
        {
            return View();
        }

        /// <summary>
        /// 猫酷众包-审核人员列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptPersonnelList)]
        public async Task<ActionResult> McReceiptPersonnelListView(string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var receiptPersonnelList = await receiptPersonnelRepo.GetList(pageIndex, pageSize);
            long count = await receiptPersonnelRepo.GetCount();
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.ReceiptPersonnelList = receiptPersonnelList;
            ViewBag.pager = pager;

            var rVMallGroupingList = await rVMallGroupingRepo.GetListAsync(t => t.Status == Status.Normal);
            ViewBag.RVMallGroupingList = rVMallGroupingList;
            return View();
        }

        /// <summary>
        /// 猫酷众包-审核人员是否启用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> UpdateReceiptPersonnelIsEnable(long id, int type)
        {
            var config = await receiptPersonnelRepo.GetAsync(t => t.ID == id && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (config == null)
            {
                return Json(new { success = false, err = "参数错误，不存在此配置" });
            }

            var oldomcc = config.ToBsonDocument();
            if (type == 1)
            {
                config.IsEnable = true;
            }
            else
            {
                config.IsEnable = false;
            }
            config.UpdateTime = DateTime.Now;
            config.UpdatorID = Identity.CMSUser.ID;
            config.Updator = Identity.CMSUser.Name;

            await receiptPersonnelRepo.UpdateAsync(t => t.ID == config.ID, config, oldomcc);
            return Json(new { success = true });
        }

        /// <summary>
        /// 猫酷众包-审核人员新增编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptPersonnelEdit)]
        public async Task<ActionResult> McReceiptPersonnelEdit(long? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                //商场规则配置
                var rPersonnel = await receiptPersonnelRepo.GetAsync(t => t.ID == id.Value && t.Status == Status.Normal);

                ViewBag.ReceiptPersonnel = rPersonnel;
            }

            var rVMallGroupingList = await rVMallGroupingRepo.GetListAsync(t => t.Status == Status.Normal);
            ViewBag.RVMallGroupingList = rVMallGroupingList;
            return View();
        }

        /// <summary>
        /// 猫酷众包-审核人员新增编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="quickReplyData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McReceiptPersonnelEdit)]
        public async Task<ActionResult> DoMcReceiptPersonnel(string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ReceiptPersonnel>(postData, settings);

                    var receiptPersonnel = await receiptPersonnelRepo.GetAsync(x => x.Account == model.Account);
                    if (receiptPersonnel != null && model.ID != receiptPersonnel.ID)
                    {
                        return Json(new { success = false, err = "该审核人员账号已存在" });
                    }

                    if (model.ID > 0)
                    {
                        //调用代理
                        var entity = await receiptPersonnelRepo.GetAsync(x => x.ID == model.ID);
                        var oldentity = entity.ToBsonDocument();
                        if (entity != null)
                        {
                            entity.Account = model.Account;
                            entity.Name = model.Name;
                            entity.MallGroupingList = model.MallGroupingList;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.UpdateTime = DateTime.Now;
                            await receiptPersonnelRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数错误，不存在该数据" });
                        }
                    }
                    else
                    {
                        await receiptPersonnelRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }

        #endregion

        #region 审核商场分组
        /// <summary>
        /// 猫酷众包-商场分组列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallGroupingList)]
        public ActionResult McRVMallGroupingList()
        {
            return View();
        }

        /// <summary>
        /// 猫酷众包-商场分组列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallGroupingList)]
        public async Task<ActionResult> McRVMallGroupingListView(string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var rVMallGroupingList = await rVMallGroupingRepo.GetList(pageIndex, pageSize);
            long count = await rVMallGroupingRepo.GetCount();
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.RVMallGroupingList = rVMallGroupingList;
            ViewBag.pager = pager;

            var mallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal);
            ViewBag.MallList = mallList;

            return View();
        }

        /// <summary>
        /// 猫酷众包-商场分组新增编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallGroupingEdit)]
        public async Task<ActionResult> McRVMallGroupingEdit(long? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                //商场规则配置
                var rVMallGrouping = await rVMallGroupingRepo.GetAsync(t => t.ID == id.Value && t.Status == Status.Normal);

                ViewBag.RVMallGrouping = rVMallGrouping;
            }

            var mallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal);
            ViewBag.MallList = mallList;
            return View();
        }

        /// <summary>
        /// 猫酷众包-商场分组新增编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="quickReplyData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVMallGroupingEdit)]
        public async Task<ActionResult> DoMcRVMallGrouping(string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<RVMallGrouping>(postData, settings);

                    var rVMallGrouping = await rVMallGroupingRepo.GetAsync(x => x.GroupName == model.GroupName);
                    if (rVMallGrouping != null && model.ID != rVMallGrouping.ID)
                    {
                        return Json(new { success = false, err = "该组名已存在" });
                    }

                    if (model.ID > 0)
                    {
                        //调用代理
                        var entity = await rVMallGroupingRepo.GetAsync(x => x.ID == model.ID);
                        var oldentity = entity.ToBsonDocument();
                        if (entity != null)
                        {
                            entity.GroupName = model.GroupName;
                            entity.MallIDList = model.MallIDList;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.UpdateTime = DateTime.Now;
                            await rVMallGroupingRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数错误，不存在该数据" });
                        }
                    }
                    else
                    {
                        await rVMallGroupingRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }
        #endregion

        #region 审核跳过
        /// <summary>
        /// 小票审核跳过(拍照积分为主)优先审核
        /// </summary>
        /// <param name="id">拍照积分记录ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McJumpOverReceiptVerify)]
        public async Task<ActionResult> RVFirstApproveJumpOver(long id)
        {
            var mallIDList = await GetReceiptMallIDList();
            //开启配置的商场
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return Json(new { success = false, e = "你没有操作权限！" });
            }
            List<RVApprovedActionRole> appActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
            //修改拍照积分条件(不等于跳过类型&&不等于审核动作类型(暂指派介入)&&状态等于待审核)
            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id
            && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal
            && t.IsApportion
            && t.ErrorOrderType != PosTicketErrorOrderType.JumpOver
            //&& t.RVApprovedActionRole == 0
            && !appActionList.Contains(t.RVApprovedActionRole)
            && t.Status == PosTicketBonusStatus.WaitApprove
            , PosTicketBonusRepo.Update
            .Set(t => t.IsApportion, false)
            .Set(t => t.ErrorOrderType, PosTicketErrorOrderType.JumpOver));

            if (posTicketBonus == null)
            {
                return Json(new { success = false, e = "你当前拍照积分已被处理！" });
            }

            ///创建一笔审核状态为跳过的审核记录
            var rvRecord = new Entity.OutSourcing.ReceiptVerifyRecord()
            {
                MallID = posTicketBonus.MallID,
                MallName = posTicketBonus.MallName,
                PosTicketBonusID = posTicketBonus.ID,
                PosTicketBonusUploadTime = posTicketBonus.CreateTime,
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                ApprovedStartTime = DateTime.Now,
                ApprovedEndTime = DateTime.Now,
                ReceiptVerifyType = posTicketBonus.IsReVerify ? ReceiptVerifyType.ReVerify : ReceiptVerifyType.Verify,
                ReceiptVerifyStatus = ReceiptVerifyStatus.JumpOver
            };

            await receiptVerifyRecordRepo.InsertAsync(rvRecord);

            return Json(new { success = true });
        }

        /// <summary>
        /// 小票审核跳过(拍照积分为主)
        /// </summary>
        /// <param name="id">拍照积分记录ID</param>
        /// <param name="curRVRecordID">当前审核记录ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McJumpOverReceiptVerify)]
        public async Task<ActionResult> ReceiptVerifyJumpOver(long id, long curRVRecordID)
        {
            var mallIDList = await GetReceiptMallIDList();
            //开启配置的商场
            if (mallIDList != null && mallIDList.Count > 0)
            {
                var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                //var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal,
                //    PosTicketBonusRepo.Update
                //    .Set(t=>t.IsApportion,false)
                //    .Set(t=>t.ErrorOrderType,PosTicketErrorOrderType.JumpOver)
                //    );
                if (posTicketBonus != null)
                {

                    //审核单据
                    var rvRecord = await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => mallIDList.Contains(t.MallID) && t.PosTicketBonusID == posTicketBonus.ID && t.ID == curRVRecordID && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving,
                        ReceiptVerifyRecordRepo.Update
                        .Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.JumpOver)
                        .Set(t => t.ApprovedEndTime, DateTime.Now)
                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                        .Set(t => t.Updator, Identity.CMSUser.Name)
                        .Set(t => t.UpdateTime, DateTime.Now));

                    if (rvRecord == null)
                    {
                        return Json(new { success = false, e = "你当前拍照积分的审核任务已被处理！" });
                    }

                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal,
                        PosTicketBonusRepo.Update
                        .Set(t => t.IsApportion, false)
                        .Set(t => t.ErrorOrderType, PosTicketErrorOrderType.JumpOver)
                        );
                }
            }

            return Json(new { success = true });
        }

        /// <summary>
        /// 小票审核跳过(小票审核记录为主)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McJumpOverReceiptVerify)]
        public async Task<ActionResult> ReceiptVerifyRecordJumpOver(long id)
        {
            var mallIDList = await GetReceiptMallIDList();
            //开启配置的商场
            if (mallIDList != null && mallIDList.Count > 0)
            {
                //var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving, readPreference: ReadPreference.PrimaryPreferred);
                //if (rvRecord == null)
                //{
                //    return Json(new { success = false,e="你当前拍照积分的审核任务已被处理！" });
                //}
                //审核单据
                var rvRecord = await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving,
                    ReceiptVerifyRecordRepo.Update
                    .Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.JumpOver)
                    .Set(t => t.ApprovedEndTime, DateTime.Now)
                    .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                    .Set(t => t.Updator, Identity.CMSUser.Name)
                    .Set(t => t.UpdateTime, DateTime.Now));

                if (rvRecord == null)
                {
                    return Json(new { success = false, e = "你当前拍照积分的审核任务已被处理！" });
                }

                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == rvRecord.PosTicketBonusID && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal,
                    PosTicketBonusRepo.Update
                    .Set(t => t.IsApportion, false)
                    .Set(t => t.ErrorOrderType, PosTicketErrorOrderType.JumpOver)
                    );

            }

            return Json(new { success = true });
        }
        /// <summary>
        /// 猫酷众包-小票拍照积分编辑(跳过审核)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type">类型(1:重审，2:跳过审核)</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.McErrorReceiptVerify)]
        public async Task<ActionResult> McPosTicketBonusErrorEdit(long id, int type)
        {
            #region 参数&&权限判断
            if (id == 0 || (type != 1 && type != 2))
            {
                return Util.CommonBLL.GotoError(1, "访问页面时，传入的参数异常");
            }

            if (type == 1)
            {
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.McAgainReceiptVerify);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
            }
            else
            {
                bool hasPermission = Util.CheckLoginUtil.IsHasPermission(PermissionList.McErrorReceiptVerify);
                if (!hasPermission)
                {
                    return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                }
            }
            #endregion

            ViewBag.currentuser = Identity.CMSUser.Name;

            var mallIDList = await GetReceiptMallIDList();
            //开启配置的商场
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return Util.CommonBLL.GotoError(1, "该账号没有添加商场组！");
            }

            #region 当前拍照积分单处理过程
            List<RVApprovedActionRole> appActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
            PosTicketBonus posTicketBonus = null;
            ReceiptVerifyType rvType = ReceiptVerifyType.AgainVerify;
            if (type == 1)
            {
                //获取重审
                posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal && t.Status == PosTicketBonusStatus.Fail && !appActionList.Contains(t.RVApprovedActionRole), readPreference: ReadPreference.PrimaryPreferred);
                rvType = ReceiptVerifyType.AgainVerify;

            }
            else if (type == 2)
            {
                //获取跳过审核
                posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == id && mallIDList.Contains(t.MallID) && t.DelStatus == Status.Normal && t.Status == PosTicketBonusStatus.WaitApprove && !t.IsApportion && t.ErrorOrderType == PosTicketErrorOrderType.JumpOver && !appActionList.Contains(t.RVApprovedActionRole), readPreference: ReadPreference.PrimaryPreferred);
                rvType = ReceiptVerifyType.ErrorVerify;
            }

            if (posTicketBonus == null)
            {
                return View();
            }
            #endregion

            #region 对当前拍照积分的审核记录的处理过程
            //获取当前拍照积分的审核记录(审核中，驳回，审核通过等状态)
            var rvrsList = new List<ReceiptVerifyStatus> { ReceiptVerifyStatus.Approving, ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject };
            var rvrList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == posTicketBonus.ID && t.ReceiptVerifyType == rvType && rvrsList.Contains(t.ReceiptVerifyStatus), readPreference: ReadPreference.PrimaryPreferred);
            //有驳回状态直接返回
            var rvRecord = rvrList.FirstOrDefault(t => t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject);
            if (rvRecord != null)
            {
                ViewBag.PosTicketBonus = posTicketBonus;
                ViewBag.IsExeErrorVerify = 1;
                return View();
            }
            //审核中状态
            rvRecord = rvrList.FirstOrDefault(t => t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving);
            if (rvRecord != null)
            {
                //不是同一个人直接返回
                if (rvRecord.CreatorID != Identity.CMSUser.ID)
                {
                    ViewBag.PosTicketBonus = posTicketBonus;
                    ViewBag.IsExeErrorVerify = 1;
                    return View();
                }
            }
            else
            {
                //不存在审核中状态
                //查询审核通过状态，按审核结束时间降序取第一条
                rvRecord = rvrList.Where(t => t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved).OrderByDescending(t => t.ApprovedEndTime).FirstOrDefault();
                //审核单状态为通过&&审核结束时间与当前时间间隔10秒内直接返回
                if (rvRecord != null
                    && rvRecord.ApprovedEndTime.HasValue
                    && rvRecord.ApprovedEndTime.Value >= DateTime.Now.AddSeconds(-10))
                {
                    ViewBag.PosTicketBonus = posTicketBonus;
                    ViewBag.IsExeErrorVerify = 1;
                    return View();
                }
                //设置为null，后续创建新的审核单
                rvRecord = null;
            }

            if (rvRecord == null)
            {
                rvRecord = new Entity.OutSourcing.ReceiptVerifyRecord()
                {
                    MallID = posTicketBonus.MallID,
                    MallName = posTicketBonus.MallName,
                    PosTicketBonusID = posTicketBonus.ID,
                    PosTicketBonusUploadTime = posTicketBonus.CreateTime,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name,
                    ReceiptVerifyType = rvType
                };

                await receiptVerifyRecordRepo.InsertAsync(rvRecord);
            }

            //当前小票审核记录
            ViewBag.CurrentReceiptVerifyRecord = rvRecord;
            #endregion

            #region 小票识别结果记录
            ///小票AI识别结果记录
            var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.RefID == posTicketBonus.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
            {
                var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                {
                    var shopList = await shopRepo.GetShopListByCondition(posTicketBonus.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                    if (shopList != null && shopList.Count > 0)
                    {
                        ViewBag.orcShop = shopList[0];
                        ViewBag.ocrShopID = shopList[0].ID;
                    }
                }
            }
            ViewBag.ReceiptDiscernResult = rdResult;
            #endregion

            //当前需要复审的拍照积分记录的审核记录
            List<ReceiptVerifyStatus> rvStatusList = new List<ReceiptVerifyStatus>() { ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject, ReceiptVerifyStatus.JumpOver, ReceiptVerifyStatus.AssignMallApprove };
            var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.PosTicketBonusID == posTicketBonus.ID && rvStatusList.Contains(t.ReceiptVerifyStatus), readPreference: ReadPreference.PrimaryPreferred);
            ViewBag.ReceiptVerifyRecordList = rvRecordList;

            #region 快捷回复记录
            //快捷回复
            var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == posTicketBonus.MallID && t.Status == Status.Normal, sortExp: t => t.IsBase, sortType: SortType.Descending);
            if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
            {
                var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                {
                    rvMallQuickReplyList = new List<RVMallQuickReply>();
                    foreach (var item in rvBaseQuickReplyList)
                    {
                        rvMallQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = item.ReplyType,
                            ReplyContent = item.ReplyContent,
                            ReplyMaxType = item.ReplyMaxType
                        });
                    }
                }
            }

            ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
            #endregion

            ViewBag.PosTicketBonus = posTicketBonus;

            return View();
        }
        #endregion

        #region {商场指派介入重置众包}
        /// <summary>
        /// 猫酷众包-商场审核介入
        /// </summary>
        /// <param name="id">拍照积分单ID</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.PosTicketBonusInterveneApprove)]
        public async Task<ActionResult> DoMallApproveIntervene(long id, string remarks)
        {
            List<PosTicketBonusStatus> posTicketStatusList = new List<PosTicketBonusStatus>() { PosTicketBonusStatus.WaitApprove, PosTicketBonusStatus.Fail };
            List<RVApprovedActionRole> appActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id
            && posTicketStatusList.Contains(t.Status)
            //&&t.RVApprovedActionRole==0
            && !appActionList.Contains(t.RVApprovedActionRole)
            && t.DelStatus == Status.Normal,
            //&& t.IsApportion && t.ErrorOrderType != PosTicketErrorOrderType.JumpOver,
            PosTicketBonusRepo.Update.Set(t => t.IsApportion, false)
            .Set(t => t.ErrorOrderType, PosTicketErrorOrderType.JumpOver)
            .Set(t => t.RVApprovedActionRole, RVApprovedActionRole.MallApprovedIntervene));
            if (posTicketBonus == null)
            {
                return Json(new { success = false, err = "这笔拍照积分单不符合商场介入要求" });
            }

            var rvApproveActionLog = new Entity.OutSourcing.RVApprovedActionLog
            {
                RefID = posTicketBonus.ID,
                MallID = posTicketBonus.MallID,
                RVApprovedActionLogType = RVApprovedActionLogType.MallApprovedIntervene,
                Remarks = remarks,
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name
            };
            await rvApproveActionLogRepo.InsertAsync(rvApproveActionLog);

            return Json(new { success = true });
        }

        /// <summary>
        /// 猫酷众包-指派商场审核
        /// </summary>
        /// <param name="id">拍照积分单ID</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.McRVAssignMallApprove)]
        public async Task<ActionResult> DoAssignMallApprove(long id, string remarks)
        {
            List<PosTicketBonusStatus> posTicketStatusList = new List<PosTicketBonusStatus>() { PosTicketBonusStatus.WaitApprove, PosTicketBonusStatus.Fail };
            List<RVApprovedActionRole> appActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id
            && (t.Status == PosTicketBonusStatus.Fail || (!t.IsApportion && t.ErrorOrderType == PosTicketErrorOrderType.JumpOver))
            //&&t.RVApprovedActionRole==0
            && !appActionList.Contains(t.RVApprovedActionRole)
            && t.DelStatus == Status.Normal,
            //&& t.IsApportion && t.ErrorOrderType != PosTicketErrorOrderType.JumpOver,
            PosTicketBonusRepo.Update.Set(t => t.IsApportion, false)
            .Set(t => t.ErrorOrderType, PosTicketErrorOrderType.JumpOver)
            .Set(t => t.RVApprovedActionRole, RVApprovedActionRole.AssignMallApproved));
            if (posTicketBonus == null)
            {
                return Json(new { success = false, err = "这笔拍照积分单不符合指派商场审核要求" });
            }

            var rvApproveActionLog = new Entity.OutSourcing.RVApprovedActionLog
            {
                RefID = posTicketBonus.ID,
                MallID = posTicketBonus.MallID,
                RVApprovedActionLogType = RVApprovedActionLogType.AssignMallApproved,
                Remarks = remarks,
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name
            };
            await rvApproveActionLogRepo.InsertAsync(rvApproveActionLog);

            return Json(new { success = true });
        }

        /// <summary>
        /// 猫酷众包-商场重置众包审核
        /// </summary>
        /// <param name="id">拍照积分单ID</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.PosTicketBonusResetReceiptVerify)]
        public async Task<ActionResult> DoResetReceiptVerify(long id, string remarks)
        {
            List<PosTicketBonusStatus> posTicketStatusList = new List<PosTicketBonusStatus>() { PosTicketBonusStatus.WaitApprove, PosTicketBonusStatus.Fail };
            List<RVApprovedActionRole> appActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id
            && posTicketStatusList.Contains(t.Status)
            && appActionList.Contains(t.RVApprovedActionRole)
            && t.DelStatus == Status.Normal
            && !t.IsApportion && t.ErrorOrderType == PosTicketErrorOrderType.JumpOver,
            PosTicketBonusRepo.Update.Set(t => t.RVApprovedActionRole, (RVApprovedActionRole)0));
            if (posTicketBonus == null)
            {
                return Json(new { success = false, err = "这笔拍照积分单不符合商场重置猫酷要求" });
            }

            var rvApproveActionLog = new Entity.OutSourcing.RVApprovedActionLog
            {
                RefID = posTicketBonus.ID,
                MallID = posTicketBonus.MallID,
                RVApprovedActionLogType = RVApprovedActionLogType.ReceiptVerifyReset,
                Remarks = remarks,
                CreatorID = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name
            };
            await rvApproveActionLogRepo.InsertAsync(rvApproveActionLog);

            return Json(new { success = true });
        }
        #endregion

        /// <summary>
        /// 商户审核规则批量导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McBatchUpload, PermissionList.ReceiptShopRuleUpload)]
        public async Task<JsonResult> UploadRVShopRule(long? mids)
        {
            string filePath = string.Empty;
            string unFilePath = string.Empty;
            try
            {
                var dynamicImagePath = WebConfig.DynamicImagePath + WebConfig.img_folder;
                DateTime curTime = DateTime.Now;
                var upLoadFile = Request.Form.Files["Filedata"];
                string strFileName = upLoadFile.FileName;
                filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
                await upLoadFile.SaveAsAsync(filePath);
                System.Threading.Thread.Sleep(1000);
                unFilePath = Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), "RVShopRule");
                //解压zip文件
                if (!Mc.ClientUser.Util.FileUtil.UnZipFile(filePath, unFilePath))
                {
                    return Json(new { IsSuccess = false, err = "没有找到这个压缩文件：" + filePath });
                }

                //判断解压后的文件夹是否存在
                if (!Directory.Exists(unFilePath))
                {
                    return Json(new { IsSuccess = false, err = "没有找到这个压缩包解压后的文件：" + unFilePath });
                }

                var excelFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x.ToLower().EndsWith(".xlsx") || x.ToLower().EndsWith(".xls") || x.ToLower().EndsWith("csv"));
                if (!System.IO.File.Exists(excelFile))
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        //删除文件
                        System.IO.File.Delete(filePath);
                    }

                    if (System.IO.Directory.Exists(unFilePath))
                    {
                        //清空文件夹
                        Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
                        //删除文件夹
                        System.IO.Directory.Delete(unFilePath);
                    }
                    return Json(new { IsSuccess = false, err = "没有找到Excel文件"});
                }

                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(excelFile, "众包商户审核规则", true);

                if (dt == null || dt.Rows.Count < 1)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        //删除文件
                        System.IO.File.Delete(filePath);
                    }

                    if (System.IO.Directory.Exists(unFilePath))
                    {
                        //清空文件夹
                        Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
                        //删除文件夹
                        System.IO.Directory.Delete(unFilePath);
                    }
                    return Json(new { IsSuccess = false, err = "Excel数据格式不正确，请参考模板" });
                }

                #region 验证
                //行数
                long rowNum = 1;
                //异常数
                long errorNum = 0;
                bool isError = false;
                //异常文案
                StringBuilder sbError = new StringBuilder();
                //商场与商户的字典
                Dictionary<string, long> mallShopDict = new Dictionary<string, long>();
                foreach (DataRow dr in dt.Rows)
                {
                    if (errorNum == 20) break;
                    rowNum++;
                    #region 验证表头是否完整
                    if (rowNum == 2)
                    {
                        if (!dt.Columns.Contains("商场id"))
                        {
                            sbError.Append($"导入字段“商场id”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("商户id"))
                        {
                            sbError.Append($"导入字段“商户id”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("商户积分类型"))
                        {
                            sbError.Append($"导入字段“商户积分类型”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("状态"))
                        {
                            sbError.Append($"导入字段“状态”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("金额限制（不超过）"))
                        {
                            sbError.Append($"导入字段“金额限制（不超过）”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("金额限制（不超过）-类型"))
                        {
                            sbError.Append($"导入字段“金额限制（不超过）-类型”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("金额限制（不超过）-规则描述"))
                        {
                            sbError.Append($"导入字段“金额限制（不超过）-规则描述”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("金额限制（超过）"))
                        {
                            sbError.Append($"导入字段“金额限制（超过）”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("金额限制（超过）-类型"))
                        {
                            sbError.Append($"导入字段“金额限制（超过）-类型”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("金额限制（超过）-规则描述"))
                        {
                            sbError.Append($"导入字段“金额限制（超过）-规则描述”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("流水号去重"))
                        {
                            sbError.Append($"导入字段“流水号去重”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("流水号位数限制"))
                        {
                            sbError.Append($"导入字段“流水号位数限制”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("积分规则指引（用户侧）"))
                        {
                            sbError.Append($"导入字段“积分规则指引（用户侧）”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("（不）可积分票类型定义"))
                        {
                            sbError.Append($"导入字段“（不）可积分票类型定义”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("（不）计入积分金额类型定义"))
                        {
                            sbError.Append($"导入字段“（不）计入积分金额类型定义”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("消费金额取值"))
                        {
                            sbError.Append($"导入字段“消费金额取值”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("消费时间取值"))
                        {
                            sbError.Append($"导入字段“消费时间取值”缺失;");
                            isError = true;
                        }
                        if (!dt.Columns.Contains("流水号取值"))
                        {
                            sbError.Append($"导入字段“流水号取值”缺失;");
                            isError = true;
                        }
                        for (int i = 1; i <= 5; i++)
                        {
                            if (dt.Columns.Contains("可积分小票图片" + i) || dt.Columns.Contains("可积分小票" + i + "模版编号"))
                            {
                                for (int m = 1; m <= 5; m++)
                                {
                                    if (!dt.Columns.Contains("可积分小票图片" + m))
                                    {
                                        sbError.Append($"导入字段“可积分小票图片{m}”缺失;");
                                        isError = true;
                                    }
                                    if (!dt.Columns.Contains("可积分小票" + m + "模版编号"))
                                    {
                                        sbError.Append($"导入字段“可积分小票模版{m}”模版编号缺失;");
                                        isError = true;
                                    }
                                }
                                break;
                            }
                        }
                        for (int i = 1; i <= 5; i++)
                        {
                            if (dt.Columns.Contains("不可积分小票图片" + i) || dt.Columns.Contains("不可积分小票" + i + "模版编号"))
                            {
                                for (int m = 1; m <= 5; m++)
                                {
                                    if (!dt.Columns.Contains("不可积分小票图片" + m))
                                    {
                                        sbError.Append($"导入字段“不可积分小票图片{m}”缺失;");
                                        isError = true;
                                    }
                                    if (!dt.Columns.Contains("不可积分小票" + m + "模版编号"))
                                    {
                                        sbError.Append($"导入字段“不可积分小票模版{m}”模版编号缺失;");
                                        isError = true;
                                    }
                                }
                                break;
                            }
                        }
                        for (int i = 1; i <= 5; i++)
                        {
                            if (dt.Columns.Contains("商户小票指引(用户侧)" + i) || dt.Columns.Contains("商户小票指引(用户侧)" + i + "备注"))
                            {
                                for (int m = 1; m <= 5; m++)
                                {
                                    if (!dt.Columns.Contains("商户小票指引(用户侧)" + m))
                                    {
                                        sbError.Append($"导入字段“商户小票指引(用户侧){m}”缺失;");
                                        isError = true;
                                    }
                                    if (!dt.Columns.Contains("商户小票指引(用户侧)" + m + "备注"))
                                    {
                                        sbError.Append($"导入字段“商户小票指引(用户侧){m}”备注缺失;");
                                        isError = true;
                                    }
                                }
                                break;
                            }
                        }
                    }

                    #endregion

                    #region 验证值是否合法
                    if (!dt.Columns.Contains("商场id") || string.IsNullOrWhiteSpace(dr["商场id"].ToString()))
                    {
                        sbError.Append($"第 {rowNum} 行错误“商场id”必须填写;");
                        isError = true;
                    }
                    if (!dt.Columns.Contains("商户id") || string.IsNullOrWhiteSpace(dr["商户id"].ToString()))
                    {
                        sbError.Append($"第 {rowNum} 行错误“商户id”必须填写;");
                        isError = true;
                    }
                    if (!dt.Columns.Contains("商户积分类型") || string.IsNullOrWhiteSpace(dr["商户积分类型"].ToString()))
                    {
                        sbError.Append($"第 {rowNum} 行错误“商户积分类型”必须填写;");
                        isError = true;
                    }
                    if (dt.Columns.Contains("商户积分类型") && dr["商户积分类型"].ToString() != ShopBonusType.AutoBonus.GetDesc()
                        && dr["商户积分类型"].ToString() != ShopBonusType.ArtificialAuditBonus.GetDesc() && dr["商户积分类型"].ToString() != ShopBonusType.AssignMallBonus.GetDesc()
                        && dr["商户积分类型"].ToString() != ShopBonusType.ReceptionBonus.GetDesc() && dr["商户积分类型"].ToString() != ShopBonusType.ScanCodeBonus.GetDesc()
                        && dr["商户积分类型"].ToString() != ShopBonusType.NotBonus.GetDesc() && dr["商户积分类型"].ToString() != ShopBonusType.OtherChannelBonus.GetDesc())
                    {
                        sbError.Append($"第 {rowNum} 行错误“商户积分类型”的值必须为指定的商户积分类型;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("状态") && dr["状态"].ToString() != "禁用" && dr["状态"].ToString() != "启用")
                    {
                        sbError.Append($"第 {rowNum} 行错误“状态”的值必须为'启用'或'禁用';");
                        isError = true;
                    }

                    long mallid = 0;
                    if (mids.HasValue && mids.Value > 0)
                    {
                        mallid = mids.Value;
                    }
                    else
                    {
                        if (dt.Columns.Contains("商场id") && !long.TryParse(dr["商场id"].ToString(), out mallid))
                        {
                            sbError.Append($"第 {rowNum} 行错误“商场id”必须是数值类型;");
                            isError = true;
                        }
                    }

                    long shopid = 0;
                    if (dt.Columns.Contains("商户id") && !long.TryParse(dr["商户id"].ToString(), out shopid))
                    {
                        sbError.Append($"第 {rowNum} 行错误“商户id”必须是数值类型;");
                        isError = true;
                    }

                    var mall = await mallRepo.GetAsync(t => t.ID == mallid && t.Status == Status.Normal);
                    if (mall == null)
                    {
                        sbError.Append($"第 {rowNum} 行错误“商场id”商场不存在或冻结;");
                        isError = true;
                    }

                    var shop = await shopRepo.GetAsync(t => t.MallID == mallid && t.ID == shopid && t.Status == Status.Normal);
                    if (shop == null)
                    {
                        sbError.Append($"第 {rowNum} 行错误“商户id”商户不存在或冻结;");
                        isError = true;
                    }

                    if (mall != null && shop != null)
                    {
                        var dictKey = string.Format("{0}{1}", mall.ID, shop.ID);
                        if (!mallShopDict.ContainsKey(dictKey))
                        {
                            mallShopDict.Add(dictKey, rowNum);
                        }
                        else
                        {
                            sbError.Append($"第 {rowNum} 行错误“商户id”不能同时导入多条相同的商户;");
                            isError = true;
                        }

                        //判断流水号去重开关关闭情况下商场商户开启强单号模式
                        if (dt.Columns.Contains("流水号去重") && dr["流水号去重"].ToString() != "开启")
                        {
                            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mall.ID);
                            if (mallConfig != null
                                && mallConfig.StrongSerialNumberShopList?.Count > 0
                                && mallConfig.StrongSerialNumberShopList.Contains(shop.ID))
                            {
                                sbError.Append($"第 {rowNum} 行错误“商户id”该商户已开启小票强单号模式，需开启流水号去重;");
                                isError = true;
                            }
                        }
                    }
                    double noMoreLimitAmonut = 0;
                    if (dt.Columns.Contains("金额限制（不超过）") && !double.TryParse(dr["金额限制（不超过）"].ToString(), out noMoreLimitAmonut))
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（不超过）”必须是数值类型;");
                        isError = true;
                    }
                    if (noMoreLimitAmonut < 0 || noMoreLimitAmonut > 99999999)
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（不超过）”请输入0-99999999范围限定值;");
                        isError = true;
                    }
                    if (dt.Columns.Contains("金额限制（不超过）-类型") && dr["金额限制（不超过）-类型"].ToString() != ShopBonusRuleType.NotInvoiceBonus.GetDesc()
                        && dr["金额限制（不超过）-类型"].ToString() != ShopBonusRuleType.InvoiceBonus.GetDesc() && dr["金额限制（不超过）-类型"].ToString() != ShopBonusRuleType.NotInvoiceAutoBonus.GetDesc()
                        && dr["金额限制（不超过）-类型"].ToString() != ShopBonusRuleType.ComplexRule.GetDesc())
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（不超过）-类型”的限制类型填写错误;");
                        isError = true;
                    }
                    //if (dr["金额限制（不超过）-类型"].ToString() == ShopBonusRuleType.ComplexRule.GetDesc())
                    //{
                    //    if (string.IsNullOrWhiteSpace(dr["金额限制（不超过）-规则描述"].ToString()) || dr["金额限制（不超过）-规则描述"].ToString().Length > 50)
                    //    {
                    //        sbError.Append($"第 {rowNum} 行错误“金额限制（不超过）-规则描述”需填写不超过50字描述;");
                    //        isError = true;
                    //    }

                    //}
                    double moreLimitAmonut = 0;
                    if (dt.Columns.Contains("金额限制（超过）") && !double.TryParse(dr["金额限制（超过）"].ToString(), out moreLimitAmonut))
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（超过）”必须是数值类型;");
                        isError = true;
                    }
                    if (moreLimitAmonut < 0 || moreLimitAmonut > 99999999)
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（超过）”请输入0-99999999范围限定值;");
                        isError = true;
                    }
                    if (moreLimitAmonut > 0 && noMoreLimitAmonut > 0 && moreLimitAmonut < noMoreLimitAmonut)
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（超过）”值不能低于“金额限制（不超过）”值;");
                        isError = true;
                    }
                    if (dt.Columns.Contains("金额限制（超过）-类型") && dr["金额限制（超过）-类型"].ToString() != ShopBonusRuleType.NotInvoiceBonus.GetDesc()
                        && dr["金额限制（超过）-类型"].ToString() != ShopBonusRuleType.InvoiceBonus.GetDesc() && dr["金额限制（超过）-类型"].ToString() != ShopBonusRuleType.NotInvoiceAutoBonus.GetDesc()
                        && dr["金额限制（超过）-类型"].ToString() != ShopBonusRuleType.ComplexRule.GetDesc())
                    {
                        sbError.Append($"第 {rowNum} 行错误“金额限制（超过）-类型”的限制类型填写错误;");
                        isError = true;
                    }
                    //if (dr["金额限制（超过）-类型"].ToString() == ShopBonusRuleType.ComplexRule.GetDesc())
                    //{
                    //    if (string.IsNullOrWhiteSpace(dr["金额限制（超过）-规则描述"].ToString()) || dr["金额限制（超过）-规则描述"].ToString().Length > 50)
                    //    {
                    //        sbError.Append($"第 {rowNum} 行错误“金额限制（超过）-规则描述”需填写不超过50字描述;");
                    //        isError = true;
                    //    }

                    //}
                    if (dt.Columns.Contains("流水号去重") && dr["流水号去重"].ToString() != "开启" && dr["流水号去重"].ToString() != "关闭")
                    {
                        sbError.Append($"第 {rowNum} 行错误“流水号去重”的值必须为'开启'或'关闭';");
                        isError = true;
                    }

                    Regex checkSerialNumLimit = new Regex(@"^[0-9]\d*$");

                    int serialcheckNumLimit = 0;
                    if (dt.Columns.Contains("流水号位数限制") && !int.TryParse(dr["流水号位数限制"].ToString(), out serialcheckNumLimit))
                    {
                        sbError.Append($"第 {rowNum} 行错误“流水号位数限制”必须是数值类型;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("流水号位数限制") && !string.IsNullOrWhiteSpace(dr["流水号位数限制"].ToString()))
                    {
                        var input = dr["流水号位数限制"].ToString();
                        if (!checkSerialNumLimit.IsMatch(input) || serialcheckNumLimit > 50)
                        {
                            sbError.Append($"第 {rowNum} 行错误“流水号位数限制”必须填写0-50整数;");
                            isError = true;
                        }
                    }

                    if (dt.Columns.Contains("积分规则指引（用户侧）") && !string.IsNullOrWhiteSpace(dr["积分规则指引（用户侧）"].ToString()) && dr["积分规则指引（用户侧）"].ToString().Length > 1000)
                    {
                        sbError.Append($"第 {rowNum} 行错误“积分规则指引（用户侧）”填写内容不可超过1000字");
                        isError = true;
                    }
                    if (dt.Columns.Contains("（不）可积分票类型定义") && !string.IsNullOrWhiteSpace(dr["（不）可积分票类型定义"].ToString()) && dr["（不）可积分票类型定义"].ToString().Length > 500)
                    {
                        sbError.Append($"第 {rowNum} 行错误“（不）可积分票类型定义”填写内容不可超过500字");
                        isError = true;
                    }
                    if (dt.Columns.Contains("（不）计入积分金额类型定义") && !string.IsNullOrWhiteSpace(dr["（不）计入积分金额类型定义"].ToString()) && dr["（不）计入积分金额类型定义"].ToString().Length > 500)
                    {
                        sbError.Append($"第 {rowNum} 行错误“（不）计入积分金额类型定义”填写内容不可超过500字");
                        isError = true;
                    }
                    if (dt.Columns.Contains("消费金额取值") && !string.IsNullOrWhiteSpace(dr["消费金额取值"].ToString()) && dr["消费金额取值"].ToString().Length > 200)
                    {
                        sbError.Append($"第 {rowNum} 行错误“消费金额取值”填写内容不可超过200字");
                        isError = true;
                    }
                    if (dt.Columns.Contains("消费时间取值") && !string.IsNullOrWhiteSpace(dr["消费时间取值"].ToString()) && dr["消费时间取值"].ToString().Length > 200)
                    {
                        sbError.Append($"第 {rowNum} 行错误“消费时间取值”填写内容不可超过200字");
                        isError = true;
                    }
                    if (dt.Columns.Contains("流水号取值") && !string.IsNullOrWhiteSpace(dr["流水号取值"].ToString()) && dr["流水号取值"].ToString().Length > 200)
                    {
                        sbError.Append($"第 {rowNum} 行错误“流水号取值”填写内容不可超过200字");
                        isError = true;
                    }
                    if (dt.Columns.Contains("可积分小票1模版编号") && dr["可积分小票1模版编号"].ToString() != "001")
                    {
                        sbError.Append($"第 {rowNum} 行错误“可积分小票1模版编号”的值必须为'001';");
                        isError = true;
                    }
                    Regex regex = new Regex(@"^[A-Za-z0-9]+$");
                    for (int i = 2; i <= 5; i++)
                    {
                        if (dt.Columns.Contains("可积分小票" + i + "模版编号") && !string.IsNullOrWhiteSpace(dr["可积分小票" + i + "模版编号"].ToString()))
                        {
                            var input = dr["可积分小票" + i + "模版编号"].ToString();
                            if (!regex.IsMatch(input) || input.Length > 20)
                            {
                                sbError.Append($"第 {rowNum} 行错误“可积分小票" + i + "模版编号”可填写不超过20字的字母或数字;");
                                isError = true;
                            }
                        }
                    }
                    for (int i = 1; i <= 5; i++)
                    {
                        if (dt.Columns.Contains("不可积分小票" + i + "模版编号") && !string.IsNullOrWhiteSpace(dr["不可积分小票" + i + "模版编号"].ToString()))
                        {
                            var input = dr["不可积分小票" + i + "模版编号"].ToString();
                            if (!regex.IsMatch(input) || input.Length > 20)
                            {
                                sbError.Append($"第 {rowNum} 行错误“不可积分小票" + i + "模版编号”可填写不超过20字的字母或数字;");
                                isError = true;
                            }
                        }
                    }
                    for (int i = 1; i <= 5; i++)
                    {
                        if (dt.Columns.Contains("可积分小票图片" + i) && !string.IsNullOrWhiteSpace(dr["可积分小票图片" + i].ToString()))
                        {
                            if (dr["可积分小票图片" + i].ToString() != "删除" && !dr["可积分小票图片" + i].ToString().StartsWith(dynamicImagePath))
                            {
                                var imgFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x == Path.Combine(unFilePath, dr["可积分小票图片" + i].ToString()));
                                if (!System.IO.File.Exists(imgFile))
                                {
                                    sbError.Append($"第 {rowNum} 行错误“可积分小票图片{i}”找不到对应图片;");
                                    isError = true;
                                }
                            }
                        }
                    }
                    for (int i = 1; i <= 5; i++)
                    {
                        if (dt.Columns.Contains("不可积分小票图片" + i) && !string.IsNullOrWhiteSpace(dr["不可积分小票图片" + i].ToString()))
                        {
                            if (dr["不可积分小票图片" + i].ToString() != "删除" && !dr["不可积分小票图片" + i].ToString().StartsWith(dynamicImagePath))
                            {
                                var imgFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x == Path.Combine(unFilePath, dr["不可积分小票图片" + i].ToString()));
                                if (!System.IO.File.Exists(imgFile))
                                {
                                    sbError.Append($"第 {rowNum} 行错误“不可积分小票图片{i}”找不到对应图片;");
                                    isError = true;
                                }
                            }
                        }
                    }

                    if (isError)
                    {
                        errorNum++;
                        isError = false;
                    }
                    #endregion
                }

                if (errorNum > 0)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        //删除文件
                        System.IO.File.Delete(filePath);
                    }

                    if (System.IO.Directory.Exists(unFilePath))
                    {
                        //清空文件夹
                        Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
                        //删除文件夹
                        System.IO.Directory.Delete(unFilePath);
                    }
                    return this.Json(new { IsSuccess = false, err = $"{sbError.ToString()}请修改数据后重新上传" });
                }
                #endregion

                List<RVShopRuleConfig> rvShopRuleList_Add = new List<RVShopRuleConfig>();
                List<RVShopRuleConfig> rvShopRuleList_Up = new List<RVShopRuleConfig>();
                //本次上传过的图片
                List<string> imgFileList = new List<string>();
                Dictionary<string, string> dictImgFile = new Dictionary<string, string>();

                foreach (DataRow dr in dt.Rows)
                {
                    long mallid = 0;
                    if (mids.HasValue && mids.Value > 0)
                    {
                        mallid = mids.Value;
                    }
                    else
                    {
                        if (long.TryParse(dr["商场id"].ToString(), out mallid))
                        {
                        }
                    }

                    long shopid = 0;
                    if (long.TryParse(dr["商户id"].ToString(), out shopid))
                    {
                    }

                    var mall = await mallRepo.GetAsync(t => t.ID == mallid && t.Status == Status.Normal);
                    var shop = await shopRepo.GetAsync(t => t.MallID == mallid && t.ID == shopid && t.Status == Status.Normal);
                    var rvShopRuleConfig = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == mallid && t.ShopID == shopid && t.Status == Status.Normal);
                    if (rvShopRuleConfig == null)
                    {
                        rvShopRuleConfig = new RVShopRuleConfig();
                        rvShopRuleConfig.MallID = mall.ID;
                        rvShopRuleConfig.MallName = mall.Name;
                        rvShopRuleConfig.ShopID = shop.ID;
                        rvShopRuleConfig.ShopName = shop.Name;
                    }

                    //if (dt.Columns.Contains("商户是否参与消费积分") && !string.IsNullOrWhiteSpace(dr["商户是否参与消费积分"].ToString()))
                    //{
                    //    if (dr["商户是否参与消费积分"].ToString().Trim() == "是")
                    //    {
                    //        rvShopRuleConfig.IsParticipateBonus = true;
                    //    }
                    //    else if (dr["商户是否参与消费积分"].ToString().Trim() == "否")
                    //    {
                    //        rvShopRuleConfig.IsParticipateBonus = false;
                    //    }
                    //}
                    //if (dt.Columns.Contains("商户审核规则描述"))
                    //{
                    //    rvShopRuleConfig.ReplyRuleDesc = !string.IsNullOrWhiteSpace(dr["商户审核规则描述"].ToString()) ? dr["商户审核规则描述"].ToString() : "";
                    //}
                    if (dt.Columns.Contains("商户积分类型") && !string.IsNullOrWhiteSpace(dr["商户积分类型"].ToString()))
                    {
                        var tempBonusType = dr["商户积分类型"].ToString();
                        rvShopRuleConfig.ShopBonusType = GetEnumByDescription<ShopBonusType>(tempBonusType);
                    }
                    double noMoreLimitAmonut = 0;
                    if (double.TryParse(dr["金额限制（不超过）"].ToString(), out noMoreLimitAmonut))
                    {
                        rvShopRuleConfig.NoMoreLimitAmonut = noMoreLimitAmonut;
                    }
                    if (dt.Columns.Contains("金额限制（不超过）-类型") && !string.IsNullOrWhiteSpace(dr["金额限制（不超过）-类型"].ToString()))
                    {
                        var tempBonusRuleType = dr["金额限制（不超过）-类型"].ToString();
                        rvShopRuleConfig.NoMoreShopBonusType = GetEnumByDescription<ShopBonusRuleType>(tempBonusRuleType);
                    }
                    if (!string.IsNullOrWhiteSpace(dr["金额限制（不超过）-规则描述"].ToString()))
                    {
                        rvShopRuleConfig.NoMoreLimitAmonutDesc = dr["金额限制（不超过）-规则描述"].ToString();
                    }
                    double moreLimitAmonut = 0;
                    if (double.TryParse(dr["金额限制（超过）"].ToString(), out moreLimitAmonut))
                    {
                        rvShopRuleConfig.MoreLimitAmonut = moreLimitAmonut;
                    }
                    if (dt.Columns.Contains("金额限制（超过）-类型") && !string.IsNullOrWhiteSpace(dr["金额限制（超过）-类型"].ToString()))
                    {
                        var tempBonusRuleType = dr["金额限制（超过）-类型"].ToString();
                        rvShopRuleConfig.MoreShopBonusType = GetEnumByDescription<ShopBonusRuleType>(tempBonusRuleType);
                    }
                    if (!string.IsNullOrWhiteSpace(dr["金额限制（超过）-规则描述"].ToString()))
                    {
                        rvShopRuleConfig.MoreLimitAmonutDesc = dr["金额限制（超过）-规则描述"].ToString();
                    }
                    if (dt.Columns.Contains("流水号去重") && !string.IsNullOrWhiteSpace(dr["流水号去重"].ToString()))
                    {
                        if (dr["流水号去重"].ToString().Trim() == "开启")
                        {
                            rvShopRuleConfig.IsSerialNumRemoveDuplicate = true;
                        }
                        else if (dr["流水号去重"].ToString().Trim() == "关闭")
                        {
                            rvShopRuleConfig.IsSerialNumRemoveDuplicate = false;
                        }
                    }
                    int serialNumLimit = 0;
                    if (int.TryParse(dr["流水号位数限制"].ToString(), out serialNumLimit))
                    {
                        rvShopRuleConfig.SerialNumLimit = serialNumLimit;
                    }
                    if (dt.Columns.Contains("状态") && !string.IsNullOrWhiteSpace(dr["状态"].ToString()))
                    {
                        if (dr["状态"].ToString().Trim() == "启用")
                        {
                            rvShopRuleConfig.IsEnable = true;
                        }
                        else if (dr["状态"].ToString().Trim() == "禁用")
                        {
                            rvShopRuleConfig.IsEnable = false;
                        }
                    }
                    var mallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mallid && t.Status == Status.Normal);
                    if (string.IsNullOrWhiteSpace(dr["（不）可积分票类型定义"].ToString()))
                    {
                        if (mallRuleConfig != null)
                            rvShopRuleConfig.BonusTicketTypeDefinition = mallRuleConfig.BonusTicketTypeDefinition;
                    }
                    else
                    {
                        rvShopRuleConfig.BonusTicketTypeDefinition = dr["（不）可积分票类型定义"].ToString();
                    }
                    if (string.IsNullOrWhiteSpace(dr["（不）计入积分金额类型定义"].ToString()))
                    {
                        if (mallRuleConfig != null)
                            rvShopRuleConfig.IncludedBonusAmountTypeDefinition = mallRuleConfig.IncludedBonusAmountTypeDefinition;
                    }
                    else
                    {
                        rvShopRuleConfig.IncludedBonusAmountTypeDefinition = dr["（不）计入积分金额类型定义"].ToString();
                    }
                    if (string.IsNullOrWhiteSpace(dr["消费金额取值"].ToString()))
                    {
                        if (mallRuleConfig != null)
                            rvShopRuleConfig.ConsumeAmountDefinition = mallRuleConfig.ConsumeAmountDefinition;
                    }
                    else
                    {
                        rvShopRuleConfig.ConsumeAmountDefinition = dr["消费金额取值"].ToString();
                    }
                    if (string.IsNullOrWhiteSpace(dr["消费时间取值"].ToString()))
                    {
                        if (mallRuleConfig != null)
                            rvShopRuleConfig.ConsumeTimeDefinition = mallRuleConfig.ConsumeTimeDefinition;
                    }
                    else
                    {
                        rvShopRuleConfig.ConsumeTimeDefinition = dr["消费时间取值"].ToString();
                    }
                    if (string.IsNullOrWhiteSpace(dr["流水号取值"].ToString()))
                    {
                        if (mallRuleConfig != null)
                            rvShopRuleConfig.SerialNumberDefinition = mallRuleConfig.SerialNumberDefinition;
                    }
                    else
                    {
                        rvShopRuleConfig.SerialNumberDefinition = dr["流水号取值"].ToString();
                    }
                    if (string.IsNullOrWhiteSpace(dr["积分规则指引（用户侧）"].ToString()))
                    {
                        if (mallRuleConfig != null)
                            rvShopRuleConfig.BonusRuleGuideDefinition = mallRuleConfig.BonusTicketTypeDefinition + "\r" + mallRuleConfig.IncludedBonusAmountTypeDefinition;
                    }
                    else
                    {
                        rvShopRuleConfig.BonusRuleGuideDefinition = dr["积分规则指引（用户侧）"].ToString();
                    }
                    List<ShopReceiptConfig> shopCanBonusReceiptList = new List<ShopReceiptConfig>();
                    List<ShopReceiptConfig> shopNoBonusReceiptList = new List<ShopReceiptConfig>();
                    List<ShopTicketGuide> shopTicketGuideList = new List<ShopTicketGuide>();
                    bool isExistBonusPhoto = false;
                    bool isExistNotBonusPhoto = false;
                    bool isExistShopTicketPhoto = false;
                    for (int i = 1; i <= 5; i++)
                    {
                        if (!dt.Columns.Contains("可积分小票图片" + i))
                        {
                            continue;
                        }

                        isExistBonusPhoto = true;

                        if (dt.Columns.Contains("可积分小票图片" + i))
                        {
                            ShopReceiptConfig shopReceiptConfig = new ShopReceiptConfig();
                            if (!string.IsNullOrWhiteSpace(dr["可积分小票图片" + i].ToString()))
                            {
                                if (dr["可积分小票图片" + i].ToString() == "删除" || dr["可积分小票图片" + i].ToString().StartsWith(dynamicImagePath))
                                {
                                    shopReceiptConfig.Thumbnail = dr["可积分小票图片" + i].ToString();
                                }
                                else
                                {
                                    shopReceiptConfig.Thumbnail = GetShopReceiptConfig(unFilePath, dr["可积分小票图片" + i].ToString(), dictImgFile);
                                }
                                if (dt.Columns.Contains("可积分小票" + i + "模版编号"))
                                {
                                    shopReceiptConfig.TemplateNumber = !string.IsNullOrWhiteSpace(dr["可积分小票" + i + "模版编号"].ToString()) ? dr["可积分小票" + i + "模版编号"].ToString() : string.Empty;
                                }
                            }
                            else
                            {
                                shopReceiptConfig.Thumbnail = string.Empty;
                                if (dt.Columns.Contains("可积分小票" + i + "模版编号"))
                                {
                                    shopReceiptConfig.TemplateNumber = !string.IsNullOrWhiteSpace(dr["可积分小票" + i + "模版编号"].ToString()) ? dr["可积分小票" + i + "模版编号"].ToString() : string.Empty;
                                }
                            }
                            shopCanBonusReceiptList.Add(shopReceiptConfig);
                        }
                    }
                    for (int i = 1; i <= 5; i++)
                    {
                        if (!dt.Columns.Contains("不可积分小票图片" + i))
                        {
                            continue;
                        }

                        isExistNotBonusPhoto = true;

                        if (dt.Columns.Contains("不可积分小票图片" + i))
                        {
                            ShopReceiptConfig shopReceiptConfig = new ShopReceiptConfig();
                            if (!string.IsNullOrWhiteSpace(dr["不可积分小票图片" + i].ToString()))
                            {
                                if (dr["不可积分小票图片" + i].ToString() == "删除" || dr["不可积分小票图片" + i].ToString().StartsWith(dynamicImagePath))
                                {
                                    shopReceiptConfig.Thumbnail = dr["不可积分小票图片" + i].ToString();
                                }
                                else
                                {
                                    shopReceiptConfig.Thumbnail = GetShopReceiptConfig(unFilePath, dr["不可积分小票图片" + i].ToString(), dictImgFile);
                                }
                                if (dt.Columns.Contains("不可积分小票" + i + "模版编号"))
                                {
                                    shopReceiptConfig.TemplateNumber = !string.IsNullOrWhiteSpace(dr["不可积分小票" + i + "模版编号"].ToString()) ? dr["不可积分小票" + i + "模版编号"].ToString() : string.Empty;
                                }
                            }
                            else
                            {
                                shopReceiptConfig.Thumbnail = string.Empty;
                                if (dt.Columns.Contains("不可积分小票" + i + "模版编号"))
                                {
                                    shopReceiptConfig.TemplateNumber = !string.IsNullOrWhiteSpace(dr["不可积分小票" + i + "模版编号"].ToString()) ? dr["不可积分小票" + i + "模版编号"].ToString() : string.Empty;
                                }
                            }
                            shopNoBonusReceiptList.Add(shopReceiptConfig);
                        }
                    }
                    for (int i = 1; i <= 5; i++)
                    {
                        if (!dt.Columns.Contains("商户小票指引(用户侧)" + i))
                        {
                            continue;
                        }

                        isExistShopTicketPhoto = true;

                        if (dt.Columns.Contains("商户小票指引(用户侧)" + i))
                        {
                            ShopTicketGuide shopTicketGuide = new ShopTicketGuide();
                            if (!string.IsNullOrWhiteSpace(dr["商户小票指引(用户侧)" + i].ToString()))
                            {
                                if (dr["商户小票指引(用户侧)" + i].ToString() == "删除" || dr["商户小票指引(用户侧)" + i].ToString().StartsWith(dynamicImagePath))
                                {
                                    shopTicketGuide.Thumbnail = dr["商户小票指引(用户侧)" + i].ToString();
                                }
                                else
                                {
                                    shopTicketGuide.Thumbnail = GetShopReceiptConfig(unFilePath, dr["商户小票指引(用户侧)" + i].ToString(), dictImgFile);
                                }
                                if (dt.Columns.Contains("商户小票指引(用户侧)" + i + "备注"))
                                {
                                    shopTicketGuide.ShopTicketGuideRemark = !string.IsNullOrWhiteSpace(dr["商户小票指引(用户侧)" + i + "备注"].ToString()) ? dr["商户小票指引(用户侧)" + i + "备注"].ToString() : string.Empty;
                                }
                            }
                            else
                            {
                                shopTicketGuide.Thumbnail = string.Empty;
                                if (dt.Columns.Contains("商户小票指引(用户侧)" + i + "备注"))
                                {
                                    shopTicketGuide.ShopTicketGuideRemark = !string.IsNullOrWhiteSpace(dr["商户小票指引(用户侧)" + i + "备注"].ToString()) ? dr["商户小票指引(用户侧)" + i + "备注"].ToString() : string.Empty;
                                }
                            }
                            shopTicketGuideList.Add(shopTicketGuide);
                        }
                    }
                    if (isExistBonusPhoto)
                    {
                        List<ShopReceiptConfig> newShopReceiptConfigList = new List<ShopReceiptConfig>();
                        //rvShopRuleConfig.ShopCanBonusReceiptList = shopCanBonusReceiptList;
                        var shopCanRemoveList = new List<int>();
                        for (int c = 0; c < shopCanBonusReceiptList.Count; c++)
                        {
                            //为空或默认取原有图片
                            if (string.IsNullOrEmpty(shopCanBonusReceiptList[c].Thumbnail) || shopCanBonusReceiptList[c].Thumbnail.StartsWith(dynamicImagePath))
                            {
                                if (rvShopRuleConfig.ShopCanBonusReceiptList != null && c < rvShopRuleConfig.ShopCanBonusReceiptList.Count)
                                {
                                    shopCanBonusReceiptList[c].Thumbnail = rvShopRuleConfig.ShopCanBonusReceiptList[c].Thumbnail;
                                    if (string.IsNullOrEmpty(shopCanBonusReceiptList[c].Thumbnail) && !string.IsNullOrEmpty(shopCanBonusReceiptList[c].TemplateNumber))
                                        shopCanBonusReceiptList[c].Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                    rvShopRuleConfig.ShopCanBonusReceiptList[c] = shopCanBonusReceiptList[c];
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(shopCanBonusReceiptList[c].TemplateNumber))
                                    {
                                        ShopReceiptConfig shopReceiptConfig = new ShopReceiptConfig();
                                        shopReceiptConfig.TemplateNumber = shopCanBonusReceiptList[c].TemplateNumber;
                                        shopReceiptConfig.Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                        newShopReceiptConfigList.Add(shopReceiptConfig);
                                    }
                                }
                            }
                            else if (shopCanBonusReceiptList[c].Thumbnail == "删除") // 删除图片
                            {
                                if (rvShopRuleConfig.ShopCanBonusReceiptList != null && c < rvShopRuleConfig.ShopCanBonusReceiptList.Count)
                                {
                                    if (string.IsNullOrEmpty(shopCanBonusReceiptList[c].TemplateNumber))
                                        shopCanRemoveList.Add(c);
                                    else
                                    {
                                        shopCanBonusReceiptList[c].Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                        rvShopRuleConfig.ShopCanBonusReceiptList[c] = shopCanBonusReceiptList[c];
                                    }
                                }
                            }
                            else //本地图片
                            {
                                if (rvShopRuleConfig.ShopCanBonusReceiptList != null && c < rvShopRuleConfig.ShopCanBonusReceiptList.Count)
                                {
                                    rvShopRuleConfig.ShopCanBonusReceiptList[c] = shopCanBonusReceiptList[c];
                                }
                                else
                                {
                                    ShopReceiptConfig shopReceiptConfig = new ShopReceiptConfig();
                                    shopReceiptConfig.TemplateNumber = shopCanBonusReceiptList[c].TemplateNumber;
                                    shopReceiptConfig.Thumbnail = shopCanBonusReceiptList[c].Thumbnail;
                                    newShopReceiptConfigList.Add(shopReceiptConfig);
                                }
                            }
                        }
                        if (shopCanRemoveList.Count > 0)
                            shopCanRemoveList.ForEach(x =>
                            {
                                rvShopRuleConfig.ShopCanBonusReceiptList.RemoveAt(x);
                            });
                        if (newShopReceiptConfigList.Count > 0)
                            rvShopRuleConfig.ShopCanBonusReceiptList.AddRange(newShopReceiptConfigList);
                    }
                    if (isExistNotBonusPhoto)
                    {
                        //rvShopRuleConfig.ShopNoBonusReceiptList = shopNoBonusReceiptList;
                        List<ShopReceiptConfig> newShopReceiptConfigList = new List<ShopReceiptConfig>();
                        var shopNoCanRemoveList = new List<int>();
                        for (int c = 0; c < shopNoBonusReceiptList.Count; c++)
                        {
                            //为空或默认取原有图片
                            if (string.IsNullOrEmpty(shopNoBonusReceiptList[c].Thumbnail) || shopNoBonusReceiptList[c].Thumbnail.StartsWith(dynamicImagePath))
                            {
                                if (rvShopRuleConfig.ShopNoBonusReceiptList != null && c < rvShopRuleConfig.ShopNoBonusReceiptList.Count)
                                {
                                    shopNoBonusReceiptList[c].Thumbnail = rvShopRuleConfig.ShopNoBonusReceiptList[c].Thumbnail;
                                    if (string.IsNullOrEmpty(shopNoBonusReceiptList[c].Thumbnail) && !string.IsNullOrEmpty(shopNoBonusReceiptList[c].TemplateNumber))
                                        shopNoBonusReceiptList[c].Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                    rvShopRuleConfig.ShopNoBonusReceiptList[c] = shopNoBonusReceiptList[c];
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(shopNoBonusReceiptList[c].TemplateNumber))
                                    {
                                        ShopReceiptConfig shopReceiptConfig = new ShopReceiptConfig();
                                        shopReceiptConfig.TemplateNumber = shopNoBonusReceiptList[c].TemplateNumber;
                                        shopReceiptConfig.Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                        newShopReceiptConfigList.Add(shopReceiptConfig);
                                    }
                                }
                            }
                            else if (shopNoBonusReceiptList[c].Thumbnail == "删除") // 删除图片
                            {
                                if (string.IsNullOrEmpty(shopNoBonusReceiptList[c].TemplateNumber))
                                    shopNoCanRemoveList.Add(c);
                                else
                                {
                                    shopNoBonusReceiptList[c].Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                    rvShopRuleConfig.ShopNoBonusReceiptList[c] = shopNoBonusReceiptList[c];
                                }
                            }
                            else //本地图片
                            {
                                if (rvShopRuleConfig.ShopNoBonusReceiptList != null && c < rvShopRuleConfig.ShopNoBonusReceiptList.Count)
                                {
                                    rvShopRuleConfig.ShopNoBonusReceiptList[c] = shopNoBonusReceiptList[c];
                                }
                                else
                                {
                                    ShopReceiptConfig shopReceiptConfig = new ShopReceiptConfig();
                                    shopReceiptConfig.TemplateNumber = shopNoBonusReceiptList[c].TemplateNumber;
                                    shopReceiptConfig.Thumbnail = shopNoBonusReceiptList[c].Thumbnail;
                                    newShopReceiptConfigList.Add(shopReceiptConfig);
                                }
                            }
                        }
                        if (shopNoCanRemoveList.Count > 0)
                            shopNoCanRemoveList.ForEach(x =>
                            {
                                rvShopRuleConfig.ShopNoBonusReceiptList.RemoveAt(x);
                            });
                        if (newShopReceiptConfigList.Count > 0)
                            rvShopRuleConfig.ShopNoBonusReceiptList.AddRange(newShopReceiptConfigList);
                    }
                    if (isExistShopTicketPhoto)
                    {
                        List<ShopTicketGuide> newShopTicketGuideList = new List<ShopTicketGuide>();
                        var shopTicketGuideRemoveList = new List<int>();
                        for (int c = 0; c < shopTicketGuideList.Count; c++)
                        {
                            //为空或默认取原有图片
                            if (string.IsNullOrEmpty(shopTicketGuideList[c].Thumbnail) || shopTicketGuideList[c].Thumbnail.StartsWith(dynamicImagePath))
                            {
                                if (rvShopRuleConfig.ShopTicketGuideList != null && c < rvShopRuleConfig.ShopTicketGuideList.Count)
                                {
                                    shopTicketGuideList[c].Thumbnail = rvShopRuleConfig.ShopTicketGuideList[c].Thumbnail;
                                    if (string.IsNullOrEmpty(shopTicketGuideList[c].Thumbnail) && !string.IsNullOrEmpty(shopTicketGuideList[c].ShopTicketGuideRemark))
                                        shopTicketGuideList[c].Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                    rvShopRuleConfig.ShopTicketGuideList[c] = shopTicketGuideList[c];
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(shopTicketGuideList[c].ShopTicketGuideRemark))
                                    {
                                        ShopTicketGuide shopTicketGuide = new ShopTicketGuide();
                                        shopTicketGuide.ShopTicketGuideRemark = shopTicketGuideList[c].ShopTicketGuideRemark;
                                        shopTicketGuide.Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                        newShopTicketGuideList.Add(shopTicketGuide);
                                    }
                                }
                            }
                            else if (shopTicketGuideList[c].Thumbnail == "删除") // 删除图片
                            {
                                if (string.IsNullOrEmpty(shopTicketGuideList[c].ShopTicketGuideRemark))
                                    shopTicketGuideRemoveList.Add(c);
                                else
                                {
                                    shopTicketGuideList[c].Thumbnail = "sp_mall/6f/od/ob/96-fccb-45a9-84a7-45a85f7b59d8.png";
                                    rvShopRuleConfig.ShopTicketGuideList[c] = shopTicketGuideList[c];
                                }
                            }
                            else //本地图片
                            {
                                if (rvShopRuleConfig.ShopTicketGuideList != null && c < rvShopRuleConfig.ShopTicketGuideList.Count)
                                {
                                    rvShopRuleConfig.ShopTicketGuideList[c] = shopTicketGuideList[c];
                                }
                                else
                                {
                                    ShopTicketGuide shopTicketGuide = new ShopTicketGuide();
                                    shopTicketGuide.ShopTicketGuideRemark = shopTicketGuideList[c].ShopTicketGuideRemark;
                                    shopTicketGuide.Thumbnail = shopTicketGuideList[c].Thumbnail;
                                    newShopTicketGuideList.Add(shopTicketGuide);
                                }
                            }
                        }
                        if (shopTicketGuideRemoveList.Count > 0)
                            shopTicketGuideRemoveList.ForEach(x =>
                            {
                                rvShopRuleConfig.ShopTicketGuideList.RemoveAt(x);
                            });
                        if (newShopTicketGuideList.Count > 0)
                            rvShopRuleConfig.ShopTicketGuideList.AddRange(newShopTicketGuideList);
                    }

                    rvShopRuleConfig.UpdatorID = Identity.CMSUser.ID;
                    rvShopRuleConfig.Updator = Identity.CMSUser.Name;
                    rvShopRuleConfig.UpdateTime = curTime;
                    if (rvShopRuleConfig.ID > 0)
                    {
                        rvShopRuleList_Up.Add(rvShopRuleConfig);
                    }
                    else if (rvShopRuleConfig.ID == 0)
                    {
                        rvShopRuleConfig.CreatorID = Identity.CMSUser.ID;
                        rvShopRuleConfig.Creator = Identity.CMSUser.Name;
                        rvShopRuleConfig.CreateTime = curTime;
                        rvShopRuleList_Add.Add(rvShopRuleConfig);
                    }

                }
                if (System.IO.File.Exists(filePath))
                {
                    //删除文件
                    System.IO.File.Delete(filePath);
                }

                if (System.IO.Directory.Exists(unFilePath))
                {
                    //清空文件夹
                    Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
                    //删除文件夹
                    System.IO.Directory.Delete(unFilePath);
                }

                //新增
                if (rvShopRuleList_Add?.Count > 0)
                {
                    await rvShopRuleConfigRepo.InsertBatchAsync(rvShopRuleList_Add);
                }

                //修改
                if (rvShopRuleList_Up?.Count > 0)
                {
                    foreach (var item in rvShopRuleList_Up)
                    {
                        await rvShopRuleConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, item);
                    }
                }
                return this.Json(new { IsSuccess = true, err = "" });
            }
            catch (Exception e)
            {
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    //删除文件
                    System.IO.File.Delete(filePath);
                }

                if (!string.IsNullOrEmpty(unFilePath) && System.IO.Directory.Exists(unFilePath))
                {
                    //清空文件夹
                    Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
                    //删除文件夹
                    System.IO.Directory.Delete(unFilePath);
                }
                return this.Json(new { IsSuccess = false, err = e.Message });
            }
        }

        private T GetEnumByDescription<T>(string description) where T : System.Enum
        {
            System.Reflection.FieldInfo[] fields = typeof(T).GetFields();
            foreach (System.Reflection.FieldInfo field in fields)
            {
                object[] objs = field.GetCustomAttributes(typeof(DescriptionAttribute), false);    //获取描述属性
                if (objs.Length > 0 && (objs[0] as DescriptionAttribute).Description == description)
                {
                    return (T)field.GetValue(null);
                }
            }
            throw new ArgumentException(string.Format("{0} 未能找到对应的枚举.", description), "Description");
        }
        /// <summary>
        /// 批量导出商户规则(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.McRVShopRuleExport, PermissionList.ReceiptShopRuleExport)]
        public async Task<JsonResult> ExportRVShopRuleByCondition(long? mallID, long? shopID, string shopName)
        {
            long count = await rvShopRuleConfigRepo.GetCount(mallID, shopID, shopName);
            if (count > 0)
            {
                var filterExp = new
                {
                    MallID = mallID,
                    ShopID = shopID,
                    ShopName = shopName
                };
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                if (mallID.HasValue)
                    exportexcel.MallID = mallID.Value;
                exportexcel.ExportExcelType = ExportExcelType.RVShopRuleList;
                exportexcel.FilterExp = filterExp.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    int pagesize = 2000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    //var list = await posTicketBonusRepo.GetListExport(mallId.Value, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, pagesize, null);
                    List<RVShopRuleConfig> list;
                    DataTable filedt = new DataTable();

                    list = await rvShopRuleConfigRepo.GetList(mallID, shopID, shopName, 1, pagesize);

                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "商户规则列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/RVShopRule/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                        var shopIDList = list.Select(t => t.ShopID).ToList();
                        var shopList = await shopRepo.GetListAsync(t => shopIDList.Contains(t.ID));
                        if (list.Count < pagesize)
                        {
                            string fileName = dt.ToString("yyyyMMddHHmmss") + ".xlsx";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetRVShopRuleDataTable(list, shopList), filePath, fileName);
                        }
                        else
                        {
                            var firstdt = DownExcelBLL.GetRVShopRuleDataTable(list, shopList);
                            filedt.Merge(firstdt);
                            int fileindex = 1;
                            for (int i = 2; i < pagecount; i++)
                            {
                                //var _list = await posTicketBonusRepo.GetListExport(mallId.Value, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, pagesize, tempid);
                                List<RVShopRuleConfig> _list;

                                _list = await rvShopRuleConfigRepo.GetList(mallID, shopID, shopName, i, pagesize);
                                if (_list != null && _list.Count() > 0)
                                {
                                    var _shopIDList = list.Select(t => t.ShopID).ToList();
                                    var _shopList = await shopRepo.GetListAsync(t => _shopIDList.Contains(t.ID));
                                    var tempdt = DownExcelBLL.GetRVShopRuleDataTable(_list, _shopList);
                                    filedt.Merge(tempdt);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            if (filedt.Rows.Count > 0)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + ".xlsx";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                filedt.Clear();
                            }
                        }
                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/RVShopRule/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Request.GetServerMapPath("~/Temp/RVShopRule/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "RVShopRule/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "RVShopRule", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //if (isFlag)
                            //{
                            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            //}
                            //else
                            //{
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            //}
                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

        }
        /// <summary>
        /// 商户小票配置转换
        /// </summary>
        /// <param name="value"></param>
        /// <param name="shopReceiptList"></param>
        private static string GetShopReceiptConfig(string filePath, string fileName, Dictionary<string, string> dictImgFile)
        {
            if (!string.IsNullOrWhiteSpace(filePath) && !string.IsNullOrWhiteSpace(fileName))
            {
                //templateNumber = !string.IsNullOrWhiteSpace(templateNumber) ? templateNumber : "";
                var imgFile = Directory.GetFiles(filePath).FirstOrDefault(x => x == Path.Combine(filePath, fileName));
                if (System.IO.File.Exists(imgFile))
                {
                    if (dictImgFile.ContainsKey(fileName))
                    {
                        return dictImgFile[fileName];
                        //shopReceiptList.Add(new ShopReceiptConfig()
                        //{
                        //    Thumbnail = dictImgFile[fileName],
                        //    TemplateNumber = templateNumber
                        //});
                    }
                    else
                    {
                        var (uploadErr, uploadFullPath, uploadFilePath) = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload,WebConfig.img_folder, imgFile);

                        if (string.IsNullOrEmpty(uploadErr))
                        {
                            var imgUrl =string.Format("{0}/{1}", WebConfig.img_folder,uploadFilePath);
                            dictImgFile.Add(fileName, imgUrl);
                            return imgUrl;
                        }
                        
                        //string[] file = new string[] { imgFile };
                        ////上传图片到图片服务器
                        //string result = UploadClient.Upload(file);
                        //var obj = JObject.Parse(result);
                        //var success = obj.Value<bool>("success");
                        //if (success)
                        //{
                        //    var imgUrl = WebConfig.img_folder + "/" + obj.Value<string>("filePath");
                        //    dictImgFile.Add(fileName, imgUrl);
                        //    return imgUrl;
                        //    //shopReceiptList.Add(new ShopReceiptConfig()
                        //    //{
                        //    //    Thumbnail = imgUrl,
                        //    //    TemplateNumber = templateNumber
                        //    //});
                        //}
                    }
                }
            }

            return "";
        }

        /// <summary>
        /// 强制审核通过拍照积分
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.McRVForceApproved)]
        public async Task<ActionResult> DoForceApprovedPosTicketBonus(long id, double bonus)
        {
            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == id && t.Status == PosTicketBonusStatus.Fail && t.DelStatus == Status.Normal
            , PosTicketBonusRepo.Update
            .Set(t => t.Status, PosTicketBonusStatus.Approved)
            .Set(t => t.Bonus, bonus)
            .Set(t => t.VerifyMsg, "")
            .Set(t => t.ApproverID, Identity.CMSUser.ID)
            .Set(t => t.Approver, Identity.CMSUser.Name)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.ApprovedTime, DateTime.Now));
            if (posTicketBonus == null)
            {
                return Json(new { success = false, err = "操作的拍照积分不符合条件。" });
            }
            return Json(new { success = true });
        }

        #region 抽样复审
        /// <summary>
        /// 小票抽样复审
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.RVReceiptSampleReVerifyEdit)]
        public async Task<ActionResult> ReceiptSampleReVerifyEdit()
        {
            ViewBag.currentuser = Identity.CMSUser.Name;
            //开启配置的商场
            var mallIDList = await GetReceiptMallIDList();

            PosTicketBonus posTicketBonus = null;
            //开启配置的商场
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
                //return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McNotReceiptVerify");
            }

            //获取小票审核规则配置
            var rvRule = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
            var verfiyNumber = rvRule != null ? rvRule.ReceiptVerifyNumber : 1;

            //解锁当前所以锁定超时的记录数据(10分钟)
            await mallReceiptSampleReVerifyTaskRepo.UpdateManyAsync(t =>
            t.IsLock
            && t.LockTime <= DateTime.Now.AddMinutes(-10), MallReceiptSampleReVerifyTaskRepo.Update
            .Set(t => t.IsLock, false)
            .Set(t => t.LockPeopleID, 0)
            .Set(t => t.LockPeopleor, "")
            .Set(t => t.LockTime, null)
            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
            .Set(t => t.Updator, Identity.CMSUser.Name)
            .Set(t => t.UpdateTime, DateTime.Now));

            //查询锁定的抽样复审任务
            var mRSRTask = await mallReceiptSampleReVerifyTaskRepo.GetAsync(t => mallIDList.Contains(t.MallID)
            && t.IsLock
            && t.LockPeopleID == Identity.CMSUser.ID);

            if (mRSRTask == null)
            {
                //分配抽样复审任务单
                mRSRTask = await mallReceiptSampleReVerifyTaskRepo.FindOneAndUpdateAsync(t => mallIDList.Contains(t.MallID)
                && !t.IsLock,
              MallReceiptSampleReVerifyTaskRepo.Update
              .Set(t => t.IsLock, true)
              .Set(t => t.LockPeopleID, Identity.CMSUser.ID)
              .Set(t => t.LockPeopleor, Identity.CMSUser.Name)
              .Set(t => t.LockTime, DateTime.Now)
              .Set(t => t.UpdatorID, Identity.CMSUser.ID)
              .Set(t => t.Updator, Identity.CMSUser.Name)
              .Set(t => t.UpdateTime, DateTime.Now), sortExp: t => t.ID, sortType: SortType.Ascending, writeConcern: WriteConcern.Acknowledged);
            }

            if (mRSRTask == null)
            {
                //TODO 跳转到无单据页面
                //Util.CommonBLL.GotoError(1, "没有需要抽样复审的记录数据");
                return Redirect(WebConfig.SiteDomain_Current + "/OutSource/McNotReceiptVerify?type=2");
            }

            posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == mRSRTask.RefID, readPreference: ReadPreference.PrimaryPreferred);

            if (posTicketBonus == null)
            {
                return View();
            }
            ///获取商场配置
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == posTicketBonus.MallID);
            ///是否显示AI小票识别结果
            bool isShowResult = true;
            if (mallConfig != null && mallConfig.IsNotShowReceiptDiscernResult)
            {
                isShowResult = false;
            }

            if (isShowResult)
            {
                ///小票AI识别结果记录
                var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.RefID == posTicketBonus.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                {
                    var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                    if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                    {
                        var shopList = await shopRepo.GetShopListByCondition(posTicketBonus.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                        if (shopList != null && shopList.Count > 0)
                        {
                            ViewBag.orcShop = shopList[0];
                            ViewBag.ocrShopID = shopList[0].ID;
                        }
                    }
                }
                ViewBag.ReceiptDiscernResult = rdResult;
                ViewBag.IsShowResult = 1;
            }

            //快捷回复
            var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == posTicketBonus.MallID && t.Status == Status.Normal);
            if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
            {
                var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                {
                    rvMallQuickReplyList = new List<RVMallQuickReply>();
                    foreach (var item in rvBaseQuickReplyList)
                    {
                        rvMallQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = item.ReplyType,
                            ReplyContent = item.ReplyContent,
                            ReplyMaxType = item.ReplyMaxType
                        });
                    }
                }
            }

            ViewBag.MallReceiptSampleReVerifyTask = mRSRTask;
            ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
            ViewBag.PosTicketBonus = posTicketBonus;
            return View();
        }


        /// <summary>
        /// 小票抽样复审提交
        /// </summary>
        /// <param name="op"></param>
        /// <param name="postData"></param>
        /// <param name="mRSRTaskID">小票抽样复审任务ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RVReceiptSampleReVerifyEdit, PermissionList.ReceiptSampleReVerifyEdit)]
        public async Task<ActionResult> DoReceiptSampleReVerifyEdit(string op, string postData, long mRSRTaskID)
        {
            var flag = false;
            try
            {
                var mRSRTask = await mallReceiptSampleReVerifyTaskRepo.GetAsync(t => t.ID == mRSRTaskID);
                if (mRSRTask == null)
                {
                    return Json(new { success = flag, isGotoDetailPage = true, err = "你当前小票抽样复审的审核任务已被处理！" });
                }

                if (string.IsNullOrWhiteSpace(postData))
                {
                    return Json(new { success = flag, err = "需要提交小票数据！" });
                }

                var model = JsonConvert.DeserializeObject<PosTicketBonus>(postData, settings);
                //调用代理
                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == model.ID);

                if (entity == null)
                {
                    return Json(new { success = flag, err = "查询不到当前小票！" });
                }

                if (entity != null && entity.DelStatus == Status.Deleted)
                {
                    return Json(new { success = flag, err = "已被用户撤销，请审核下一个" });
                }
                if (op == "1" && entity != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                {
                    return Json(new { success = flag, err = "消费时间不能大于当前时间" });
                }

                entity.BonusAction = BonusAction.Cost;

                //if (op != "0")
                //{
                //    IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                //    var card = await userAgent.GetMallCard(mallID: model.MallID, userID: model.UID);

                //    if (card == null)
                //    {
                //        return Json(new { success = flag, err = "该会员卡不存在(调用代理)" });
                //    }
                //    entity.UID = card.UID;
                //    entity.CardNo = card.CardNo;
                //    entity.Mobile = card.Mobile;
                //}

                var record = new MallReceiptSampleReVerifyRecord();

                //之前调用接口形式修改小票审核记录，现改为直接修改
                record.MallID = entity.MallID;
                record.RefID = entity.ID;
                record.TradeTime = entity.TradeTime;
                record.Amount = entity.Amount;
                record.ShopID = entity.ShopID;
                record.ShopName = entity.ShopName;
                record.DeviceID = !string.IsNullOrEmpty(entity.DeviceID) ? entity.DeviceID : "";
                record.SerialNo = !string.IsNullOrEmpty(entity.SerialNo) ? entity.SerialNo : "";
                record.RVReplyReason = !string.IsNullOrEmpty(entity.RVReplyReason) ? entity.RVReplyReason : "";
                record.RVReplyMaxType = entity.RVReplyMaxType;
                record.AuditBillType = entity.AuditBillType;
                record.PosTicketBonusStatus = entity.Status;
                record.ApproverID = Identity.CMSUser.ID;
                record.Approver = Identity.CMSUser.Name;
                record.ApproverTime = DateTime.Now;
                record.PosTicketBonusCreateTime = entity.CreateTime;

                record.AuditAmount = model.Amount;
                record.AuditShopID = model.ShopID;
                record.AuditShopName = model.ShopName;
                record.AuditSerialNo = !string.IsNullOrEmpty(model.SerialNo) ? model.SerialNo : "";
                record.AuditTradeTime = model.TradeTime;
                record.AuditRVReplyReason = !string.IsNullOrEmpty(model.RVReplyReason) ? model.RVReplyReason : "";
                record.AuditRVReplyMaxType = model.RVReplyMaxType;
                record.AuditDeviceID = !string.IsNullOrEmpty(model.DeviceID) ? model.DeviceID : "";
                record.AuditPosTicketBonusStatus = model.Status;

                if (op == "1")//审核通过
                {
                    record.AuditPosTicketBonusStatus = PosTicketBonusStatus.Approved;
                }
                else if (op == "0")//驳回
                {
                    record.AuditPosTicketBonusStatus = PosTicketBonusStatus.Reject;
                }

                #region 抽样复审与拍照积分审核字段对比
                record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Right;
                record.ShopIsEqual = true;
                if (record.ShopID != record.AuditShopID)
                {
                    record.ShopIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                record.AmountIsEqual = true;
                if (record.Amount != record.AuditAmount)
                {
                    record.AmountIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                record.TradeTimeIsEqual = true;
                if (record.TradeTime != record.AuditTradeTime)
                {
                    record.TradeTimeIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                record.SerialNoIsEqual = true;
                if (record.SerialNo != record.AuditSerialNo)
                {
                    record.SerialNoIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                record.DeviceIDIsEqual = true;
                if (record.DeviceID != record.AuditDeviceID)
                {
                    record.DeviceIDIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                record.RVReplyReasonIsEqual = true;
                if (record.RVReplyReason != record.AuditRVReplyReason)
                {
                    record.RVReplyReasonIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                record.PosTicketBonusStatusIsEqual = true;
                if (record.PosTicketBonusStatus != record.AuditPosTicketBonusStatus)
                {
                    record.PosTicketBonusStatusIsEqual = false;
                    record.ReceiptSampleReVerifyStatus = ReceiptSampleReVerifyStatus.Error;
                }
                #endregion

                await mallReceiptSampleReVerifyRecordRepo.InsertAsync(record);
                await mallReceiptSampleReVerifyTaskRepo.FindOneAndDeleteAsync(t => t.ID == mRSRTaskID);

                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == entity.ID,
                    PosTicketBonusRepo.Update
                    .Set(t => t.ReceiptActionStatus, ReceiptActionStatus.SampleReVerify)
                    .Set(t => t.ReceiptSampleReVerifyStatus, record.ReceiptSampleReVerifyStatus)
                    .Set(t => t.UpdateTime, DateTime.Now));

                //抽样复审结果写入小票识别明细表
                var ocrDiscernResultDetail = await ocrDiscernResultDetailRepo.GetAsync(t => t.PosTicketBonusID == entity.ID);
                if (ocrDiscernResultDetail != null)
                {
                    if (record.ReceiptSampleReVerifyStatus == ReceiptSampleReVerifyStatus.Right)
                        ocrDiscernResultDetail.ReVerifyStatus = ReVerifyStatus.Right;
                    if (record.ReceiptSampleReVerifyStatus == ReceiptSampleReVerifyStatus.Error)
                    {
                        ocrDiscernResultDetail.ReVerifyStatus = ReVerifyStatus.Error;
                        ocrDiscernResultDetail.TaskStatus = QueueTaskStatus.Awaiting;
                        ocrDiscernResultDetail.Amount = record.AuditAmount;
                        ocrDiscernResultDetail.ShopID = record.AuditShopID;
                        ocrDiscernResultDetail.ShopName = record.AuditShopName;
                        ocrDiscernResultDetail.SerialNo = record.AuditSerialNo;
                        ocrDiscernResultDetail.TradeTime = record.AuditTradeTime;
                        ocrDiscernResultDetail.RVReplyReason = record.AuditRVReplyReason;
                        ocrDiscernResultDetail.AuditStatus = record.AuditPosTicketBonusStatus;
                        ocrDiscernResultDetail.UpdateTime = DateTime.Now;
                    }
                    await ocrDiscernResultDetailRepo.UpdateOneAsync(x => x.PosTicketBonusID == ocrDiscernResultDetail.PosTicketBonusID, ocrDiscernResultDetail);
                }
                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });

        }

        /// <summary>
        /// 退出抽样复审
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ReturnReceiptSampleReVerify(long mRSRTaskID)
        {
            //解锁当前所以锁定超时的记录数据(10分钟)
            await mallReceiptSampleReVerifyTaskRepo.FindOneAndUpdateAsync(t => t.ID == mRSRTaskID && t.IsLock, MallReceiptSampleReVerifyTaskRepo.Update
            .Set(t => t.IsLock, false)
            .Set(t => t.LockPeopleID, 0)
            .Set(t => t.LockPeopleor, "")
            .Set(t => t.LockTime, null)
            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
            .Set(t => t.Updator, Identity.CMSUser.Name)
            .Set(t => t.UpdateTime, DateTime.Now));
            return Json(new { success = true });
        }
        #endregion
        /// <summary>
        /// 猫酷众包-小票审核用量统计
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<ActionResult> McRVDosageStatistic(long id)
        {
            ViewBag.smid = id;
            var mall = await mallRepo.GetAsync(t => t.ID == id);
            ViewBag.Mall = mall;
            var mallConfig = await mallConfigRepo.GetAsync(x => x.MallID == id);
            if (mallConfig != null)
            {
                //开启小票识别
                if (mallConfig.IsOpenInvoiceDiscern)
                {
                    var aiRVMallPluginDetailModel = await _AIReceiptVerifyBusiness.GetAppStoreDetail(id);
                    ViewBag.AIRVMallPluginDetailModel = aiRVMallPluginDetailModel;
                }
            }
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <returns></returns>
        public async Task<ActionResult> McRVDosageStatisticListView(long mid, DateTime? startTime, DateTime? endTime, string jsFunc)
        {
            //结束时间处理
            if (endTime.HasValue)
            {
                //加一天减一秒 23:59:59
                endTime = endTime.Value.AddDays(1).AddSeconds(-1);
            }
            //AI调用量
            var aiDiscernCount = await selfDevelopDiscernBasicRepo.CountAsync(t => t.MallID == mid && t.CreatedOn >= startTime && t.CreatedOn <= endTime);
            ViewBag.AiDiscernCount = aiDiscernCount;
            //拍照单总量
            var posTicketBonusSumCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mid && t.CreateTime >= startTime && t.CreateTime <= endTime);
            ViewBag.PosTicketBonusSumCount = posTicketBonusSumCount;
            ////拍照单提交量
            //var posTicketBonusSubmitCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mid && t.CreateTime >= startTime && t.CreateTime <= endTime && t.Status != PosTicketBonusStatus.WaitApprove);
            // 拍照单提交率
            var submitRatio = aiDiscernCount == 0 ? 0 : Math.Floor(((decimal)posTicketBonusSumCount / (decimal)aiDiscernCount) * 100);
            ViewBag.SubmitRatio = submitRatio;
            //审核通过量
            var posTicketBonusApprovedCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mid && t.CreateTime >= startTime && t.CreateTime <= endTime && t.Status == PosTicketBonusStatus.Approved);
            ViewBag.PosTicketBonusApprovedCount = posTicketBonusApprovedCount;
            // 审核通过率
            var ApprovedRatio = posTicketBonusSumCount == 0 ? 0 : Math.Floor(((decimal)posTicketBonusApprovedCount / (decimal)posTicketBonusSumCount) * 100);
            ViewBag.ApprovedRatio = ApprovedRatio;
            //自动审核量
            var passCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mid && t.CreateTime >= startTime && t.CreateTime <= endTime && t.IsInvoiceAutomaticPass);
            ViewBag.PassCount = passCount;
            // 自动审核率
            var passRatio = posTicketBonusSumCount == 0 ? 0 : Math.Floor(((decimal)passCount / (decimal)posTicketBonusSumCount) * 100);
            ViewBag.PassRatio = passRatio;
            return View();
        }
    }
}
