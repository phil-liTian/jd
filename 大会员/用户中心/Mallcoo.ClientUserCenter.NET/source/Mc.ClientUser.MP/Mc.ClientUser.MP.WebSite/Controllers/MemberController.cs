using ICSharpCode.SharpZipLib.Zip;
using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.Business.DataDict;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Framing.Impl;
using System.Data;
using System.Text;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class MemberController : BaseController
    {
        #region 实例化仓储
        MallCardSettingRepo mallCardSettingRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardSettingRepo>();
		MallRepo mallRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallRepo>();
		MemberCardConfigRepo memberCardConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberCardConfigRepo>();
		ActiveBonusRuleRepo activeBonusRuleRepo = MongoDB.Repository.RepositoryContainer.Resolve<ActiveBonusRuleRepo>();
		MallCategoryRepo mallCategoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCategoryRepo>();
		MBonusActivityRuleRepo mBonusActivityRuleRepo = MongoDB.Repository.RepositoryContainer.Resolve<MBonusActivityRuleRepo>();
		MemberBusiness memberBusiness = MongoDB.Repository.RepositoryContainer.Resolve<MemberBusiness>();
		GradeChangeRuleRepo gradeChangeRuleRepo = MongoDB.Repository.RepositoryContainer.Resolve<GradeChangeRuleRepo>();
		GradeChangeRuleV2Repo gradeChangeRuleV2Repo = MongoDB.Repository.RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
		MemberPrivilegeRepo memberPrivilegeRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberPrivilegeRepo>();
		AutoIncrementedRepo autoIncrementedRepo = MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepo>();
		GradeRecordRepo gradeRecordRepo = MongoDB.Repository.RepositoryContainer.Resolve<GradeRecordRepo>();
		MallCardRepo mallCardRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardRepo>();
		OperationLogRepo operationLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<OperationLogRepo>();
		UserRepo userRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserRepo>();
		UserSNSInfoRepo userSNSInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserSNSInfoRepo>();
		OffLineMallCardRepo offLineMallCardRepo = MongoDB.Repository.RepositoryContainer.Resolve<OffLineMallCardRepo>();
		ProjectConfigRepo projectConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<ProjectConfigRepo>();
		UserInfoRepo userInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserInfoRepo>();
		RegionRepo regionRepo = MongoDB.Repository.RepositoryContainer.Resolve<RegionRepo>();
		MallCardFieldsSettingRepo mallCardFieldsSettingRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
		AddMemberRepo addMemberRepo = MongoDB.Repository.RepositoryContainer.Resolve<AddMemberRepo>();
		ExportExcelRepo exportExcelRepo = MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>();
		ChangeMobileHistoryRepo changeMobileHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
		MallConfigRepo mallConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepo>();
        InternationalMobileCodeRepo internationalMobileCodeRepo = MongoDB.Repository.RepositoryContainer.Resolve<InternationalMobileCodeRepo>(); 
        MBonusRuleRepo mBonusRuleRepo = MongoDB.Repository.RepositoryContainer.Resolve<MBonusRuleRepo>();
		MemberCardConfigSNSRepo memberCardConfigSNSRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
		MemberTagRepo memberTagRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberTagRepo>();
		ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
		MemberPrivilegeRepoV2 memberPrivilegeRepoV2 = MongoDB.Repository.RepositoryContainer.Resolve<MemberPrivilegeRepoV2>();
		MemberPrivilegeStyleRepo memberPrivilegeStyleRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberPrivilegeStyleRepo>();
        DouyinUserSNSInfoRepo douyinUserSNSInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
        DouyinMemberCardConfigRepo douyinMemberCardConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();


        private static AliPayVipMemberCardConfigRepo aliPayVipMemberCardConfigRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<AliPayVipMemberCardConfigRepo>();
			}
		}

		private static AliPayVipMemberRepo aliPayVipMemberRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<AliPayVipMemberRepo>();
			}
		}


		private static Mc.ClientUser.ESRepository.AddMemberRepo_ES addMemberRepoEs
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.AddMemberRepo_ES>();
			}
		}
		private static Mc.ClientUser.ESRepository.GradeRecordRepo_ES gradeRecordRepoEs
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.GradeRecordRepo_ES>();
			}
		}
		private static BatchUpLoadTaskRepo batchUpLoadTaskRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<BatchUpLoadTaskRepo>();
			}
		}
		private static BatchUpLoadTaskLogRepo batchUpLoadTaskLogRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<BatchUpLoadTaskLogRepo>();
			}
		}
		private static WXOpenidAndMimiRepo wxOpenidAndMimiRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
			}
		}
		private static UserBusinessPoolRepo userBusinessPoolRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<UserBusinessPoolRepo>();
			}
		}
		private static MpExportBusTaskRepo mpExportBusTaskRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<MpExportBusTaskRepo>();
			}
		}
		private static UserLoginOffHistoryRepo userLoginOffHistoryRepo
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<UserLoginOffHistoryRepo>();
			}
        }
        private static MemberLoginOffHistoryRepo memberLoginOffHistoryRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<MemberLoginOffHistoryRepo>();
            }
        }
        #endregion

        #region 属性
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
				return MongoDB.Repository.RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }

        private static MeiTuanMemberPointAuthHisRepo meiTuanMemberPointAuthHisRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<MeiTuanMemberPointAuthHisRepo>();
            }
        }

		private static Mc.ClientUser.ESRepository.MallCardRepo_ES mallCardRepoEs
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.MallCardRepo_ES>();
			}
		}

		private static Mc.ClientUser.ESRepository.UserRepo_ES userRepoEs
		{
			get
			{
				return MongoDB.Repository.RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.UserRepo_ES>();
			}
		}
		#endregion

		#region 会员
		/// <summary>
		/// 猫酷会员-列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.MallMemberList)]
		[HenLongThirdCrm]
		public async Task<ActionResult> MallMemberList()
		{
			//IUser user = ThirdPartContext.GetUserHelper(Identity.MallID);
			//ViewBag.mccList = await user.GetMemberCardConfigList(mallID: Identity.MallID);
			ViewBag.mccList = await memberCardConfigRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Status.Normal);
			ViewBag.mallID = Identity.MallID;

			var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == Identity.MallID);
			if (mallcardsetting != null)
			{
				ViewBag.CRMType = mallcardsetting.CRMType;
			}
			return View();
		}

		/// <summary>
		/// 猫酷会员-数据列表
		/// </summary>
		/// <param name="shopId"></param>
		/// <param name="jsFunc"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MallMemberList)]
		[HenLongThirdCrm]
		public async Task<ActionResult> MallMemberListView(long? mallid, long? id, string cardno, string mobile, int? cardtypeid, DateTime? applytimestart, DateTime? applytimeend, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimestart, DateTime? createtimeend, long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			Tuple<List<MallCard>, long> data = null;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_MallCard"]);
			//int openEs = AppSettingsConfig.EsData_MallCard;
			if (openEs)
			{
				data = await mallCardRepoEs.GetList(mallid.Value, id, cardno, mobile, cardtypeid, applytimestart, applytimeend, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimestart, createtimeend, sourceMallID, activeTimeStart, activeTimeEnd, pageIndex, pageSize);
			}
			else
			{
				data = await mallCardRepo.GetTupleList(mallid.Value, id, cardno, mobile, cardtypeid, applytimestart, applytimeend, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimestart, createtimeend, sourceMallID, activeTimeStart, activeTimeEnd, pageIndex, pageSize);
			}
			var list = data.Item1;
			var count = (int)data.Item2;
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
			if (list != null && list.Count > 0)
			{
				var uidlist = list.Select(x => x.UID).ToList();
				var userinfolist = await userInfoRepo.GetListAsync(x => uidlist.Contains(x.UID));
				ViewBag.userinfolist = userinfolist;
				var mallCardSnsList = await mallCardSNSRepo.GetListAsync(t => t.MallID == mallid.Value && uidlist.Contains(t.UserID) && t.SNSType == SNSType.AliPay && t.Status == Status.Normal);
				if (mallCardSnsList != null && mallCardSnsList.Count > 0)
				{
					var mallCardSnsUidList = mallCardSnsList.Select(t => t.UserID).ToList();
					ViewBag.mallCardSnsUidList = mallCardSnsUidList;
				}
			}

			//获取CMSUser信息
			var cmsUser = Identity.CMSUser;
			ViewBag.CMSUser = cmsUser;

			var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallid.Value);
			ViewBag.mallConfig = mallConfig;
			ViewBag.mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallid);
			ViewBag.memberCardConfigList = await memberCardConfigRepo.GetList(mallid);
			ViewBag.list = list;
			ViewBag.pager = pager;
			var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == Identity.MallID && x.IsDel == false);
			ViewBag.membertaglist = membertaglist;

			ViewBag.MallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal || t.Status == Status.Freezed, includeFieldExp: t => new { t.ID, t.Name });

			return View();
		}

		/// <summary>
		/// 修改会员等级
		/// </summary>
		/// <param name="id"></param>
		/// <param name="cardid"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<ActionResult> ChangeCardType(long id, long mallid, long cardtypeid, string cardtype, string remark)
		{
			bool success = false;

			string err = string.Empty;
			//IUser user = ThirdPartContext.GetUserHelper(mallid);
			//var mallcard = await user.GetMallCard(mallid, ID: id);
			var mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallid && x.ID == id);//冻结也可以修改等级
			if (mallcard == null)
			{
				err = "参数错误，不存在该数据";
			}
			else
			{
				if (mallcard.CardTypeID.HasValue && mallcard.CardTypeID.Value == cardtypeid)
				{
					return Json(new { success = success, err = "当前等级已经是" + mallcard.CardTitle });
				}
				object oldomcc = Newtonsoft.Json.JsonConvert.SerializeObject(mallcard);
				long? b_cardtypeid = mallcard.CardTypeID;
				string b_title = mallcard.CardTitle;

				#region 注释
				//var mmc = await memberCardConfigRepo.GetAsync(t => t.ID == cardtypeid);
				//if (mmc != null)
				//{
				//    mallcard.CardTypeID = mmc.ID;
				//    mallcard.CardTitle = mmc.Title;
				//    mallcard.CardLevel = mmc.CardLevel;
				//}

				//mallcard.UpdateTime = DateTime.Now;
				//mallcard.Updator = Identity.CMSUser.Name;
				//mallcard.UpdatorID = Identity.CMSUser.ID;
				////await user.UpdateMallCard(id, mallcard);


				////集团商场等级变更
				//var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallcard.MallID));
				//if (projectconfig != null && projectconfig.IsGroupMember)
				//{
				//    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == id, mallcard);
				//    foreach (var mid in projectconfig.IDList)
				//    {
				//        var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mid && t.CardLevel == mallcard.CardLevel);
				//        if (membercardconfig != null)
				//        {
				//            UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
				//            update = MallCardRepo.Update.Set(x => x.Address, mallcard.Address)
				//                .Set("CardTypeID", membercardconfig.ID)
				//                .Set("CardTitle", membercardconfig.Title)
				//                .Set("CardLevel", membercardconfig.CardLevel)
				//                .Set("UpdateTime", DateTime.Now);
				//            await mallCardRepo.UpdateManyAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
				//        }
				//    }

				//}
				//else
				//{
				//    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == id, mallcard);
				//}

				//object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(mallcard);
				//await operationLogRepo.AddLog(mallid, mallcard.UpdatorID, mallcard.Updator, "MallCard", 2, oldomcc, newomcc);

				////等级变更提醒
				//var memberpri = await memberPrivilegeRepo.GetAsync(t => t.MallID == mallcard.MallID);
				//var privilegeStr = "";
				//if (memberpri != null && memberpri.MemberPrivilegeItemList != null && memberpri.MemberPrivilegeItemList.Count > 0)
				//{
				//    memberpri.MemberPrivilegeItemList.ForEach(t =>
				//    {
				//        if (t.CardTypePrivilegeList != null && t.CardTypePrivilegeList.Count > 0 && t.CardTypePrivilegeList.FirstOrDefault(s => s.MemberCardConfigID == mallcard.CardTypeID) != null)
				//        {
				//            privilegeStr += t.MainTitle + ";";
				//        }
				//    });
				//    privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
				//}

				////添加记录
				//GradeRecord graderecord = new GradeRecord();

				////判断手动调整的升降级类型
				//var mccafter = await memberCardConfigRepo.GetAsync(t => t.ID == cardtypeid);
				//if (b_cardtypeid.HasValue)
				//{
				//    var mccbefore = await memberCardConfigRepo.GetAsync(t => t.ID == b_cardtypeid.Value);
				//    if (mccbefore != null)
				//    {
				//        if ((int)mccafter.CardLevel > (int)mccbefore.CardLevel)
				//        {
				//            graderecord.GradeType = GradeType.Upgrade;
				//        }
				//        else
				//        {
				//            graderecord.GradeType = GradeType.Degrade;
				//        }
				//    }
				//    else
				//    {
				//        graderecord.GradeType = GradeType.Upgrade;
				//    }
				//}
				//else
				//{
				//    graderecord.GradeType = GradeType.Upgrade;
				//}

				//graderecord.MallID = mallcard.MallID;
				//graderecord.CardNo = mallcard.CardNo;
				//graderecord.Mobile = mallcard.Mobile;
				////graderecord.GradeType = GradeType.ManualAdjust;
				//graderecord.IsHandadjustment = false;
				//graderecord.CardTypeBeforeID = b_cardtypeid.HasValue ? b_cardtypeid.Value : 0;
				//graderecord.TitleBefore = b_title;
				//graderecord.CardTypeAfterID = cardtypeid;
				//graderecord.TitleAfter = cardtype;

				//graderecord.CreateTime = DateTime.Now;
				//graderecord.CreatorID = Identity.CMSUser.ID;
				//graderecord.Creator = Identity.CMSUser.Name;
				//graderecord.UserID = mallcard.UID;
				//graderecord.Bonus = mallcard.TotalBonus;
				//graderecord.MallCardID = mallcard.ID;
				//await gradeRecordRepo.InsertAsync(graderecord);
				#endregion

				Dictionary<string, string> dict = new Dictionary<string, string>();
				dict.Add("MemberCardConfigID", cardtypeid.ToString());
				dict.Add("GraderecordRemark", remark);
				dict.Add("GradeChangeType", ((int)GradeChangeType.ManualAdjust).ToString());
                //业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
                dict.Add("BusinessType", "3");
                //业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
                dict.Add("BusinessName", "MP后台");
                //业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
                dict.Add("BusinessParameter", "");
                Service.ContractModel.UpdateMallCardRequest mallCardRequest = new Service.ContractModel.UpdateMallCardRequest()
				{
					MallID = mallid,
					UID = mallcard.UID,
					Mobile = mallcard.Mobile,
					RefID_get = mallcard.RefID,
					CardNO_get = mallcard.CardNo,
					UpdterID = Identity.CMSUser.ID,
					Updator = Identity.CMSUser.Name,
					UpdateDic = dict
				};
				var res = await ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(mallCardRequest);
				if (res.Code == 1)
				{
					var mCard = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
					if (mCard != null)
					{
						object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(mCard);
						await operationLogRepo.AddLog(mallid, Identity.CMSUser.ID, Identity.CMSUser.Name, "MallCard", 2, oldomcc, newomcc);
					}

					////推送口碑
					//Service.ContractModel.MallCardNotifyRequest request = new Service.ContractModel.MallCardNotifyRequest
					//{
					//    MallID = mallcard.MallID,
					//    UserID = mallcard.UID,
					//    Act = 2
					//};
					//try
					//{
					//    var response = await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request);
					//}
					//catch { }

					success = true;
				}
				else
				{
					err = res.Message;
				}

			}
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 导出商场会员列表(按条件导出)
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		//[CheckPermission(PermissionList.ExportExcelList,2)]
		[CheckPermission(PermissionList.MallMemberListExcel)]
		[HenLongThirdCrm]
		public async Task<JsonResult> ExportMallMembersByCondition(long? mallid, long? id, string cardno, string mobile, int? cardtypeid, DateTime? applytimestart, DateTime? applytimeend, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimestart, DateTime? createtimeend, long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, int exportCount = 200000)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}

			//long count = await mallCardRepo.GetCount(mallid.Value, id, cardno, mobile, cardtypeid, applytimestart, applytimeend, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimestart, createtimeend);
			long count = 0;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_MallCard"]);
			//int openEs = AppSettingsConfig.EsData_MallCard;
			if (openEs)
			{
				var data = await mallCardRepoEs.GetListExport(mallid.Value, id, cardno, mobile, cardtypeid, applytimestart, applytimeend, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimestart, createtimeend, sourceMallID, activeTimeStart, activeTimeEnd, 1, null);
				count = data.Item2;
			}
			else
			{
				count = await mallCardRepo.GetCount(mallid.Value, id, cardno, mobile, cardtypeid, applytimestart, applytimeend, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimestart, createtimeend, sourceMallID, activeTimeStart, activeTimeEnd);
			}

			if (count == 0)
			{
				return JsonResult(new { success = false, mess = "没有可以导出的数据" });
			}

			if (count > 5000000)
			{
				return JsonResult(new { success = false, mess = "当前导出数据量过大，请联系客户经理协助导出。" });
			}

			SearchMallCardViewModel searchModel = new SearchMallCardViewModel
			{
				UserID = id,
				MallID = mallid.Value,
				CardNo = cardno,
				CardTypeID = cardtypeid,
				Mobile = mobile,
				ApplyTimeStart = applytimestart,
				ApplyTimeEnd = applytimeend,
				CreateTimeStart = createtimestart,
				CreateTimeEnd = createtimeend,
				BonusStart = bonusstart,
				BonusEnd = bonusend,
				Status = status,
				IsBindUser = isbinduser,
				DataSource = dataSource,
				RefID = refid,
				ActiveTimeStart = activeTimeStart,
				ActiveTimeEnd = activeTimeEnd,
				SourceMallID = sourceMallID
			};

			var searchModelJson = JsonConvert.SerializeObject(searchModel);

			var stateList = new List<ProcessState> { ProcessState.NotProcess, ProcessState.Processing };
			var mpExportBusTask = await mpExportBusTaskRepo.GetAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallid.Value && t.FilterExp.Equals(searchModelJson) && t.BusinessType == 2 && stateList.Contains(t.ProcessState));
			if (mpExportBusTask != null)
			{
				return JsonResult(new { success = false, mess = "请勿重复导出！" });
			}

			var mpExportBusTaskCount = await mpExportBusTaskRepo.CountAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallid.Value && t.BusinessType == 2 && stateList.Contains(t.ProcessState));
			if (mpExportBusTaskCount > 3)
			{
				return JsonResult(new { success = false, mess = "请勿频繁导出！" });
			}

			ExportExcel exportexcel = new ExportExcel();
			exportexcel.UID = Identity.CMSUser.ID;
			exportexcel.MallID = mallid.Value;
			exportexcel.ExportExcelType = ExportExcelType.MallCardList;
			exportexcel.FilterExp = searchModelJson;
			exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
			exportexcel.ExportInTime = DateTime.Now;
			await exportExcelRepo.InsertAsync(exportexcel);

			//异步导出任务表
			var taskEntuty = new Entity.Task.MpExportBusTask()
			{
				MallID = mallid.Value,
				BusinessType = 2,
				FilterExp = searchModelJson,
				MpUserID = Identity.CMSUser.ID,
				ExportExcelID = exportexcel.ID,
				ExportCount = exportCount
			};

			await mpExportBusTaskRepo.InsertAsync(taskEntuty);

			return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
		}

		/// <summary>
		/// 会员编辑
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<ActionResult> MallMemberEdit(long? id, long? userid, string cardno = "")
		{
			var mc = new Entity.MallCard();
			mc.MallID = Identity.MallID;
			//IUser user = ThirdPartContext.GetUserHelper(Identity.MallID);
			if (id.HasValue)
			{
				//mc = await user.GetMallCard(Identity.MallID, ID:id.Value);
				mc = await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.ID == id.Value);//冻结也可以修改会员
			}
			else if (userid.HasValue)
			{
				mc = await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.UID == userid.Value);//冻结也可以修改会员
			}
			else if (!string.IsNullOrEmpty(cardno))
			{
				mc = await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.CardNo == cardno);//冻结也可以修改会员
			}
			if (mc != null)
			{
				var userinfo = await userInfoRepo.GetAsync(x => x.UID == mc.UID);
				if (userinfo != null)
				{
					if (userinfo.Birthday.HasValue)
					{
						//生日填写过的以生日为准计算年龄
						var nowNum = 0;
						var birNum = 0;
						if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
							int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
						{
							userinfo.Age = (nowNum - birNum) / 10000;
						}
					}
					//出生年份有值的以出生年份为准计算年龄
					if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
					{
						var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
						userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
					}
				}
				ViewBag.userinfo = userinfo;
			}
			var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == Identity.MallID && x.IsDel == false);
			var regionList = await regionRepo.GetListAsync(x => x.Status == 1);
			if (regionList?.Count > 0)
			{
				ViewBag.ProvinceList = regionList.Where(x => x.Depth == 1 && x.Status == 1).ToList();
				ViewBag.RegionList = regionList;
			}
			//ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1&&x.Status==1);
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == Identity.MallID);
            ViewBag.mallConfig = mallConfig;
			if(mallConfig!=null && mallConfig.IsInternationalMobileNumber)
			{
				var internationalMobileCodeList = await internationalMobileCodeRepo.GetAll();
                ViewBag.internationalMobileCodeList = internationalMobileCodeList;
            }

            ViewBag.mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == Identity.MallID);
			ViewBag.mallCard = mc;
			ViewBag.mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
			ViewBag.membertaglist = membertaglist;
			ViewBag.mccList = await memberCardConfigRepo.GetList(Identity.MallID);

			return View();
		}

		/// <summary>
		/// 用户编辑
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<ActionResult> UserInfoEdit(string userid, long mallID)
		{
			ViewBag.openID = "";
			long myuserID;
			var user = new User();
			user.MallID = mallID;
			var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(user.MallID) && s.Status != Status.Deleted);
			if (projectconfigObj != null)
			{
				if (long.TryParse(userid, out myuserID))
				{
					user = await userRepo.GetAsync(x => projectconfigObj.IDList.Contains(x.MallID) && x.ID == myuserID); //冻结也可以修改会员
					if (user != null)
					{
						var userinfo = await userInfoRepo.GetAsync(x => x.UID == user.ID);
						if (userinfo != null)
						{
							if (userinfo.Birthday.HasValue)
							{
								//生日填写过的以生日为准计算年龄
								var nowNum = 0;
								var birNum = 0;
								if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
									int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
								{
									userinfo.Age = (nowNum - birNum) / 10000;
								}
							}
							//出生年份有值的以出生年份为准计算年龄
							if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
							{
								var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
								userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
							}
						}
						ViewBag.userinfo = userinfo;

						var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == user.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin);
						//usersnsinfolist.Where(x=>x.UserID==sc.ID).OrderByDescending(x=>x.UpdateTime).Select(x=>x.OauthID).FirstOrDefault();
						ViewBag.openID = usersnsinfolist.OrderByDescending(x => x.UpdateTime).Select(x => x.OauthID).FirstOrDefault();
					}
				}

				var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == mallID && x.IsDel == false);
				var regionList = await regionRepo.GetListAsync(x => x.Status == 1);
				if (regionList?.Count > 0)
				{
					ViewBag.ProvinceList = regionList.Where(x => x.Depth == 1 && x.Status == 1).ToList();
					ViewBag.RegionList = regionList;
				}
				//ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1&&x.Status==1);
				var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
				ViewBag.mallCardSetting = mallCardSetting;
				ViewBag.user = user;
				var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
				ViewBag.mallcardfieldssettinglist = mallcardfieldssettinglist;

				ViewBag.membertaglist = membertaglist;
				ViewBag.mccList = await memberCardConfigRepo.GetList(mallID);

				List<string> cardSettingNames = new List<string>();
				if (mallCardSetting != null && mallCardSetting.RequiredFieldsList != null && mallCardSetting.RequiredFieldsList.Count > 0)
				{
					cardSettingNames.AddRange(mallCardSetting.RequiredFieldsList.Select(o => o.Name));
				}
				if (mallCardSetting != null && mallCardSetting.ProfileFieldsList != null && mallCardSetting.ProfileFieldsList.Count > 0)
				{
					cardSettingNames.AddRange(mallCardSetting.ProfileFieldsList.Select(o => o.Name));
				}
				if (mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
				{
					var noMallCardSettings = mallcardfieldssettinglist.Where(o => !cardSettingNames.Contains(o.Name)).OrderBy(o => o.Sort).ToList();
					if (noMallCardSettings != null && noMallCardSettings.Count > 0)
					{
						foreach (var item in noMallCardSettings)
						{
							if (item.Type == 0)
								item.Type = MallCardFieldsType.Text;
						}
					}

					ViewBag.noMallCardSettings = noMallCardSettings;
				}
			}

			return View();
		}

		/// <summary>
		/// 保存会员编辑
		/// </summary>
		/// <param name="postData"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<JsonResult> PostUserInfoEdit(long uid, long mallid, string mobile, string postdata)
		{
			if (!string.IsNullOrEmpty(postdata))
			{
				try
				{
					//Service.ContractModel.MallCardPostRequestV2 request = new Service.ContractModel.MallCardPostRequestV2();
					//request.MallCardPostCModel = new Service.ContractModel.MallCardPostCModel();
					//request.MallCardPostCModel.ID = id;
					//request.MallCardPostCModel.MallID = mallid;
					//request.MallCardPostCModel.Mobile = mobile;
					//request.MallCardPostCModel.UID = uid;
					//request.UserInfo = postdata;
					//request.MallCardPostCModel.DataSource = DataSource.Web;
					Service.ContractModel.UserPostRequestV2 request = new Service.ContractModel.UserPostRequestV2();
					request.UserPostCModel = new Service.ContractModel.UserPostCModel();
					request.UserPostCModel.ID = uid;
					request.UserPostCModel.MallID = mallid;
					request.UserPostCModel.Mobile = mobile;
					request.UserPostCModel.DataSource = DataSource.ManagementBackstage;
					request.UserInfo = postdata;
					request.UserPostCModel.UpdatorID = Identity.CMSUser.ID;
					request.UserPostCModel.Updator = Identity.CMSUser.Name;
					request.ModifySource = 1;
					try
					{
						//var res = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(request);

						var res = ClientUser.Service.Client.APIClient.GetInstance.PostUser(request);


						if (res.Code == 1)
						{
							object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(request.UserInfo);
							await operationLogRepo.AddLog(mallid, Identity.CMSUser.ID, Identity.CMSUser.Name, "UserInfo", 2, "", newomcc);
							return Json(new { success = true, err = "" });
						}
						else
						{
							return Json(new { success = false, err = res.Message });
						}
					}
					catch (Exception ex)
					{
						return Json(new { success = false, err = ex.Message });
					}
				}
				catch (Exception ex)
				{
					return Json(new { success = false, err = "数据错误！" });
				}
			}
			else
			{
				return Json(new { success = false, err = "数据错误！" });
			}
		}

		/// <summary>
		/// 用户详情
		/// </summary>
		/// <param name="id"></param>
		/// <param name="userid"></param>
		/// <param name="cardno"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserInfoDetail, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<ActionResult> UserInfoDetail(string userid, string mobile)
		{
			//var mc = new Entity.MallCard();
			ViewBag.openID = "";
			long myuserID;
			User user = null;
			//user.MallID = Identity.MallID;
			var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(Identity.MallID) && s.Status != Status.Deleted);
			if (projectconfigObj != null)
			{
				//if (long.TryParse(userid, out myuserID))
				//{
				//    user = await userRepo.GetAsync(x => projectconfigObj.IDList.Contains(x.MallID) && x.ID == myuserID); //冻结也可以修改会员
				if (long.TryParse(userid, out myuserID))
				{
					user = await userRepo.GetAsync(x => projectconfigObj.IDList.Contains(x.MallID) && x.ID == myuserID); //冻结也可以修改会员
				}
				else if (!string.IsNullOrEmpty(mobile))
				{
					//user = await userRepo.GetAsync(t => t.ProjectType == projectconfigObj.ID && t.Mobile == mobile && t.Status == Status.Normal);
					user = await userRepo.GetAsync(t => t.ProjectType == projectconfigObj.ID && t.Mobile == mobile && t.Status != Status.Deleted, sortExp: t => t.Status, sortType: SortType.Descending);
				}
				//if (long.TryParse(userid, out myuserID))
				//{
				//user = await userRepo.GetAsync(x => projectconfigObj.IDList.Contains(x.MallID) && x.ID == myuserID); //冻结也可以修改会员
				if (user != null)
				{
					var userinfo = await userInfoRepo.GetAsync(x => x.UID == user.ID);
					if (userinfo != null)
					{
						if (userinfo.Birthday.HasValue)
						{
							//生日填写过的以生日为准计算年龄
							var nowNum = 0;
							var birNum = 0;
							if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
								int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
							{
								userinfo.Age = (nowNum - birNum) / 10000;
							}
						}
						//出生年份有值的以出生年份为准计算年龄
						if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
						{
							var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
							userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
						}
					}
					ViewBag.userinfo = userinfo;

					//var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin);
					////usersnsinfolist.Where(x=>x.UserID==sc.ID).OrderByDescending(x=>x.UpdateTime).Select(x=>x.OauthID).FirstOrDefault();
					//ViewBag.openID = usersnsinfolist.OrderByDescending(x => x.UpdateTime).Select(x => x.OauthID).FirstOrDefault();
					//SNS用户信息
					var userSnsInfo = await userSNSInfoRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
					if (userSnsInfo != null)
					{
						ViewBag.openID = userSnsInfo.OauthID;
						ViewBag.UserSNSInfo = userSnsInfo;
						//微信openid与小程序openid关联表
						var wxMiniList = await wxOpenidAndMimiRepo.GetListAsync(t => t.MallID == Identity.MallID && t.OpenID == userSnsInfo.OauthID && t.Status == Status.Normal);
						ViewBag.WXOpenidAndMimiList = wxMiniList;
					}

					//SNS用户信息(支付宝用户)
					var userSnsInfoByAli = await userSNSInfoRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.AliPay, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
					ViewBag.UserSnsInfoByAli = userSnsInfoByAli;

                    //SNS用户信息(抖音用户)
                    var userSnsInfoDouYin = await userSNSInfoRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.DouYin, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                    ViewBag.UserSnsInfoDouYin = userSnsInfoDouYin;

                    // 抖音来客绑定信息
                    var douyinUserSNSInfo = await douyinUserSNSInfoRepo.GetAsync(t => t.UserID == user.ID  && t.MallID == Identity.MallID && t.Status == Status.Normal);
                    if (douyinUserSNSInfo != null)
                    {
                        ViewBag.DouyinUserSNSInfo = douyinUserSNSInfo;
                    }
                    else
                    {
                        // 是否是集团会员池统一配置
                        var mallInfo = await mallRepo.GetAsync(t => t.ID == Identity.MallID);
                        if (mallInfo != null && mallInfo.MemberPoolID != null)
                        {
                            var douyinMemberPoolConfig = await douyinMemberCardConfigRepo.GetAsync(x => x.UserBusinessID == mallInfo.MemberPoolID && x.Status == Status.Normal && x.IsOpen == true);
                            if (douyinMemberPoolConfig != null)
                            {
                                // 是集团统一配置
                                var memberPoolDouyinUserSNSInfo = await douyinUserSNSInfoRepo.GetAsync(t => t.UserID == user.ID  && t.AccountId == douyinMemberPoolConfig.AccountId && t.Status == Status.Normal);
                                ViewBag.DouyinUserSNSInfo = memberPoolDouyinUserSNSInfo;

                            }
                        }
                    }

                    //SNS用户信息(美团用户)
                    var userSnsInfoMeiTuan = await userSNSInfoRepo.GetListAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.MeiTuanByMT, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                    ViewBag.UserSnsInfoMeiTuan = userSnsInfoMeiTuan;

                    //SNS用户信息(点评用户)
                    var userSnsInfoDianPing = await userSNSInfoRepo.GetListAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.MeiTuanByDP, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                    ViewBag.UserSnsInfoDianPing = userSnsInfoDianPing;

                    //美团会员卡号
                    var meituanCardSNS = await mallCardSNSRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status != Status.Deleted && x.SNSType == SNSType.MeiTuanByMT);
                    ViewBag.MeituanCardSNS = meituanCardSNS;

                    //点评会员卡号
                    var dianpingCardSNS = await mallCardSNSRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == user.ID && x.Status != Status.Deleted && x.SNSType == SNSType.MeiTuanByDP);
                    ViewBag.DianpingCardSNS = dianpingCardSNS;

                    ViewBag.MeiTuanPointAuthHis = await meiTuanMemberPointAuthHisRepo.GetLatestByUserAsync(Identity.MallID, user.ID, SNSType.MeiTuanByMT);
                    ViewBag.DianPingPointAuthHis = await meiTuanMemberPointAuthHisRepo.GetLatestByUserAsync(Identity.MallID, user.ID, SNSType.MeiTuanByDP);

                    ////支付宝联名卡
                    //var mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == Identity.MallID && t.UserID == user.ID && t.SNSType == SNSType.AliPay && t.Status == Status.Normal);
                    //ViewBag.MallCardSNS = mallCardSNS;

                    var list = await changeMobileHistoryRepo.GetListAsync(g => projectconfigObj.IDList.Contains(g.MallID) && g.UserID == user.ID,
						sortExp: s => s.CreateTime, sortType: SortType.Descending);
					ViewBag.changeMobileHistorylist = list;

					var listchangeUserStatusHistory = await changeUserStatusHistoryRepo.GetListAsync(g => projectconfigObj.IDList.Contains(g.MallID) && g.TableKeyID == user.ID && g.UserUpdateStatusType == UserUpdateStatusType.User,
						sortExp: s => s.ID, sortType: SortType.Descending);
					ViewBag.changeUserStatusHistorylist = listchangeUserStatusHistory;

					//获取CMSUser信息
					//var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
					var cmsUser = Identity.CMSUser;
					ViewBag.CMSUser = cmsUser;

					try
					{
						var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Service.ContractModel.MallCardGetRequest() { MallID = Identity.MallID, UserID = user.ID, ISRealBonus = true });
						if (mallCardRes.Code == 1)
						{
							var hjProjectName = "";
							if (mallCardRes.Data.HjProjectID.HasValue) { 
								var hjMall = await mallRepo.GetAsync(x => x.ID == mallCardRes.Data.HjProjectID);
								hjProjectName = hjMall.Name;
                            }
                            MallCardViewModel mcModel = new MallCardViewModel()
							{
								CardNo = mallCardRes.Data.CardNo,
								RefID = mallCardRes.Data.RefID,
								CardTitle = mallCardRes.Data.CardTitle,
								Bonus = Math.Round(mallCardRes.Data.Bonus, 3, MidpointRounding.AwayFromZero),
								CreateTime = mallCardRes.Data.CreateTime,
                                HjProjectName = hjProjectName,
                                HjProjectTime = mallCardRes.Data.HjProjectTime
                            };

							ViewBag.MallCardViewModel = mcModel;
						}

						var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new Service.ContractModel.BonusHistoryCModelRequest() { MallID = Identity.MallID, UserID = user.ID, PageIndex = 1, PageSize = 20 });
						if (bonusRes.Code == 1)
						{
							if (bonusRes.Data != null && bonusRes.Data.BonusHistoryList != null && bonusRes.Data.BonusHistoryList.Count > 0)
							{
								List<BonusHistoryViewModel> bhList = new List<BonusHistoryViewModel>();
								if (cmsUser != null
									&& cmsUser.ID > 0
									&& cmsUser.DataPermission != null
									&& cmsUser.DataPermission.DataControlList?.Count > 0
									&& cmsUser.DataPermission.DataControlList.Contains(102)
									&& cmsUser.DataPermission.IsDataControl
									&& cmsUser.DataPermission.IsControlQuery
									&& cmsUser.DataPermission.DataControlByMonth.HasValue)
								{
									DateTime curTime = DateTime.Now;
									var bonusStartTime = curTime.Date.AddMonths(-cmsUser.DataPermission.DataControlByMonth.Value);
									var bonusList = bonusRes.Data.BonusHistoryList.Where(t => t.BonusTime >= bonusStartTime).ToList();
									if (bonusList?.Count > 0)
									{
										bonusList.ForEach(t => bhList.Add(new BonusHistoryViewModel()
										{
											BonusTime = t.BonusTime.HasValue ? t.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
											Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero),
											Desc = t.Desc,
											BonusType = t.BonusType,
											MallName = t.MallName
										}));
									}
								}
								else
								{
									bonusRes.Data.BonusHistoryList.ForEach(t => bhList.Add(new BonusHistoryViewModel()
									{
										BonusTime = t.BonusTime.HasValue ? t.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
										Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero),
										Desc = t.Desc,
										BonusType = t.BonusType,
										MallName = t.MallName
									}));
								}

								ViewBag.BonusHistoryList = bhList;
							}
						}

						#region 查询BI用户标签
						var url = System.Configuration.ConfigurationManager.AppSettings["BIApi"];
						string requesturl = "Query/GetUserTags";
						string postUrl = url + requesturl;
						string postparam = "mallid=" + Identity.MallID + "&uid=" + user.ID;

						string result = ClientUser.Util.Common.GetReponseByURL(postUrl, postparam, contentType: "application/json");
						if (!string.IsNullOrEmpty(result))
						{
							JObject jodetail = JObject.Parse(result);
							if (!string.IsNullOrEmpty(jodetail["status"].ToString()))
							{
								if (jodetail["status"].ToString() == "1" && !string.IsNullOrEmpty(jodetail["tags"].ToString()) && jodetail["tags"].ToString() != "[]")//成功
								{
									var biTagList = JsonConvert.DeserializeObject<List<BITagViewModel>>(jodetail["tags"].ToString());
									ViewBag.BITagList = biTagList;
								}
							}
						}

						#endregion

						#region 查询客户经理信息
						var cmmRes = await Mc.CMX.Service.Client.APIClient.GetInstance.CMChangeRecordList(new CMX.Service.ContractModel.DTO.API.V1.CM.Param.CMChangeRecordRequest()
						{
							MallID = Identity.MallID,
							UserID = user.ID
						});

						if (cmmRes.Code == CMX.Service.Code.APICode.Success)
						{
							if (cmmRes.Data != null)
							{
								CMManagerViewModel cmmanager = new CMManagerViewModel();
								cmmanager.CmsUserID = cmmRes.Data.CmsUserID;
								cmmanager.CmsUserName = cmmRes.Data.CmsUserName;
								cmmanager.RealName = cmmRes.Data.RealName;
								if (cmmRes.Data.cmChangeRecordList?.Count > 0)
								{
									cmmanager.CMChangeRecordList = ModelConverter.ConvertObject<List<CMX.Service.ContractModel.DTO.API.V1.CM.Model.ChangeRecordModel>, List<CMChangeRecordModel>>(cmmRes.Data.cmChangeRecordList);
								}
								ViewBag.CMManager = cmmanager;
							}
						}
						#endregion
					}
					catch (Exception ex)
					{

					}

					#region 获取用户过期积分
					try
					{
						var expiredBounsRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new Service.ContractModel.UserExpiredBounsRequest()
						{
							MallID = Identity.MallID,
							UserID = user.ID
						});

						if (expiredBounsRes.Code == 1)
						{
							if (expiredBounsRes.Data != null)
							{
								UserExpiredBounsViewModel userExpiredBouns = new UserExpiredBounsViewModel();
								userExpiredBouns.ClearTime = expiredBounsRes.Data.ClearTime;
								userExpiredBouns.RealClearTime = expiredBounsRes.Data.RealClearTime;
								userExpiredBouns.Bonus = expiredBounsRes.Data.Bonus;
								if (expiredBounsRes.Data.ExpiredBounsDetails?.Count > 0)
								{
									userExpiredBouns.ExpiredBounsDetails = new List<ExpiredBounsDetail>();
									expiredBounsRes.Data.ExpiredBounsDetails.ForEach(t => userExpiredBouns.ExpiredBounsDetails.Add(new ExpiredBounsDetail()
									{
										ClearTime = t.ClearTime,
										Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero)
									}));
								}

								ViewBag.UserExpiredBouns = userExpiredBouns;
							}
						}
					}
					catch (Exception ex)
					{

					}
					#endregion

					#region 获取会员升级进度
					try
					{
						var mallCardUpCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new Service.ContractModel.GradeMarginConditionModelRequest()
						{
							MallID = Identity.MallID,
							UserID = user.ID
						});

						if (mallCardUpCondition.Code == 1)
						{
							if (mallCardUpCondition.Data != null && mallCardUpCondition.Data.GradeConditionList != null && mallCardUpCondition.Data.GradeConditionList.Count > 0)
							{
								var mallCardUpConditionTitle = string.Empty;
								// List<ApiCModel.GradeConditionCModel> conditionList = new List<ApiCModel.GradeConditionCModel>();
								foreach (var item in mallCardUpCondition.Data.GradeConditionList)
								{
									if (!string.IsNullOrEmpty(mallCardUpConditionTitle))
									{
										mallCardUpConditionTitle += "或者";
									}
									//var conditionTitle = string.Empty;
									switch (item.UpGradeTimeCondition)
									{
										case UpGradeTimeCondition.AllTime:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "累计再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "累计再消费";
											}
											break;
										case UpGradeTimeCondition.CurrentDay:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "今日再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "今日再消费";
											}
											break;
										case UpGradeTimeCondition.CurrentMonth:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "本月再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "本月再消费";
											}
											break;
										case UpGradeTimeCondition.CurrentTotalYear:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "自升级之日起" + item.GradeYearCondition.GetDesc() + "内再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "自升级之日起" + item.GradeYearCondition.GetDesc() + "内再消费";
											}
											break;
										case UpGradeTimeCondition.FiscalYear:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "本财年再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "本财年再消费";
											}
											break;
										case UpGradeTimeCondition.ForThreeMonth:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "连续三个月再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "连续三个月再消费";
											}
											break;
                                        case UpGradeTimeCondition.RecentlyOne180Days:
                                            if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                mallCardUpConditionTitle += "最近180天再获得";
                                            }
                                            else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                mallCardUpConditionTitle += "最近180天再消费";
                                            }
                                            break;
                                        case UpGradeTimeCondition.RecentlyOneNinetyDays:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "最近90天再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "最近90天再消费";
											}
											break;
										case UpGradeTimeCondition.RecentlyOneThirtyDays:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "最近30天再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "最近30天再消费";
											}
											break;
										case UpGradeTimeCondition.RecentlyOneYear:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "最近一年再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "最近一年再消费";
											}
											break;
										case UpGradeTimeCondition.TotalYear:
											if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
											{
												mallCardUpConditionTitle += "办卡之日起" + item.GradeYearCondition.GetDesc() + "内再获得";
											}
											else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
											{
												mallCardUpConditionTitle += "办卡之日起" + item.GradeYearCondition.GetDesc() + "内再消费";
											}
											break;
									}

									//ApiCModel.GradeConditionCModel condition = new ApiCModel.GradeConditionCModel();
									if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
									{
										mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>积分值，";
									}
									else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
									{
										mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>元，";
									}
									else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
									{
										mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>消费积分，";
									}
									//condition.ConditionValue = item.ConditionValue;
									//condition.ConditionTitle = conditionTitle;
									//condition.ProgressRate = item.ProgressRate;
									//conditionList.Add(condition);
								}
								if (!string.IsNullOrEmpty(mallCardUpConditionTitle))
								{
									mallCardUpConditionTitle += "升级为" + "<span style='color:red;'>" + mallCardUpCondition.Data.MemberCardName + "</span>";
								}
								ViewBag.MallCardUpConditionTitle = mallCardUpConditionTitle;
								//result.Data.NextMemberCardName = list.MemberCardName;
								//result.Data.GradeConditionList = conditionList;
							}
						}
					}
					catch (Exception ex)
					{

					}
					#endregion
					#region 获取会员降级预计算记录
					try
					{
						var mallCardDeCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardPreDeConditionAsync(new Service.ContractModel.GetMallCardPreDeConditionRequest()
						{
							MallID = Identity.MallID,
							UserID = user.ID
						});
						if (mallCardDeCondition.Code == 1 && mallCardDeCondition.Data != null && mallCardDeCondition.Data.MallCardPreDeDetailList?.Count > 0)
						{
							var mallCardDeConditionTitle = string.Empty;
							var mallcardDeDetail = mallCardDeCondition.Data.MallCardPreDeDetailList[0];
							switch (mallcardDeDetail.DeGradeTimeCondition)
							{
								case DeGradeTimeCondition.CurrentTotalYear:
									mallCardDeConditionTitle += "自升级之日起" + mallcardDeDetail.GradeTimeYearCondition.GetDesc();
									break;
								case DeGradeTimeCondition.FiscalYear:
									mallCardDeConditionTitle += "本财年";
									break;
								case DeGradeTimeCondition.RecentlyOneYear:
									mallCardDeConditionTitle += "最近一年";
									break;
							};

							switch (mallcardDeDetail.DeGradeCondition)
							{
								case DeGradeCondition.BonusLess:
									mallCardDeConditionTitle += "累计获得<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>积分值";
									break;
								case DeGradeCondition.MoneyLess:
									mallCardDeConditionTitle += "累计消费<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>元";
									break;
								case DeGradeCondition.ConsumeTimeLess:
									mallCardDeConditionTitle += "累计消费<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>次";
									break;
								case DeGradeCondition.ConsumeBonusLess:
									mallCardDeConditionTitle += "累计获得<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>消费积分";
									break;
							};

							if (mallcardDeDetail.IsDe)
							{
								mallCardDeConditionTitle += "，保留当前等级，否则降级为" + "<span style='color:red;'>" + mallcardDeDetail.TitleAfter + "</span>";
							}
							else
							{
								mallCardDeConditionTitle += "，保留当前等级";
							}

							ViewBag.MallCardDeConditionTitle = mallCardDeConditionTitle;
						}
					}
					catch (Exception ex)
					{

					}
					#endregion
					#region 获取会员等级变更记录
					try
					{
						var gradeResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new Service.ContractModel.GetGradeRecordRequest()
						{
							MallID = Identity.MallID,
							UserID = user.ID
						});
						if (gradeResponse.Code == 1 && gradeResponse.Data?.Count > 0)
						{
							ViewBag.GradeRecordList = ModelConverter.ConvertObject<List<Service.ContractModel.GradeRecordCModel>, List<GradeRecord>>(gradeResponse.Data);
						}

						var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Status.Normal);
						ViewBag.memcardconfiglist = memcardconfiglist;
					}
					catch (Exception ex)
					{

					}
					#endregion


					var mall = await mallRepo.GetAsync(x => x.ID == user.MallID);
					if (mall != null)
					{
						ViewBag.UserGroupID = mall.GroupID;
					}

                }
				//}
				var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == Identity.MallID && x.IsDel == false);
				ViewBag.membertaglist = membertaglist;

				var regionList = await regionRepo.GetListAsync(x => x.Status == 1);
				if (regionList?.Count > 0)
				{
					ViewBag.ProvinceList = regionList.Where(x => x.Depth == 1 && x.Status == 1).ToList();
					ViewBag.RegionList = regionList;
				}
				//ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1&&x.Status==1);
				var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == Identity.MallID);
				ViewBag.mallCardSetting = mallCardSetting;

				ViewBag.user = user;
				var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
				ViewBag.mallcardfieldssettinglist = mallcardfieldssettinglist;

				ViewBag.mccList = await memberCardConfigRepo.GetList(Identity.MallID);


				List<string> cardSettingNames = new List<string>();
				if (mallCardSetting != null && mallCardSetting.RequiredFieldsList != null && mallCardSetting.RequiredFieldsList.Count > 0)
				{
					cardSettingNames.AddRange(mallCardSetting.RequiredFieldsList.Select(o => o.Name));
				}
				if (mallCardSetting != null && mallCardSetting.ProfileFieldsList != null && mallCardSetting.ProfileFieldsList.Count > 0)
				{
					cardSettingNames.AddRange(mallCardSetting.ProfileFieldsList.Select(o => o.Name));
				}
				if (mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
				{
					var noMallCardSettings = mallcardfieldssettinglist.Where(o => !cardSettingNames.Contains(o.Name)).OrderBy(o => o.Sort).ToList();
					if (noMallCardSettings?.Count > 0)
					{
						foreach (var item in noMallCardSettings)
						{
							if (item.Type == 0)
								item.Type = MallCardFieldsType.Text;
						}
					}

					ViewBag.noMallCardSettings = noMallCardSettings;
				}

			}
			//var list = await changeMobileHistoryRepo.GetList(mc.MallID, userid.Value, 1, 100000000);

			return View();
		}

		[HttpPost]
		public async Task<JsonResult> GetBonusHistoryListByUser(long mallid, long uid, int pageIndex, int pageSize)
		{
			List<BonusHistoryViewModel> bhList = new List<BonusHistoryViewModel>();
			var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new Service.ContractModel.BonusHistoryCModelRequest() { MallID = Identity.MallID, UserID = uid, PageIndex = pageIndex, PageSize = pageSize });
			if (bonusRes.Code == 1)
			{
				if (bonusRes.Data != null && bonusRes.Data.BonusHistoryList != null && bonusRes.Data.BonusHistoryList.Count > 0)
				{
					bonusRes.Data.BonusHistoryList.ForEach(t => bhList.Add(new BonusHistoryViewModel()
					{
						BonusTime = t.BonusTime.HasValue ? t.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
						Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero),
						Desc = t.Desc,
						BonusType = t.BonusType,
						MallName = t.MallName
					}));
				}
			}
			return Json(new { success = true, data = bhList });
		}

		#region 注释
		/// <summary>
		/// 保存会员编辑
		/// </summary>
		/// <param name="postData"></param>
		/// <returns></returns>
		//[HttpPost]
		//[CheckPermission(PermissionList.MallMemberEdit)]
		//public async Task<JsonResult> PostMallMemberEdit(long ID, long mallID, string Mobile, long? UID,
		//    string UserName, string IDNum, string Address, string Business, int? Age, string Email, string Wechat,
		//    string Reference, string InviteCode, string ThirdCardNo, string CarNO, string Remark1, string Remark2, string Remark3,
		//    GenderType? Gender, Education? Education, Marital? Marital, HasChildren? HasChildren, Income? Income, Conveyance? Conveyance, bool? IsPostal,
		//    DateTime? Birthday, int? ChildrenCount, string Province, string City, string Districts, long? ProvinceID, long? CityID, long? DistrictsID,
		//    List<Hobby> HobbyList, List<FocusInfo> FocusInfoList, List<AcceptInfoType> AcceptInfoTypeList, List<ShoppingInterest> ShoppingInterestList, List<ActiveInterest> ActiveInterestList)
		//{
		//    Service.ContractModel.MallCardPostRequestV2 request = new Service.ContractModel.MallCardPostRequestV2();
		//    request.MallCardPostCModel = new Service.ContractModel.MallCardPostCModel();

		//    UserInfo cmodel = new UserInfo();
		//    //用户信息
		//    request.MallCardPostCModel.ID = ID;
		//    request.MallCardPostCModel.MallID = mallID;
		//    request.MallCardPostCModel.Mobile = Mobile;
		//    if (UID.HasValue)
		//    {
		//        request.MallCardPostCModel.UID = UID.Value;
		//        cmodel.UID = UID.Value;
		//    }
		//    //用户字段
		//    //cmodel.MallID = mallID;
		//    cmodel.UserName = UserName;
		//    cmodel.IDNum = IDNum;
		//    cmodel.Address = Address;
		//    cmodel.Business = Business;
		//    if (Age.HasValue)
		//    {
		//        cmodel.Age = Age.Value;
		//    }
		//    cmodel.Email = Email;
		//    cmodel.Wechat = Wechat;
		//    cmodel.Reference = Reference;
		//    cmodel.InviteCode = InviteCode;
		//    cmodel.ThirdCardNo = ThirdCardNo;
		//    cmodel.CarNO = CarNO;
		//    cmodel.Remark1 = Remark1;
		//    cmodel.Remark2 = Remark2;
		//    cmodel.Remark3 = Remark3;
		//    cmodel.Gender = Gender.HasValue ? Gender.Value : GenderType.Unknown;
		//    if (Education.HasValue)
		//        cmodel.Education = Education.Value;
		//    if (Marital.HasValue)
		//        cmodel.Marital = Marital.Value;
		//    if (HasChildren.HasValue)
		//        cmodel.HasChildren = HasChildren.Value;
		//    if (Income.HasValue)
		//        cmodel.Income = Income.Value;
		//    if (Conveyance.HasValue)
		//        cmodel.Conveyance = Conveyance.Value;
		//    //if (IsPostal.HasValue)
		//    //    cmodel.IsPostal = IsPostal.Value;
		//    if (Birthday.HasValue)
		//        cmodel.Birthday = Birthday.Value;
		//    if (ChildrenCount.HasValue)
		//    {
		//        cmodel.ChildrenCount = ChildrenCount.Value;
		//    }
		//    cmodel.HobbyList = HobbyList;
		//    cmodel.FocusInfoList = FocusInfoList;
		//    cmodel.AcceptInfoTypeList = AcceptInfoTypeList;
		//    cmodel.ShoppingInterestList = ShoppingInterestList;
		//    cmodel.ActiveInterestList = ActiveInterestList;

		//    cmodel.Province = Province;
		//    cmodel.City = City;
		//    cmodel.Districts = Districts;
		//    if (ProvinceID.HasValue)
		//        cmodel.ProvinceID = ProvinceID.Value;
		//    if (ProvinceID.HasValue)
		//        cmodel.CityID = CityID.Value;
		//    if (ProvinceID.HasValue)
		//        cmodel.DistrictsID = DistrictsID.Value;

		//    string jsonStr = JsonConvert.SerializeObject(cmodel);

		//    JObject jo = JObject.Parse(jsonStr);
		//    if (cmodel.HobbyList != null && cmodel.HobbyList.Count > 0)
		//    {
		//        jo["HobbyList"] = string.Join(",", cmodel.HobbyList.Select(t => (int)t).ToList());
		//    }
		//    if (cmodel.FocusInfoList != null && cmodel.FocusInfoList.Count > 0)
		//    {
		//        jo["FocusInfoList"] = string.Join(",", cmodel.FocusInfoList.Select(t => (int)t).ToList());
		//    }
		//    if (cmodel.AcceptInfoTypeList != null && cmodel.AcceptInfoTypeList.Count > 0)
		//    {
		//        jo["AcceptInfoTypeList"] = string.Join(",", cmodel.AcceptInfoTypeList.Select(t => (int)t).ToList());
		//    }
		//    if (cmodel.ShoppingInterestList != null && cmodel.ShoppingInterestList.Count > 0)
		//    {
		//        jo["ShoppingInterestList"] = string.Join(",", cmodel.ShoppingInterestList.Select(t => (int)t).ToList());
		//    }
		//    if (cmodel.ActiveInterestList != null && cmodel.ActiveInterestList.Count > 0)
		//    {
		//        jo["ActiveInterestList"] = string.Join(",", cmodel.ActiveInterestList.Select(t => (int)t).ToList());
		//    }
		//    jo["IsPostal"] = IsPostal.HasValue && IsPostal.Value == true ? "1" : "0";

		//    request.UserInfo = jo.ToString();
		//    try
		//    {
		//        var res = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(request);

		//        if (res.Code == 1)
		//        {
		//            object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(request.UserInfo);
		//            await operationLogRepo.AddLog(mallID, Identity.CMSUser.ID, Identity.CMSUser.Name, "MallCard", 2, "", newomcc);
		//            return Json(new { success = true, err = "" });
		//        }
		//        else
		//        {
		//            return Json(new { success = false, err = res.Message });
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        return Json(new { success = false, err = ex.Message });
		//    }
		//}
		#endregion

		/// <summary>
		/// 保存会员编辑
		/// </summary>
		/// <param name="postData"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<JsonResult> PostMallMemberEdit(long id, long mallid, long uid, string mobile, string postdata)
		{
			if (!string.IsNullOrEmpty(postdata))
			{
				try
				{
					//var vm = JsonConvert.DeserializeObject<UserInfoViewModel>(postdata, settings);
					//if (vm != null)
					//{
					Service.ContractModel.MallCardPostRequestV2 request = new Service.ContractModel.MallCardPostRequestV2();
					request.MallCardPostCModel = new Service.ContractModel.MallCardPostCModel();

					#region
					//UserInfo cmodel = new UserInfo();
					////用户信息
					//request.MallCardPostCModel.ID = vm.ID;
					//request.MallCardPostCModel.MallID = vm.MallID;
					//request.MallCardPostCModel.Mobile = vm.Mobile;
					//if (vm.UID != 0)
					//{
					//    request.MallCardPostCModel.UID = vm.UID;
					//    cmodel.UID = vm.UID;
					//}
					////用户字段
					//cmodel.UserName = vm.UserName;
					//cmodel.IDNum = vm.IDNum;
					//cmodel.Address = vm.Address;
					//cmodel.Business = vm.Business;
					//if (vm.Age.HasValue)
					//{
					//    cmodel.Age = vm.Age.Value;
					//}
					//cmodel.Email = vm.Email;
					//cmodel.Wechat = vm.Wechat;
					//cmodel.Reference = vm.Reference;
					//cmodel.InviteCode = vm.InviteCode;
					//cmodel.ThirdCardNo = vm.ThirdCardNo;
					//cmodel.CarNO = vm.CarNO;
					//cmodel.Remark1 = vm.Remark1;
					//cmodel.Remark2 = vm.Remark2;
					//cmodel.Remark3 = vm.Remark3;
					//cmodel.Remark4 = vm.Remark4;
					//cmodel.Remark5 = vm.Remark5;
					//cmodel.Remark6 = vm.Remark6;
					//cmodel.Remark7 = vm.Remark7;
					//cmodel.Remark8 = vm.Remark8;
					//cmodel.Remark9 = vm.Remark9;
					//cmodel.Remark10 = vm.Remark10;
					//cmodel.Remark11 = vm.Remark11;
					//cmodel.Remark12 = vm.Remark12;
					//cmodel.Remark13 = vm.Remark13;
					//cmodel.Remark14 = vm.Remark14;
					//cmodel.Remark15 = vm.Remark15;
					//cmodel.Remark16 = vm.Remark16;
					//cmodel.Remark17 = vm.Remark17;
					//cmodel.Remark18 = vm.Remark18;
					//cmodel.Remark19 = vm.Remark19;
					//cmodel.Remark20 = vm.Remark20;
					//cmodel.Gender = vm.Gender.HasValue ? (GenderType)vm.Gender.Value : GenderType.Unknown;
					//if (vm.Education.HasValue)
					//    cmodel.Education = (Education)vm.Education.Value;
					//if (vm.Marital.HasValue)
					//    cmodel.Marital = (Marital)vm.Marital.Value;
					//if (vm.HasChildren.HasValue)
					//    cmodel.HasChildren = (HasChildren)vm.HasChildren.Value;
					//if (vm.Income.HasValue)
					//    cmodel.Income = (Income)vm.Income.Value;
					//if (vm.Conveyance.HasValue)
					//    cmodel.Conveyance = (Conveyance)vm.Conveyance.Value;
					//if (vm.Birthday.HasValue)
					//    cmodel.Birthday = vm.Birthday.Value;
					//if (vm.ChildrenCount.HasValue)
					//{
					//    cmodel.ChildrenCount = vm.ChildrenCount.Value;
					//}
					//cmodel.HobbyList = vm.HobbyList.Select(x => (Hobby)x).ToList();
					//cmodel.FocusInfoList = vm.FocusInfoList.Select(x => (FocusInfo)x).ToList();
					//cmodel.AcceptInfoTypeList = vm.AcceptInfoTypeList.Select(x => (AcceptInfoType)x).ToList();
					//cmodel.ShoppingInterestList = vm.ShoppingInterestList.Select(x => (ShoppingInterest)x).ToList();
					//cmodel.ActiveInterestList = vm.ActiveInterestList.Select(x => (ActiveInterest)x).ToList();

					//cmodel.ProvincialAreas = vm.ProvincialAreas;
					////cmodel.Province = vm.Province;
					////cmodel.City = vm.City;
					////cmodel.Districts = vm.Districts;
					////if (vm.ProvinceID.HasValue)
					////    cmodel.ProvinceID = vm.ProvinceID.Value;
					////if (vm.ProvinceID.HasValue)
					////    cmodel.CityID = vm.CityID.Value;
					////if (vm.ProvinceID.HasValue)
					////    cmodel.DistrictsID = vm.DistrictsID.Value;

					//string jsonStr = JsonConvert.SerializeObject(cmodel);

					//JObject jo = JObject.Parse(jsonStr);
					//if (cmodel.HobbyList != null && cmodel.HobbyList.Count > 0)
					//{
					//    jo["HobbyList"] = string.Join(",", cmodel.HobbyList.Select(t => (int)t).ToList());
					//}
					//if (cmodel.FocusInfoList != null && cmodel.FocusInfoList.Count > 0)
					//{
					//    jo["FocusInfoList"] = string.Join(",", cmodel.FocusInfoList.Select(t => (int)t).ToList());
					//}
					//if (cmodel.AcceptInfoTypeList != null && cmodel.AcceptInfoTypeList.Count > 0)
					//{
					//    jo["AcceptInfoTypeList"] = string.Join(",", cmodel.AcceptInfoTypeList.Select(t => (int)t).ToList());
					//}
					//if (cmodel.ShoppingInterestList != null && cmodel.ShoppingInterestList.Count > 0)
					//{
					//    jo["ShoppingInterestList"] = string.Join(",", cmodel.ShoppingInterestList.Select(t => (int)t).ToList());
					//}
					//if (cmodel.ActiveInterestList != null && cmodel.ActiveInterestList.Count > 0)
					//{
					//    jo["ActiveInterestList"] = string.Join(",", cmodel.ActiveInterestList.Select(t => (int)t).ToList());
					//}
					//if (vm.IsPostal.HasValue)
					//{
					//    jo["IsPostal"] = vm.IsPostal.Value == true ? "1" : "0";
					//}
					//else
					//    jo["IsPostal"] = "";

					//request.UserInfo = jo.ToString();
					#endregion

					request.MallCardPostCModel.ID = id;
					request.MallCardPostCModel.MallID = mallid;
					request.MallCardPostCModel.Mobile = mobile;
					request.MallCardPostCModel.UID = uid;
					request.UserInfo = postdata;
					request.MallCardPostCModel.DataSource = DataSource.ManagementBackstage;
					request.MallCardPostCModel.UpdatorID = Identity.CMSUser.ID;
					request.MallCardPostCModel.Updator = Identity.CMSUser.Name;
					request.ModifySource = 1;
					if (id == 0)
					{
						request.MallCardPostCModel.BusinessSourceID = 201;
					}
					try
					{
						var res = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(request);

						if (res.Code == 1)
						{
							object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(request.UserInfo);
							await operationLogRepo.AddLog(mallid, Identity.CMSUser.ID, Identity.CMSUser.Name, "MallCard", 2, "", newomcc);
							return Json(new { success = true, err = "" });
						}
						else
						{
							return Json(new { success = false, err = res.Message });
						}
					}
					catch (Exception ex)
					{
						return Json(new { success = false, err = ex.Message });
					}
					// }
					//else
					//{
					//    return Json(new { success = false, err = "数据错误！" });
					//}
				}
				catch (Exception ex)
				{
					return Json(new { success = false, err = "数据错误！" });
				}
			}
			else
			{
				return Json(new { success = false, err = "数据错误！" });
			}
		}

		/// <summary>
		/// 会员详细
		/// </summary>
		/// <param name="id"></param>
		/// <param name="userid"></param>
		/// <param name="cardno"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MallMemberDetail, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<ActionResult> MallMemberDetail(long? id, long? userid, long mallID, string cardno = "")
		{
			var mc = new Entity.MallCard();
			mc.MallID = mallID;
			if (id.HasValue)
			{
				mc = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == id.Value); //冻结也可以修改会员
			}
			else if (userid.HasValue)
			{
				mc = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userid.Value); //冻结也可以修改会员
			}
			else if (!string.IsNullOrEmpty(cardno))
			{
				mc = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.CardNo == cardno); //冻结也可以修改会员
			}

			if (mc != null)
			{
				var userinfo = await userInfoRepo.GetAsync(x => x.UID == mc.UID);
				if (userinfo != null)
				{
					if (userinfo.Birthday.HasValue)
					{
						//生日填写过的以生日为准计算年龄
						var nowNum = 0;
						var birNum = 0;
						if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
							int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
						{
							userinfo.Age = (nowNum - birNum) / 10000;
						}
					}
					//出生年份有值的以出生年份为准计算年龄
					if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
					{
						var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
						userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
					}
				}
				ViewBag.userinfo = userinfo;

				var listchangeUserStatusHistory = await changeUserStatusHistoryRepo.GetListAsync(g => g.MallID == mallID && g.TableKeyID == mc.ID && g.UserUpdateStatusType == UserUpdateStatusType.MallCard,
					sortExp: s => s.CreateTime, sortType: SortType.Descending);

				ViewBag.changeUserStatusHistorylist = listchangeUserStatusHistory;
			}

			//获取CMSUser信息
			//var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
			var cmsUser = Identity.CMSUser;
			ViewBag.CMSUser = cmsUser;

			var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == mallID && x.IsDel == false);
			var regionList = await regionRepo.GetListAsync(x => x.Status == 1);
			if (regionList?.Count > 0)
			{
				ViewBag.ProvinceList = regionList.Where(x => x.Depth == 1 && x.Status == 1).ToList();
				ViewBag.RegionList = regionList;
			}
			//ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1&&x.Status==1);
			ViewBag.mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
			ViewBag.mallCard = mc;
			ViewBag.mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
			ViewBag.membertaglist = membertaglist;
			ViewBag.mccList = await memberCardConfigRepo.GetList(mallID);

			try
			{
				var gradeCommentRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeCommentConfigAsync(new Service.ContractModel.GetGradeCommentConfigRequest()
				{
					MallID = mallID
				});

				if (gradeCommentRes.Code == CodeEnum.Success.GetValue() && gradeCommentRes.Data != null && gradeCommentRes.Data.IsOpenGradeComment)
				{
					ViewBag.GradeCommentList = gradeCommentRes.Data.GradeCommentList;
				}
			}
			catch
			{
			}
			return View();
		}

		/// <summary>
		/// 修改会员状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<JsonResult> ChangeEnabledStatus_Member(int ID, long mallID, string remark)
		{
			var mallCard = await mallCardRepo.GetAsync(x => x.ID == ID && x.MallID == mallID);
			DateTime curentTime = DateTime.Now;
			if (mallCard == null)
			{
				return Json(new { success = false, err = "操作的线上会员不存在" });
			}

			var mall = await mallRepo.GetAsync(g => g.ID == mallCard.MallID && g.Status == Status.Normal);
			if (mall == null)
			{
				return Json(new { success = false, err = CodeEnum.MallNotExistOrNormal.GetDesc() });
			}

			var objyz = await mallCardRepo.GetAsync(x => x.MallID == mallCard.MallID && x.Mobile == mallCard.Mobile && x.IsBindUser == true && x.Status == Status.Normal);
			if (objyz != null)
			{
				return Json(new { success = false, err = "已存在相同手机号码的会员" });
			}

			//通知线下
			var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
			var crmType = await userContext.CRMType(mallCard.MallID);
			mallCard.Status = Status.Normal;
			mallCard.UpdateTime = curentTime;
			mallCard.UpdatorID = Identity.CMSUser.ID;
			mallCard.Updator = Identity.CMSUser.Name;
			var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", remark, null, null, status: Status.Normal, false);
			if (response.DStatus != 1)
			{
				return Json(new { success = false, err = response.Message });
			}

			//解冻会员的同时解冻用户
			var user= await userRepo.FindOneAndUpdateAsync(x => x.ID == mallCard.UID && x.Status == Status.Freezed, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

			if (user != null)
			{
				//成功解冻一条历史冻结的用户时，添加一条解冻用户记录
				ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
				{
					CreateTime = DateTime.Now,
					Remark = remark,
					MallID = mallID,
					Updator = Identity.CMSUser.Name,
					UpdatorID = Identity.CMSUser.ID,
					UpdateStatus = Status.Normal,
					TableKeyID = user.ID,
					UserUpdateStatusType = UserUpdateStatusType.User
				};
				await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);
			}

            //CRMSaas3.0有修改会员状态发布订阅
            if (crmType != 6)
			{
				List<MallCard> mallCardList = new List<MallCard>();
				//会员池
				var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
				if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
				{
					mallCardList.Add(mallCard);
				}
				else
				{
					//查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的冻结状态下的会员卡集合
					mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Freezed, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
				}
				foreach (MallCard mallCardItem in mallCardList)
				{
					await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

					await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
					{
						Remark = remark,
						TableKeyID = mallCardItem.ID,
						//MallCardID = mallCardItem.ID,
						MallID = mallCardItem.MallID,
						CreateTime = curentTime,
						UpdateStatus = Status.Normal,
						Updator = Identity.CMSUser.Name,
						UpdatorID = Identity.CMSUser.ID,
						UserUpdateStatusType = UserUpdateStatusType.MallCard,
						//UserID = mallCardItem.UID,
						Desc = ""
					});

					#region 会员冻结解冻发布订阅
					try
					{
						Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
						{
							MallID = mallCardItem.MallID,
							UserID = mallCardItem.UID,
							Mobile = mallCardItem.Mobile,
							CardNo = mallCardItem.CardNo,
							RefID = mallCardItem.RefID,
							UpdateStatus = Status.Normal,
							UpdatorID = Identity.CMSUser.ID,
							Updator = Identity.CMSUser.Name,
							CreateTime = curentTime,
							Remark = remark
						};
						MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
					}
					catch
					{ }

					#endregion
				}
			}

			//推送口碑
			Service.ContractModel.MallCardNotifyRequest request = new Service.ContractModel.MallCardNotifyRequest
			{
				MallID = mallCard.MallID,
				UserID = mallCard.UID,
				Act = 1
			};
			try
			{
				await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request);
			}
			catch { }

			return Json(new { success = true });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
		[HenLongThirdCrm]
		public async Task<JsonResult> ChangeDisabledStatus_Member(int ID, long mallID, string remark)
		{
			DateTime curentTime = DateTime.Now;
			var mallCard = await mallCardRepo.GetAsync(x => x.ID == ID && x.MallID == mallID);
			if (mallCard == null)
			{
				return Json(new { success = false, err = "操作的线上会员不存在" });
			}

			var mall = await mallRepo.GetAsync(g => g.ID == mallCard.MallID && g.Status == Status.Normal);
			if (mall == null)
			{
				return Json(new { success = false, err = CodeEnum.MallNotExistOrNormal.GetDesc() });
			}
			// 通知线下
			var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
			var crmType = await userContext.CRMType(mallCard.MallID);
			mallCard.Status = Status.Freezed;
			mallCard.UpdateTime = curentTime;
			mallCard.UpdatorID = Identity.CMSUser.ID;
			mallCard.Updator = Identity.CMSUser.Name;
			var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", remark, null, null, status: Status.Freezed, false);
			if (response.DStatus != 1)
			{
				return Json(new { success = false, err = response.Message });
			}

			//CRMSaas3.0有修改会员状态发布订阅
			if (crmType != 6)
			{
				List<MallCard> mallCardList = new List<MallCard>();
				//会员池
				var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
				if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
				{
					mallCardList.Add(mallCard);
				}
				else
				{
					//查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的正常状态下的会员卡集合
					mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
				}

				foreach (MallCard mallCardItem in mallCardList)
				{
					await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCardItem.ID).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));
					await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
					{
						Remark = remark,
						TableKeyID = mallCardItem.ID,
						MallID = mallCardItem.MallID,
						CreateTime = curentTime,
						UpdateStatus = Status.Freezed,
						Updator = Identity.CMSUser.Name,
						UpdatorID = Identity.CMSUser.ID,
						UserUpdateStatusType = UserUpdateStatusType.MallCard,
						Desc = ""
					});

					#region 会员冻结解冻发布订阅
					try
					{
						Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
						{
							MallID = mallCardItem.MallID,
							UserID = mallCardItem.UID,
							Mobile = mallCardItem.Mobile,
							CardNo = mallCardItem.CardNo,
							RefID = mallCardItem.RefID,
							UpdateStatus = Status.Freezed,
							UpdatorID = Identity.CMSUser.ID,
							Updator = Identity.CMSUser.Name,
							CreateTime = curentTime,
							Remark = remark
						};
						MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
					}
					catch
					{ }

					#endregion
				}
			}

			if (mallCard.IsBindUser)
			{
                //B202408081686694 冻结会员时不对用户进行退登
                /*try
				{
					var user = await userRepo.GetAsync(t => t.ID == mallCard.UID);
					if (user != null)
					{
						Mc.ClientUser.Service.ContractModel.LoginOutRequest request = new Service.ContractModel.LoginOutRequest();
						request.Header.Token = user.Token;
						request.MallID = user.MallID;
						request.UserID = user.ID;
						var res = await ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(request);
					}
				}
				catch { }*/



                //推送口碑
                Service.ContractModel.MallCardNotifyRequest request1 = new Service.ContractModel.MallCardNotifyRequest
				{
					MallID = mallCard.MallID,
					UserID = mallCard.UID,
					Act = 3
				};
				try
				{
					await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request1);
				}
				catch { }
			}


			return Json(new { success = true });
		}

		[HttpPost]
		[CheckPermission(PermissionList.MallMemberList, PermissionList.CsTicketMallMember, PermissionList.MemberServiceDeskOp)]
		public async Task<JsonResult> CheckMemberMobileIsExist(long mallId, string mobile)
		{
			try
			{
				if (!string.IsNullOrEmpty(mobile))
				{
					var model = await mallCardRepo.GetAsync(t => t.MallID == mallId && t.Mobile == mobile && t.Status != Status.Deleted);
					if (model != null)
					{
						return Json(new { success = false, err = "该手机号已存在" });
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

		#region 客服台会员
		[CheckPermission(PermissionList.CsTicketMallMember)]
		[HenLongThirdCrm]
		public ActionResult CsTicketMallMember()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		[CheckPermission(PermissionList.CsTicketMallMember)]
		[HenLongThirdCrm]
		public async Task<ActionResult> CsTicketMallMemberView(long mallID, string cardNo, string mobile)
		{
			if (mallID <= 0)
			{
				mallID = Identity.MallID;
			}

			var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(mallID) && s.Status != Status.Deleted);
			if (projectconfigObj != null)
			{
				List<long> idlist = new List<long>();
				List<Status> statusList = new List<Status>() { Status.Normal, Status.Freezed };
				List<CsTicketMemberViewModel> mobileList = new List<CsTicketMemberViewModel>();
				List<CsTicketMemberViewModel> cardNoList = new List<CsTicketMemberViewModel>();
				if (!string.IsNullOrWhiteSpace(mobile))
				{
					var user = await userRepo.GetAsync(x => projectconfigObj.IDList.Contains(x.MallID) && x.Mobile == mobile && x.Status != Status.Deleted);
					if (user != null)
					{
						long cmsUserID = 0;
						var cmsUserName = string.Empty;
						var realName = string.Empty;
						var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && t.UID == user.ID && statusList.Contains(t.Status) && t.IsBindUser == true);
						try
						{
							var cmmRes = await Mc.CMX.Service.Client.APIClient.GetInstance.GetCMManager(new CMX.Service.ContractModel.DTO.API.V1.CM.Param.CMManagerRequest()
							{
								MallID = mallID,
								UserID = user.ID
							});
							if (cmmRes.Code == CMX.Service.Code.APICode.Success && cmmRes.Data != null)
							{
								cmsUserID = cmmRes.Data.CmsUserID;
								cmsUserName = cmmRes.Data.CmsUserName;
								realName = cmmRes.Data.RealName;
							}
						}
						catch (Exception ex)
						{

						}
						if (mallCardList != null && mallCardList.Count > 0)
						{
							idlist = mallCardList.Select(t => t.ID).ToList();
							foreach (var item in mallCardList)
							{
								mobileList.Add(new CsTicketMemberViewModel()
								{
									ID = item.ID,
									MallID = item.MallID,
									UID = item.UID,
									CardNo = item.CardNo,
									CardTypeID = item.CardTypeID,
									Mobile = item.Mobile,
									Bonus = Math.Round(item.Bonus, 3, MidpointRounding.AwayFromZero),
									ApplyTime = item.ApplyTime,
									CreateTime = item.CreateTime,
									CmsUserID = cmsUserID,
									CmsUserName = cmsUserName,
									RealName = realName
								});
							}
						}
						else
						{
							mobileList.Add(new CsTicketMemberViewModel()
							{
								UID = user.ID,
								MallID = mallID,
								ApplyTime = DateTime.MinValue,
								CreateTime = DateTime.MinValue
							});
						}
					}
				}

				if (!string.IsNullOrWhiteSpace(cardNo))
				{
					var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && t.CardNo == cardNo && statusList.Contains(t.Status) && t.IsBindUser == true);
					if (mallCardList != null && mallCardList.Count > 0 && idlist != null && idlist.Count > 0)
					{
						mallCardList = mallCardList.Where(t => !idlist.Contains(t.ID)).ToList();
					}
					if (mallCardList?.Count > 0)
					{
						foreach (var item in mallCardList)
						{
							long cmsUserID = 0;
							var cmsUserName = string.Empty;
							var realName = string.Empty;
							try
							{
								var cmmRes = await Mc.CMX.Service.Client.APIClient.GetInstance.GetCMManager(new CMX.Service.ContractModel.DTO.API.V1.CM.Param.CMManagerRequest()
								{
									MallID = item.MallID,
									UserID = item.UID
								});
								if (cmmRes.Code == CMX.Service.Code.APICode.Success && cmmRes.Data != null)
								{
									cmsUserID = cmmRes.Data.CmsUserID;
									cmsUserName = cmmRes.Data.CmsUserName;
									realName = cmmRes.Data.RealName;
								}
							}
							catch (Exception ex)
							{

							}

							cardNoList.Add(new CsTicketMemberViewModel()
							{
								ID = item.ID,
								MallID = item.MallID,
								UID = item.UID,
								CardNo = item.CardNo,
								CardTypeID = item.CardTypeID,
								Mobile = item.Mobile,
								Bonus = Math.Round(item.Bonus, 3, MidpointRounding.AwayFromZero),
								ApplyTime = item.ApplyTime,
								CreateTime = item.CreateTime,
								CmsUserID = cmsUserID,
								CmsUserName = cmsUserName,
								RealName = realName
							});
						}
					}
				}

				ViewBag.memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
				//ViewBag.List = list;
				ViewBag.MobileList = mobileList;
				ViewBag.CardNoList = cardNoList;
			}

			//List<long> idlist = new List<long>();
			//List<Status> statusList = new List<Status>() { Status.Normal, Status.Freezed };
			//var mobileList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && t.Mobile == mobile && statusList.Contains(t.Status) && t.IsBindUser == true);
			//if (mobileList != null && mobileList.Count > 0)
			//{
			//    idlist = mobileList.Select(t => t.ID).ToList();
			//}
			//var cardNoList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && t.CardNo == cardNo && statusList.Contains(t.Status) && t.IsBindUser == true);
			//if (cardNoList != null && cardNoList.Count > 0 && idlist != null && idlist.Count > 0)
			//{
			//    cardNoList = cardNoList.Where(t => !idlist.Contains(t.ID)).ToList();
			//}

			//ViewBag.memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
			////ViewBag.List = list;
			//ViewBag.MobileList = mobileList;
			//ViewBag.CardNoList = cardNoList;

			return View();
		}
		#endregion

		#region 客服台用户
		[CheckPermission(PermissionList.UserList)]
		[HenLongThirdCrm]
		public ActionResult CsTicketMallUser()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		[CheckPermission(PermissionList.UserList)]
		[HenLongThirdCrm]
		public async Task<ActionResult> CsTicketMallUserView(long mallID, string openID, string miniOpenID)
		{
			if (mallID <= 0)
			{
				mallID = Identity.MallID;
			}

			var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(mallID) && s.Status != Status.Deleted);
			if (projectconfigObj != null)
			{
				ViewBag.memberCardConfigList = await memberCardConfigRepo.GetList(mallID);

				List<CsTicketUserViewModel> openIDList = new List<CsTicketUserViewModel>();
				List<CsTicketUserViewModel> miniOpenIDList = new List<CsTicketUserViewModel>();
				List<User> userList = new List<User>();
				List<long> uidList = new List<long>();
				if (!string.IsNullOrWhiteSpace(openID))
				{
					var userSnsInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.OauthID == openID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
					if (userSnsInfoList?.Count > 0)
					{
						uidList = userSnsInfoList.Select(t => t.UserID).ToList();
						//userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfigObj.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);
					}
				}

				if (!string.IsNullOrWhiteSpace(miniOpenID))
				{
					var wxOpenIDAndMini = await wxOpenidAndMimiRepo.GetAsync(t => t.MallID == mallID && t.MiniOpenID == miniOpenID && t.Status == Status.Normal);
					if (wxOpenIDAndMini != null)
					{
						var userSnsInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.OauthID == wxOpenIDAndMini.OpenID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
						if (userSnsInfoList?.Count > 0)
						{
							var uList = userSnsInfoList.Where(t => !uidList.Contains(t.UserID)).Select(t => t.UserID).ToList();
							if (uList?.Count > 0)
							{
								uidList.AddRange(uList);
							}
							//userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfigObj.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);
						}
					}
				}

				if (uidList == null || uidList.Count == 0)
				{
					return View();
				}

				userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfigObj.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);
				if (userList == null || userList.Count == 0)
				{
					return View();
				}

				foreach (var userItem in userList)
				{
					var userInfo = await userInfoRepo.GetAsync(t => t.UID == userItem.ID && t.Status == Status.Normal);
					var userName = userInfo?.UserName;
					long cmsUserID = 0;
					var cmsUserName = string.Empty;
					var realName = string.Empty;
					var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userItem.ID && t.Status == Status.Normal && t.IsBindUser == true);
					try
					{
						var cmmRes = await Mc.CMX.Service.Client.APIClient.GetInstance.GetCMManager(new CMX.Service.ContractModel.DTO.API.V1.CM.Param.CMManagerRequest()
						{
							MallID = mallID,
							UserID = userItem.ID
						});
						if (cmmRes.Code == CMX.Service.Code.APICode.Success && cmmRes.Data != null)
						{
							cmsUserID = cmmRes.Data.CmsUserID;
							cmsUserName = cmmRes.Data.CmsUserName;
							realName = cmmRes.Data.RealName;
						}
					}
					catch (Exception ex)
					{

					}

					var csTicketUser = new CsTicketUserViewModel()
					{
						UID = userItem.ID,
						Mobile = userItem.Mobile,
						UserName = userName,
						NickName = userItem.NickName,
						MallID = mallID,
						CmsUserID = cmsUserID,
						CmsUserName = cmsUserName,
						RealName = realName,
						ApplyTime = DateTime.MinValue,
						CreateTime = DateTime.MinValue
					};

					if (mallCard != null)
					{
						csTicketUser.ID = mallCard.ID;
						csTicketUser.CardNo = mallCard.CardNo;
						csTicketUser.CardTypeID = mallCard.CardTypeID;
						//csTicketUser.Mobile = mallCard.Mobile;
						csTicketUser.Bonus = Math.Round(mallCard.Bonus, 3, MidpointRounding.AwayFromZero);
						csTicketUser.ApplyTime = mallCard.ApplyTime;
						csTicketUser.CreateTime = mallCard.CreateTime;
					}

					openIDList.Add(csTicketUser);
				}

				ViewBag.OpenIDList = openIDList;
				ViewBag.MiniOpenIDList = miniOpenIDList;
			}

			return View();
		}
		#endregion

		#region 用户列表
		/// <summary>
		/// 用户列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserList)]
		public ActionResult UserList()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 猫酷会员-数据列表
		/// </summary>
		/// <param name="shopId"></param>
		/// <param name="jsFunc"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserList)]
		public async Task<ActionResult> UserListView(long? userid, long? mallid, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, long? sourceMallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			ViewBag.mallID = Identity.MallID;
			if (!mallid.HasValue || mallid.Value == 0)
			{
				return View();
			}
			List<long> mallids = new List<long>();
			var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallid.Value) && x.Status == Status.Normal);
			if (projectconfig == null || projectconfig.IDList == null || projectconfig.IDList.Count == 0)
			{
				return View();
			}

			//获取CMSUser信息
			var cmsUser = Identity.CMSUser;
			ViewBag.CMSUser = cmsUser;

			mallids = projectconfig.IDList;
			Tuple<List<User>, long> data = null;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_User"]);
			//int openEs = AppSettingsConfig.EsData_User;
			if (openEs)
			{
				data = await userRepoEs.GetList(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, sourceMallID, pageIndex, pageSize);
			}
			else
			{
				data = await userRepo.GetTupleList(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, sourceMallID, pageIndex, pageSize);
			}
			var list = data.Item1;
			var count = (int)data.Item2;
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
			var uidlist = list.Select(x => x.ID).ToList();
			if (uidlist != null && uidlist.Count > 0)
			{
				var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == mallid.Value && uidlist.Contains(x.UserID) && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin);
				ViewBag.usersnsinfolist = usersnsinfolist;
			}

			var mall = await mallRepo.GetAsync(t => t.ID == Identity.MallID && t.Status == Status.Normal);
			if (mall != null)
			{
				var mallList = await mallRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name });
				ViewBag.MallList = mallList;
			}
			ViewBag.list = list;
			ViewBag.pager = pager;
			return View();
		}


		/// <summary>
		/// 导出用户列表(按条件导出)
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		//[CheckPermission(PermissionList.ExportExcelList, 2)]
		[CheckPermission(PermissionList.UserListExcel)]
		public async Task<JsonResult> ExportUserByCondition(long? mallid, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, long? userId, long? sourceMallID, int exportCount = 200000)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			List<long> mallids = new List<long>();
			var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallid.Value));
			if (projectconfig != null)
			{
				mallids = projectconfig.IDList;
			}

			//long count = await userRepo.GetCount(mallids, nickName, mobile, applytimestart, applytimeend, status, userId);
			long count = 0;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_User"]);
			//int openEs = AppSettingsConfig.EsData_User;
			if (openEs)
			{
				var data = await userRepoEs.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, null, sourceMallID, 1);
				count = data.Item2;
			}
			else
			{
				count = await userRepo.GetCount(mallids, nickName, mobile, applytimestart, applytimeend, status, null, sourceMallID);
			}

			if (count == 0)
			{
				return JsonResult(new { success = false, mess = "没有可以导出的数据" });
			}

			if (count > 5000000)
			{
				return JsonResult(new { success = false, mess = "当前导出数据量过大，请联系客户经理协助导出。" });
			}

			SearchUserViewModel searchModel = new SearchUserViewModel
			{
				MallID = mallid.Value,
				Mobile = mobile,
				NickName = nickName,
				ApplyTimeStart = applytimestart,
				ApplyTimeEnd = applytimeend,
				Status = status,
				SourceMallID = sourceMallID
			};

			var searchModelJson = JsonConvert.SerializeObject(searchModel);

			var stateList = new List<ProcessState> { ProcessState.NotProcess, ProcessState.Processing };
			var mpExportBusTask = await mpExportBusTaskRepo.GetAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallid.Value && t.FilterExp.Equals(searchModelJson) && t.BusinessType == 1 && stateList.Contains(t.ProcessState));
			if (mpExportBusTask != null)
			{
				return JsonResult(new { success = false, mess = "请勿重复导出！" });
			}

			var mpExportBusTaskCount = await mpExportBusTaskRepo.CountAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallid.Value && t.BusinessType == 1 && stateList.Contains(t.ProcessState));
			if (mpExportBusTaskCount > 3)
			{
				return JsonResult(new { success = false, mess = "请勿频繁导出！" });
			}

			ExportExcel exportexcel = new ExportExcel();
			exportexcel.UID = Identity.CMSUser.ID;
			exportexcel.MallID = mallid.Value;
			exportexcel.ExportExcelType = ExportExcelType.UserList;
			exportexcel.FilterExp = searchModelJson;
			exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
			exportexcel.ExportInTime = DateTime.Now;
			await exportExcelRepo.InsertAsync(exportexcel);

			//异步导出任务表
			var taskEntuty = new Entity.Task.MpExportBusTask()
			{
				MallID = mallid.Value,
				BusinessType = 1,
				FilterExp = searchModelJson,
				MpUserID = Identity.CMSUser.ID,
				ExportExcelID = exportexcel.ID,
				ExportCount = exportCount
			};

			await mpExportBusTaskRepo.InsertAsync(taskEntuty);

			return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
			#region 导出执行走异步处理
			//try
			//{
			//    int pagesize = 2000;
			//    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
			//    //var list = await userRepo.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, pagesize, userId);
			//    DataTable filedt = new DataTable();
			//    List<User> list;
			//    if (openEs)
			//    {
			//        var dataList = await userRepoEs.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, null, sourceMallID, pagesize);
			//        list = dataList.Item1;
			//    }
			//    else
			//    {
			//        list = await userRepo.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, pagesize, null, sourceMallID);
			//    }
			//    if (list != null && list.Count > 0)
			//    {
			//        //导出Excel文件
			//        var title = "用户列表";
			//        DateTime dt = DateTime.Now;
			//        string filePath = Server.MapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

			//        var uidlist = list.Select(x => x.ID).ToList();
			//        var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal && uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);
			//        //string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
			//        //Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetUserExcelDataTable(list, usersnsinfolist), filePath, fileName);

			//        //获取CMSUser信息
			//        //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
			//        var cmsUser = Identity.CMSUser;
			//        var mallList = new List<Mall.Entity.Mall>();
			//        var mall = await mallRepo.GetAsync(t => t.ID == Identity.MallID && t.Status == Status.Normal);
			//        if (mall != null)
			//        {
			//            mallList = await mallRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name });
			//        }

			//        if (list.Count < pagesize)
			//        {
			//            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
			//            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetUserExcelDataTable(list, usersnsinfolist, mallList, cmsUser), filePath, fileName);
			//        }
			//        else
			//        {
			//            var firstdt = DownExcelBLL.GetUserExcelDataTable(list, usersnsinfolist, mallList, cmsUser);
			//            filedt.Merge(firstdt);
			//            var tempid = list[list.Count - 1].ID;
			//            int fileindex = 1;
			//            for (int i = 1; i < pagecount; i++)
			//            {
			//                //var _list = await userRepo.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, pagesize, tempid, true);
			//                List<User> _list;
			//                if (openEs)
			//                {
			//                    var _dataList = await userRepoEs.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, tempid, sourceMallID, pagesize);
			//                    _list = _dataList.Item1;
			//                }
			//                else
			//                {
			//                    _list = await userRepo.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, pagesize, tempid, sourceMallID, true);
			//                }

			//                if (_list != null && _list.Count() > 0)
			//                {
			//                    tempid = _list[_list.Count() - 1].ID;

			//                    var _uidlist = _list.Select(x => x.ID).ToList();
			//                    var _usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal && _uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);
			//                    var tempdt = DownExcelBLL.GetUserExcelDataTable(_list, _usersnsinfolist, mallList, cmsUser);
			//                    filedt.Merge(tempdt);

			//                    if (filedt.Rows.Count == exportCount)
			//                    {
			//                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
			//                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
			//                        fileindex++;
			//                        filedt.Clear();
			//                    }

			//                }
			//                else
			//                {
			//                    break;
			//                }
			//            }
			//            if (filedt.Rows.Count > 0)
			//            {
			//                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
			//                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
			//                filedt.Clear();
			//            }
			//        }
			//        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
			//        {
			//            string errStr = "";
			//            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/User/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
			//            if (!issure)
			//            {
			//                var itemDesc = "压缩文件出错";
			//                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
			//                return JsonResult(new { success = false, mess = "导出失败，请重试" });
			//            }
			//            //删除临时导出目录
			//            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
			//            {
			//                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
			//            }

			//            var path = Server.MapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
			//            //var dpath = "User/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
			//            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
			//            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
			//            var uploadUrl = WebConfig.Site_Upload;
			//            //var ossUrl = WebConfig.Site_Oss;
			//            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "User", path);
			//            if (System.IO.File.Exists(path))
			//            {
			//                System.IO.File.Delete(path);
			//            }
			//            if (string.IsNullOrEmpty(uploadResult.Item1))
			//            {
			//                //修改下载地址以及状态
			//                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
			//                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
			//                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
			//                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
			//            }
			//            else
			//            {
			//                //修改下载地址以及状态
			//                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
			//                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
			//                .Set(x => x.Desc, "文件上传OSS失败"));
			//                return JsonResult(new { success = false, mess = "导出失败，请重试" });
			//            }
			//            //if (isFlag)
			//            //{
			//            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
			//            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
			//            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
			//            //}
			//            //else
			//            //{
			//            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
			//            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
			//            //}

			//        }
			//        else
			//        {
			//            var itemDesc = "生成失败，异常原因：【服务器异常】";
			//            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
			//            return JsonResult(new { success = false, mess = "导出失败，请重试" });
			//        }
			//    }
			//    else
			//    {
			//        return JsonResult(new { success = false, mess = "导出失败，请重试" });
			//    }
			//}
			//catch (Exception ex)
			//{
			//    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
			//    return JsonResult(new { success = false, mess = "导出失败，请重试" });
			//} 
			#endregion

		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
		public async Task<JsonResult> ChangeEnabledStatus_User(int ID, long mallID, string remark)
		{
			bool success = false;
			string err = "错误，操作失败！";
			//根据ProjectType 查询，支持集团商场
			var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID) && t.Status == Status.Normal);
			if (projectConfig == null)
			{
				return Json(new { success = success, err = "商场基础配置未完成—projectConfig不存在" });
			}
			var obj = await userRepo.GetAsync(x => x.ID == ID && x.ProjectType == projectConfig.ID);

			if (obj != null)
			{
				await userRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));
				//await mallCardRepo.FindOneAndUpdateAsync(x => x.UID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				//await mallCardRepo.UpdateManyAsync(x => x.UID == obj.ID && x.IsBindUser == true, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));
				success = true;

				ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
				{
					CreateTime = DateTime.Now,
					Remark = remark,
					MallID = obj.MallID,
					Updator = Identity.CMSUser.Name,
					UpdatorID = Identity.CMSUser.ID,
					UpdateStatus = Status.Normal,
					TableKeyID = obj.ID,
					UserUpdateStatusType = UserUpdateStatusType.User
				};
				await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

				#region 用户冻结解冻发布订阅
				try
				{
					Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
					{
						ProjectType = obj.ProjectType,
						MallID = obj.MallID,
						UserID = obj.ID,
						Mobile = obj.Mobile,
						UpdateStatus = Status.Normal,
						UpdatorID = Identity.CMSUser.ID,
						Updator = Identity.CMSUser.Name,
						CreateTime = DateTime.Now,
						Remark = remark
					};
					MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
				}
				catch
				{ }

				#endregion
			}
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
		public async Task<JsonResult> ChangeDisabledStatus_User(int ID, long mallID, string remark)
		{
			bool success = false;
			string err = "错误，操作失败！";
			//根据ProjectType 查询，支持集团商场
			var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID) && t.Status == Status.Normal);
			if (projectConfig == null)
			{
				return Json(new { success = success, err = "商场基础配置未完成—projectConfig不存在" });
			}
			var obj = await userRepo.GetAsync(x => x.ID == ID && x.ProjectType == projectConfig.ID);

			if (obj != null)
			{
                try
				{
					Mc.ClientUser.Service.ContractModel.LoginOutRequest request = new Service.ContractModel.LoginOutRequest();
					request.Header.Token = obj.Token;
					request.MallID = obj.MallID;
					request.UserID = obj.ID;
					var res = await ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(request);
				}
				catch
				{
				}

                await userRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, obj.ID).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));
				//await mallCardRepo.UpdateManyAsync(x => x.UID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));
				success = true;

				ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
				{
					CreateTime = DateTime.Now,
					Remark = remark,
					MallID = obj.MallID,
					Updator = Identity.CMSUser.Name,
					UpdatorID = Identity.CMSUser.ID,
					UpdateStatus = Status.Freezed,
					TableKeyID = obj.ID,
					UserUpdateStatusType = UserUpdateStatusType.User
				};
				await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

				#region 用户冻结解冻发布订阅
				try
				{
					Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
					{
						ProjectType = obj.ProjectType,
						MallID = obj.MallID,
						UserID = obj.ID,
						Mobile = obj.Mobile,
						UpdateStatus = Status.Freezed,
						UpdatorID = Identity.CMSUser.ID,
						Updator = Identity.CMSUser.Name,
						CreateTime = DateTime.Now,
						Remark = remark
					};
					MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
				}
				catch
				{ }

				#endregion
			}

			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态(冻结用户与相关会员)
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[CheckPermission(PermissionList.UserEdit)]
		public async Task<JsonResult> ChangeDisabledStatus_All(int ID, long? mallid, string remark)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}

			DateTime curentTime = DateTime.Now;

			var user = await userRepo.GetAsync(x => x.ID == ID);
			if (user == null)
			{
				return Json(new { success = false, err = "操作的线上用户不存在" });
			}

			var mall = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal);
			if (mall == null)
			{
				return Json(new { success = false, err = CodeEnum.MallNotExistOrNormal.GetDesc() });
			}

			var mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallid && x.UID == user.ID && x.IsBindUser && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
			if (mallCard == null)
			{
                try
				{
					Mc.ClientUser.Service.ContractModel.LoginOutRequest request = new Service.ContractModel.LoginOutRequest();
					request.Header.Token = user.Token;
					request.MallID = user.MallID;
					request.UserID = user.ID;
					var res = await ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(request);
				}
				catch
				{
				}

                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

				ChangeUserStatusHistory changeUserStatusEntity = new ChangeUserStatusHistory
				{
					CreateTime = curentTime,
					Remark = remark,
					MallID = user.MallID,
					Updator = Identity.CMSUser.Name,
					UpdatorID = Identity.CMSUser.ID,
					UpdateStatus = Status.Freezed,
					TableKeyID = user.ID,
					UserUpdateStatusType = UserUpdateStatusType.User
				};
				await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusEntity);

				#region 用户冻结解冻发布订阅
				try
				{
					Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
					{
						ProjectType = user.ProjectType,
						MallID = user.MallID,
						UserID = user.ID,
						Mobile = user.Mobile,
						UpdateStatus = Status.Freezed,
						UpdatorID = Identity.CMSUser.ID,
						Updator = Identity.CMSUser.Name,
						CreateTime = curentTime,
						Remark = remark
					};
					MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
				}
				catch
				{ }

				#endregion

				return Json(new { success = true });
			}

			//通知线下
			var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
			var crmType = await userContext.CRMType(mallCard.MallID);
			mallCard.Status = Status.Freezed;
			mallCard.UpdateTime = curentTime;
			mallCard.UpdatorID = Identity.CMSUser.ID;
			mallCard.Updator = Identity.CMSUser.Name;
			var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", remark, null, null, status: Status.Freezed, false);
			if (response.DStatus != 1)
			{
				return Json(new { success = false, err = response.Message });
			}

			//同时冻结用户和会员时，需要退登
            try
			{
				Mc.ClientUser.Service.ContractModel.LoginOutRequest request = new Service.ContractModel.LoginOutRequest();
				request.Header.Token = user.Token;
				request.MallID = user.MallID;
				request.UserID = user.ID;
				var res = await ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(request);
			}
			catch
			{
			}

            await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

			ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
			{
				CreateTime = curentTime,
				Remark = remark,
				MallID = user.MallID,
				Updator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID,
				UpdateStatus = Status.Freezed,
				TableKeyID = user.ID,
				UserUpdateStatusType = UserUpdateStatusType.User
			};
			await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

			#region 用户冻结解冻发布订阅
			try
			{
				Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
				{
					ProjectType = user.ProjectType,
					MallID = user.MallID,
					UserID = user.ID,
					Mobile = user.Mobile,
					UpdateStatus = Status.Freezed,
					UpdatorID = Identity.CMSUser.ID,
					Updator = Identity.CMSUser.Name,
					CreateTime = curentTime,
					Remark = remark
				};
				MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
			}
			catch
			{ }

			#endregion

			//CRMSaas3.0有修改会员状态发布订阅
			if (crmType != 6)
			{
				List<MallCard> mallCardList = new List<MallCard>();
				//会员池
				var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
				if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
				{
					mallCardList.Add(mallCard);
				}
				else
				{
					//查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的正常状态下的会员卡集合
					mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
				}
				foreach (MallCard mallCardItem in mallCardList)
				{
					await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCardItem.ID).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));
					await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
					{
						Remark = remark,
						TableKeyID = mallCardItem.ID,
						MallID = mallCardItem.MallID,
						CreateTime = curentTime,
						UpdateStatus = Status.Freezed,
						Updator = Identity.CMSUser.Name,
						UpdatorID = Identity.CMSUser.ID,
						UserUpdateStatusType = UserUpdateStatusType.MallCard,
						Desc = ""
					});

					#region 会员冻结解冻发布订阅
					try
					{
						Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
						{
							MallID = mallCardItem.MallID,
							UserID = mallCardItem.UID,
							Mobile = mallCardItem.Mobile,
							CardNo = mallCardItem.CardNo,
							RefID = mallCardItem.RefID,
							UpdateStatus = Status.Freezed,
							UpdatorID = Identity.CMSUser.ID,
							Updator = Identity.CMSUser.Name,
							CreateTime = curentTime,
							Remark = remark
						};
						MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
					}
					catch
					{ }

					#endregion
				}
			}

			//推送口碑
			Service.ContractModel.MallCardNotifyRequest request1 = new Service.ContractModel.MallCardNotifyRequest
			{
				MallID = mallCard.MallID,
				UserID = mallCard.UID,
				Act = 3
			};
			try
			{
				await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request1);
			}
			catch { }

			return Json(new { success = true });
		}

		/// <summary>
		/// 修改规则状态(恢复用户与相关会员)
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[CheckPermission(PermissionList.UserEdit)]
		public async Task<JsonResult> ChangeEnabledStatus_All(int ID, long? mallid, string remark)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}

			DateTime curentTime = DateTime.Now;

			var user = await userRepo.GetAsync(x => x.ID == ID);
			if (user == null)
			{
				return Json(new { success = false, err = "操作的线上用户不存在" });
			}
			var mall = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal);
			if (mall == null)
			{
				return Json(new { success = false, err = CodeEnum.MallNotExistOrNormal });
			}
			var mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallid && x.UID == user.ID && x.IsBindUser && x.Status != Status.Deleted);
			//查询不到会员直接处理用户
			if (mallCard == null)
			{
				await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

				ChangeUserStatusHistory changeUserStatusEntity = new ChangeUserStatusHistory
				{
					CreateTime = curentTime,
					Remark = remark,
					MallID = user.MallID,
					Updator = Identity.CMSUser.Name,
					UpdatorID = Identity.CMSUser.ID,
					UpdateStatus = Status.Normal,
					TableKeyID = user.ID,
					UserUpdateStatusType = UserUpdateStatusType.User
				};
				await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusEntity);

				#region 用户冻结解冻发布订阅
				try
				{
					Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
					{
						ProjectType = user.ProjectType,
						MallID = user.MallID,
						UserID = user.ID,
						Mobile = user.Mobile,
						UpdateStatus = Status.Normal,
						UpdatorID = Identity.CMSUser.ID,
						Updator = Identity.CMSUser.Name,
						CreateTime = curentTime,
						Remark = remark
					};
					MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
				}
				catch
				{ }

				#endregion

				return Json(new { success = true });
			}

			var objyz = await mallCardRepo.GetAsync(x => x.MallID == mallCard.MallID && x.Mobile == mallCard.Mobile && x.IsBindUser == true && x.Status == Status.Normal);
			if (objyz != null)
			{
				return Json(new { success = false, err = "已存在相同手机号码的会员" });
			}

			//通知线下
			var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
			var crmType = await userContext.CRMType(mallCard.MallID);
			mallCard.Status = Status.Normal;
			mallCard.UpdateTime = curentTime;
			mallCard.UpdatorID = Identity.CMSUser.ID;
			mallCard.Updator = Identity.CMSUser.Name;
			var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", remark, null, null, status: Status.Normal, false);
			if (response.DStatus != 1)
			{
				return Json(new { success = false, err = response.Message });
			}

			await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

			ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
			{
				CreateTime = curentTime,
				Remark = remark,
				MallID = user.MallID,
				Updator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID,
				UpdateStatus = Status.Normal,
				TableKeyID = user.ID,
				UserUpdateStatusType = UserUpdateStatusType.User
			};
			await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

			#region 用户冻结解冻发布订阅
			try
			{
				Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
				{
					ProjectType = user.ProjectType,
					MallID = user.MallID,
					UserID = user.ID,
					Mobile = user.Mobile,
					UpdateStatus = Status.Normal,
					UpdatorID = Identity.CMSUser.ID,
					Updator = Identity.CMSUser.Name,
					CreateTime = curentTime,
					Remark = remark
				};
				MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
			}
			catch
			{ }

			#endregion

			//CRMSaas3.0有修改会员状态发布订阅
			if (crmType != 6)
			{

				List<MallCard> mallCardList = new List<MallCard>();
				//会员池
				var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
				if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
				{
					mallCardList.Add(mallCard);
				}
				else
				{
					//查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的冻结状态下的会员卡集合
					mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Freezed, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
				}
				foreach (MallCard mallCardItem in mallCardList)
				{
					await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name));

					await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
					{
						Remark = remark,
						TableKeyID = mallCardItem.ID,
						//MallCardID = mallCardItem.ID,
						MallID = mallCardItem.MallID,
						CreateTime = curentTime,
						UpdateStatus = Status.Normal,
						Updator = Identity.CMSUser.Name,
						UpdatorID = Identity.CMSUser.ID,
						UserUpdateStatusType = UserUpdateStatusType.MallCard,
						//UserID = mallCardItem.UID,
						Desc = ""
					});

					#region 会员冻结解冻发布订阅
					try
					{
						Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
						{
							MallID = mallCardItem.MallID,
							UserID = mallCardItem.UID,
							Mobile = mallCardItem.Mobile,
							CardNo = mallCardItem.CardNo,
							RefID = mallCardItem.RefID,
							UpdateStatus = Status.Normal,
							UpdatorID = Identity.CMSUser.ID,
							Updator = Identity.CMSUser.Name,
							CreateTime = curentTime,
							Remark = remark
						};
						MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
					}
					catch
					{ }

					#endregion
				}
			}
			//推送口碑
			Service.ContractModel.MallCardNotifyRequest request = new Service.ContractModel.MallCardNotifyRequest
			{
				MallID = mallCard.MallID,
				UserID = mallCard.UID,
				Act = 1
			};
			try
			{
				await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request);
			}
			catch { }

			return Json(new { success = true });
		}
		#endregion

		#region 会员卡
		/// <summary>
		/// 会员卡列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberCardList)]
		public async Task<ActionResult> CardList(long? mallID)
		{
			ViewBag.CRMMallType = 0;
			if (mallID.HasValue)
			{
				//IUser user = ThirdPartContext.GetUserHelper(mallID.Value);
				//if (user != null)
				//{
				//    var memcardconfigList = await user.GetMemberCardConfigList(mallID.Value);
				//    ViewBag.list = memcardconfigList;
				//}
				var memcardconfigList = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallID.Value && x.Status == Status.Normal, sortExp: x => x.CardLevel, sortType: SortType.Ascending);
				ViewBag.list = memcardconfigList;
				var mallcardSettingList = await mallCardSettingRepo.GetListAsync(x => x.MallID == mallID.Value, sortExp: s => s.ID, sortType: SortType.Descending);
				if (mallcardSettingList?.Count > 0)
				{
					ViewBag.CRMMallType = mallcardSettingList[0].CRMType;
				}
			}
			return View();
		}

		/// <summary>
		/// 删除会员卡
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberCardEdit)]
		[HttpPost]
		public async Task<ActionResult> DeleteCard(long id, long mallID)
		{
			var flag = false;

			try
			{
				if (id > 0)
				{
					var model = await memberCardConfigRepo.GetAsync(t => t.ID == id && t.MallID == mallID);
					if (model.IsDefault)//如果是新会员等级，提示不能删除
					{
						return Json(new { success = flag, err = "删除失败，请重新指定新会员等级卡后删除！" });
					}
					var oldomcc = model.ToBsonDocument();
					model.Status = Mc.Mall.Enum.Status.Deleted;
					model.UpdateTime = DateTime.Now;
					model.UpdatorID = Identity.CMSUser.ID;
					model.Updator = Identity.CMSUser.Name;

					await memberCardConfigRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				return Json(new { success = flag, err = ex.Message });
			}

			return Json(new { success = flag });
		}

		/// <summary>
		/// 会员卡编辑
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberCardEdit)]
		public async Task<ActionResult> CardEdit(long? id, long mallID)
		{
			var mcc = new MemberCardConfig();
			if (Identity.IsShopPlatform)
			{
				mcc.ShopID = Identity.ShopID;
				mcc.ShopName = Identity.ShopName;
			}
			if (Identity.IsMallPlatform)
			{
				mcc.MallID = Identity.MallID;
				mcc.MallName = Identity.MallName;
			}

			ViewBag.CRMMallType = 0;
			if (id.HasValue)
			{
				//IUser user = ThirdPartContext.GetUserHelper(Identity.MallID);
				//mcc = await user.GetMemberCardConfig(id.Value);
				mcc = await memberCardConfigRepo.GetAsync(x => x.ID == id.Value && x.MallID == mallID);
				if (mcc != null)
				{
					var msns = await memberCardConfigSNSRepo.GetAliPayTemplate(mallID, mcc.ID, SNSType.AliPay);
					ViewBag.membercardconfigsns = msns;
				}

				var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
				ViewBag.mallconfig = mallConfig;

				var mallcardSettingList = await mallCardSettingRepo.GetListAsync(x => x.MallID == mallID, sortExp: s => s.ID, sortType: SortType.Descending);
				if (mallcardSettingList?.Count > 0)
				{
					ViewBag.CRMMallType = mallcardSettingList[0].CRMType;
				}
			}

			ViewBag.memberCardConfig = mcc;
			return View();
		}

		/// <summary>
		/// 保存会员卡编辑
		/// </summary>
		/// <param name="postData"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.MemberCardEdit)]
		public async Task<JsonResult> PostCardEdit(string postData)
		{
			bool success = false;
			string err = string.Empty;

			var mcc = JsonConvert.DeserializeObject<MemberCardConfig>(postData, settings);
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mcc.MallID, Identity.CMSUser))
            {
                return Json(new { success = false, err = "没有权限" });
            }

            mcc.Title = mcc.Title.Trim();
			//IUser user = ThirdPartContext.GetUserHelper(mcc.MallID.Value);
			//var mcclist = await user.GetMemberCardConfigList(mcc.MallID.Value);
			var mcclist = await memberCardConfigRepo.GetListAsync(x => x.MallID == mcc.MallID.Value && x.Status == Status.Normal, sortExp: x => x.CardLevel, sortType: SortType.Ascending);

			if (mcc.ID < 1)
			{
				var clentity = mcclist.Where(x => x.CardLevel == mcc.CardLevel).FirstOrDefault();
				if (clentity != null)
				{
					return Json(new { success = success, err = "已配置过该会员等级的会员卡！" });
				}
				var nameentity = mcclist.Where(x => x.Title == mcc.Title).FirstOrDefault();
				if (nameentity != null)
				{
					return Json(new { success = success, err = "该会员卡名称已使用！" });
				}
				mcc.Creator = Identity.CMSUser.Name;
				mcc.CreatorID = Identity.CMSUser.ID;
				mcc.Updator = Identity.CMSUser.Name;
				mcc.UpdatorID = Identity.CMSUser.ID;
				var mccDefault = mcclist.Where(x => x.IsDefault == true).FirstOrDefault();
				if (mccDefault != null)
				{
					if (mcc.IsDefault == true)
					{
						var oldomcc = mccDefault.ToBsonDocument();
						mccDefault.IsDefault = false;
						mccDefault.Updator = Identity.CMSUser.Name;
						mccDefault.UpdatorID = Identity.CMSUser.ID;
						await memberCardConfigRepo.UpdateAsync(x => x.ID == mccDefault.ID, mccDefault, oldomcc);
					}
					await memberCardConfigRepo.InsertAsync(mcc);

				}
				else
				{
					mcc.IsDefault = true;
					await memberCardConfigRepo.InsertAsync(mcc);
				}

				//推送口碑
				Service.ContractModel.MemberCardConfigNotifyRequest request = new Service.ContractModel.MemberCardConfigNotifyRequest
				{
					MallID = mcc.MallID.Value,
					MemberCardConfigID = mcc.ID,
					Act = 1
				};
				try
				{
					var response = await ClientUser.Service.Client.APIClient.GetInstance.MemberCardConfigNotifyAsync(request);
				}
				catch { }
				success = true;
			}
			else
			{
				//var omcc = await user.GetMemberCardConfig(mcc.ID);
				var omcc = await memberCardConfigRepo.GetAsync(x => x.ID == mcc.ID && x.MallID == mcc.MallID);

				if (omcc == null)
				{
                    return Json(new { success = success, err = "参数错误，不存在该数据！" });
                }

				var oldomcc = omcc.ToBsonDocument();

				if (mcc.CardLevel != omcc.CardLevel)//编辑时，等级发生改动
				{
					var clentity = mcclist.Where(x => x.CardLevel == mcc.CardLevel).FirstOrDefault();
					if (clentity != null)
					{
						return Json(new { success = success, err = "已配置过该会员等级的会员卡！" });
					}
				}
				if (mcc.Title != omcc.Title)//编辑时，等级发生改动
				{
					var nameentity = mcclist.Where(x => x.Title == mcc.Title).FirstOrDefault();
					if (nameentity != null)
					{
						return Json(new { success = success, err = "该会员卡名称已使用！" });
					}
				}

				//设置集团商场id
				if (omcc.MallID.HasValue && omcc.MallID.Value > 0)
				{
					var mall = await mallRepo.GetAsync(omcc.MallID.Value);
					if (mall != null)
					{
						mcc.MallGroupID = mall.GroupID;
					}
				}
				omcc.CardLevel = mcc.CardLevel;
				omcc.Photo = mcc.Photo;
				omcc.Title = mcc.Title;
				omcc.Code = mcc.Code;
				omcc.UpdateTime = DateTime.Now;
				omcc.UpdatorID = Identity.CMSUser.ID;
				omcc.Updator = Identity.CMSUser.Name;
				omcc.IsDefault = mcc.IsDefault;
				var mccDefault = mcclist.Where(x => x.IsDefault == true).ToList().FirstOrDefault();
				if (mccDefault != null)
				{
					if (mccDefault.ID == mcc.ID)//同一个等级
					{
						if (mcc.IsDefault == false)
						{
							success = false;
							return Json(new { success = success, err = "无法取消默认等级，必须设置一项会员的默认等级。" });
						}
					}
					else
					{
						if (mcc.IsDefault == true)
						{
							//将其他默认字段更改为false
							mccDefault.IsDefault = false;
							mccDefault.Updator = Identity.CMSUser.Name;
							mccDefault.UpdatorID = Identity.CMSUser.ID;
							await memberCardConfigRepo.UpdateAsync(x => x.ID == mccDefault.ID, mccDefault, oldomcc);
						}
					}
				}
				else
				{
					//mccDefault.IsDefault = true;
				}
				await memberCardConfigRepo.UpdateAsync(x => x.ID == mcc.ID, omcc, oldomcc);

				//推送口碑
				Service.ContractModel.MemberCardConfigNotifyRequest request = new Service.ContractModel.MemberCardConfigNotifyRequest
				{
					MallID = mcc.MallID.Value,
					MemberCardConfigID = mcc.ID,
					Act = 2
				};
				try
				{
					var response = await ClientUser.Service.Client.APIClient.GetInstance.MemberCardConfigNotifyAsync(request);
				}
				catch { }

				success = true;
			}

			return Json(new { success = success, err = err });
		}
		#endregion

		#region 会员特权
		/// <summary>
		/// 会员特权
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberPrivilege)]
		public async Task<ActionResult> MemberPrivilegeList(long? mallID)
		{
			var memberprivilege = await memberPrivilegeRepo.GetAsync(x => x.MallID == mallID.Value);
			ViewBag.memberprivilege = memberprivilege;
			//IUser user = ThirdPartContext.GetUserHelper(mallID.Value);
			//var memcardconfigList = await user.GetMemberCardConfigList(mallID);
			var memcardconfigList = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallID && x.Status == Status.Normal);
			ViewBag.membercardconfigList = memcardconfigList;
			return View();
		}

		/// <summary>
		/// 会员卡列表
		/// </summary>
		/// <returns></returns>
		public async Task<ActionResult> CardListView(long? mallID)
		{
			if (mallID.HasValue)
			{
				//IUser user = ThirdPartContext.GetUserHelper(mallID.Value);
				//var memcardconfigList = await user.GetMemberCardConfigList(mallID);
				var memcardconfigList = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallID && x.Status == Status.Normal);
				ViewBag.membercardconfigList = memcardconfigList;


			}
			return View();
		}

		/// <summary>
		/// 会员卡特权修改
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		[ValidateInput(false)]
		[HttpPost]
		[CheckPermission(PermissionList.MemberPrivilegeEdit)]
		public async Task<JsonResult> DoEditMemberPrivilege(string postData, string detailList)
		{
			bool success = false;
			string err = string.Empty;
			try
			{
				if (!string.IsNullOrEmpty(postData))
				{
					var model = JsonConvert.DeserializeObject<MemberPrivilege>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    if (model != null && model.MemberPrivilegeItemList != null && model.MemberPrivilegeItemList.Count > 0 && !string.IsNullOrEmpty(detailList))
					{
						var modellist = JsonConvert.DeserializeObject<List<MemberPrivilegeItem>>(detailList, settings);
						if (modellist != null && model.MemberPrivilegeItemList.Count == modellist.Count)
						{
							for (int i = 0; i < model.MemberPrivilegeItemList.Count; i++)
							{
								model.MemberPrivilegeItemList[i].Detail = modellist[i].Detail;
							}
						}
					}

					var entity = await memberPrivilegeRepo.GetAsync(model.ID);

					if (entity != null)
					{
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var oldomcc = entity.ToBsonDocument();
						entity.PrivilegeTemplate = model.PrivilegeTemplate;
						entity.MemberPrivilegeItemList = model.MemberPrivilegeItemList;
						entity.GradeRecordRule = model.GradeRecordRule;
						entity.UpdateTime = DateTime.Now;
						entity.Updator = Identity.CMSUser.Name;
						entity.UpdatorID = Identity.CMSUser.ID;

						await memberPrivilegeRepo.UpdateAsync(x => x.ID == model.ID, entity, oldomcc);
						success = true;
					}
					else//新增
					{
						model.CreateTime = model.UpdateTime = DateTime.Now;
						model.Creator = model.Updator = Identity.CMSUser.Name;
						model.CreatorID = model.UpdatorID = Identity.CMSUser.ID;
						await memberPrivilegeRepo.InsertAsync(model);
						success = true;
					}
				}
			}
			catch (Exception ex)
			{
				return Json(new { success = success, err = "操作失败，请重试！" });
			}

			return Json(new { success = success });

		}
		#endregion

		#region 会员卡权利配置(  废弃)
		/// <summary>
		/// 会员卡权利配置
		/// </summary>
		/// <returns></returns>
		public async Task<ActionResult> MallCardRightSetting(long? mallID)
		{
			var mall = await mallRepo.GetAsync(mallID.Value);
			ViewBag.mall = mall;
			return View();
		}

		/// <summary>
		/// 会员卡权益配置修改
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		[ValidateInput(false)]
		[HttpPost]
		public async Task<JsonResult> DoEditMallCardRightSetting(string postData)
		{
			bool flag = false;
			try
			{
				if (!string.IsNullOrEmpty(postData))
				{
					var model = JsonConvert.DeserializeObject<Mc.Mall.Entity.Mall>(postData, settings);

					var mall = await mallRepo.GetAsync(model.ID);
					if (mall != null)
					{
						await mallRepo.UpdateOneAsync(x => x.ID == model.ID, model);
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				return Json(new { result = flag, err = ex.Message });
			}

			return Json(new { result = flag });

		}


		#endregion

		#region 升降级记录
		/// <summary>
		/// 升降级记录-列表
		/// </summary>
		/// <returns></returns>
		[ThirdCrm]
		[CheckPermission(PermissionList.GradeRecordList)]
		public async Task<ActionResult> GradeRecordList(long? mallID)
		{
			if (mallID.HasValue)
			{
				ViewBag.mallID = mallID.Value;
				ViewBag.MemberCardConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID.Value && t.Status == Status.Normal, sortExp: t => t.CardLevel, sortType: SortType.Ascending);
			}

			return View();
		}

		/// <summary>
		/// 升降级记录-数据列表
		/// </summary>
		/// <param name="shopId"></param>
		/// <param name="jsFunc"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[ThirdCrm]
		[CheckPermission(PermissionList.GradeRecordList)]
		public async Task<ActionResult> GradeRecordListView(long? mallid, string cardno, string mobile, DateTime? gradeTimeStart, DateTime? gradeTimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}

			Tuple<List<GradeRecord>, long> data = null;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_GradeRecord"]);
			//int openEs = AppSettingsConfig.EsData_GradeRecord;
			if (openEs)
			{
				data = await gradeRecordRepoEs.GetList(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, pageIndex, pageSize);
			}
			else
			{
				data = await gradeRecordRepo.GetTupleList(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, pageIndex, pageSize);
			}

			var list = data.Item1;
			var count = data.Item2;
			//var list = await gradeRecordRepo.GetList(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, pageIndex, pageSize);
			//var count = await gradeRecordRepo.GetCount(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

			var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal);
			ViewBag.list = list;
			ViewBag.pager = pager;
			ViewBag.memcardconfiglist = memcardconfiglist;
			//获取CMSUser信息
			//var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
			var cmsUser = Identity.CMSUser;
			ViewBag.CMSUser = cmsUser;
			return View();
		}

		/// <summary>
		/// 导出会员升降级记录列表(按条件导出)
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[ThirdCrm]
		[CheckPermission(PermissionList.GradeRecordListExcel)]
		public async Task<JsonResult> ExportGradeRecordByCondition(long? mallid, string cardno, string mobile, DateTime? gradeTimeStart, DateTime? gradeTimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, int exportCount = 200000)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			//var list = await gradeRecordRepo.GetList(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, 1, 50000);
			////var count = await gradeRecordRepo.GetCount(mallid, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype);

			//if (list != null && list.Count() > 0)
			//{
			//    var title = "会员升降级记录表";
			//    //导出Excel文件
			//    string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
			//    var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal);
			//    Mc.ClientUser.Util.ExcelUtil.ExportDownload(DownExcelBLL.GetGradeRecordExcelDataTable(list, memcardconfiglist), fileName);
			//}
			//else
			//{
			//    Response.Write("<script>alert('没有可以导出的数据')</script>");
			//    Response.End();
			//}

			long count = 0;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_GradeRecord"]);
			//int openEs = AppSettingsConfig.EsData_GradeRecord;
			if (openEs)
			{
				var data = await gradeRecordRepoEs.GetListExport(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, 1, null);
				count = data.Item2;
			}
			else
			{
				count = await gradeRecordRepo.GetCount(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID);
			}

			if (count > 0)
			{
				var vm = Json(new
				{
					MallID = mallid,
					CardNo = cardno,
					Mobile = mobile,
					GradeTimeStart = gradeTimeStart,
					GradeTimeEnd = gradeTimeEnd,
					GradeType = gradetype
				});

				ExportExcel exportexcel = new ExportExcel();
				exportexcel.UID = Identity.CMSUser.ID;
				exportexcel.MallID = mallid.Value;
				exportexcel.ExportExcelType = ExportExcelType.GradeRecordList;
				exportexcel.FilterExp = vm.ToString();
				exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
				exportexcel.ExportInTime = DateTime.Now;
				await exportExcelRepo.InsertAsync(exportexcel);


				try
				{
					int pagesize = 2000;
					int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
					//var list = await userRepo.GetListExport(mallids, nickName, mobile, applytimestart, applytimeend, status, pagesize, userId);
					DataTable filedt = new DataTable();
					List<GradeRecord> list;
					if (openEs)
					{
						var dataList = await gradeRecordRepoEs.GetListExport(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, pagesize, null);
						list = dataList.Item1;
					}
					else
					{
						list = await gradeRecordRepo.GetListExport(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, pagesize, null);
					}
					if (list != null && list.Count > 0)
					{
						//获取CMSUser信息
						//var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
						var cmsUser = Identity.CMSUser;

						//导出Excel文件
						var title = "会员升降级记录表";
						DateTime dt = DateTime.Now;
						string filePath = Request.GetServerMapPath("~/Temp/GradeRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

						var uidlist = list.Select(x => x.ID).ToList();
						var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal);
						//string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
						//var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal);
						//Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetGradeRecordExcelDataTable(list, memcardconfiglist), filePath, fileName);

						if (list.Count < pagesize)
						{
							string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
							Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetGradeRecordExcelDataTable(list, memcardconfiglist, cmsUser), filePath, fileName);
						}
						else
						{
							var firstdt = DownExcelBLL.GetGradeRecordExcelDataTable(list, memcardconfiglist, cmsUser);
							filedt.Merge(firstdt);
							var tempid = list[list.Count - 1].ID;
							int fileindex = 1;
							for (int i = 1; i < pagecount; i++)
							{
								List<GradeRecord> _list;
								if (openEs)
								{
									var _dataList = await gradeRecordRepoEs.GetListExport(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, pagesize, tempid);
									_list = _dataList.Item1;
								}
								else
								{
									_list = await gradeRecordRepo.GetListExport(mallid, cardno, mobile, gradeTimeStart, gradeTimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, pagesize, tempid);
								}

								if (_list != null && _list.Count() > 0)
								{
									tempid = _list[_list.Count() - 1].ID;

									var tempdt = DownExcelBLL.GetGradeRecordExcelDataTable(_list, memcardconfiglist, cmsUser);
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
							bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/GradeRecord/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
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

							var path = Request.GetServerMapPath("~/Temp/GradeRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
							//var dpath = "GradeRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
							//var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
							var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
							var uploadUrl = WebConfig.Site_Upload;
							//var ossUrl = WebConfig.Site_Oss;
							var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "GradeRecord", path);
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

		#region 自动升降级
		/// <summary>
		/// 自动升降级-列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.GradeChangeRuleList)]
		public async Task<ActionResult> GradeChangeRuleList(long? mallID)
		{
			if (mallID.HasValue)
			{
				var mall = await mallRepo.GetAsync(x => x.ID == mallID.Value && x.Status == Status.Normal);
				var memcardconfiglist = await memberCardConfigRepo.GetList(mallID);
				var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);

				Dictionary<int, string> cardleveldict = new Dictionary<int, string>();
				foreach (var item in DataDict.CardLevelDict)
				{
					var memcardconfig = memcardconfiglist.Where(x => x.CardLevel == item.Key).FirstOrDefault();
					if (memcardconfig != null)
					{
						cardleveldict.Add((int)memcardconfig.ID, item.Value + " " + memcardconfig.Title);
					}
				}
				ViewBag.cardleveldict = cardleveldict;
				ViewBag.mall = mall;
				ViewBag.mallID = mallID.Value;
				ViewBag.mallcardsetting = mallCardSetting;
			}
			return View();
		}
		/// <summary>
		/// 自动升降级-列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.GradeChangeRuleList)]
		public async Task<ActionResult> GradeChangeRuleListView(long? mallid, GradeType? gradeType, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			var list = await gradeChangeRuleRepo.GetList(mallid, gradeType, pageIndex, pageSize);
			var count = await gradeChangeRuleRepo.GetCount(mallid, gradeType);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

			var memcardconfiglist = await memberCardConfigRepo.GetList(mallid);
			Dictionary<int, string> cardleveldict = new Dictionary<int, string>();
			foreach (var item in DataDict.CardLevelDict)
			{
				var memcardconfig = memcardconfiglist.Where(x => x.CardLevel == item.Key).FirstOrDefault();
				if (memcardconfig != null)
				{
					cardleveldict.Add((int)memcardconfig.ID, item.Value + " " + memcardconfig.Title);
				}
			}
			ViewBag.cardleveldict = cardleveldict;

			ViewBag.list = list;
			ViewBag.pager = pager;
			//ViewBag.memcardconfiglist = memcardconfiglist;
			if (gradeType.HasValue && gradeType.Value == GradeType.Degrade)
			{
				return View("GradeChangeRuleListView2");
			}
			return View();
		}

		[HttpPost]
		[CheckPermission(PermissionList.GradeChangeRuleEdit)]
		public async Task<JsonResult> SaveGradeChangeRule(long mallID, string formdata, bool iscardautoupgrade, bool iscardautodegrade)
		{
			bool success = false;
			string err = string.Empty;

			var gradechangerulelist = JsonConvert.DeserializeObject<List<GradeChangeRule>>(formdata, settings);

			if (gradechangerulelist != null && gradechangerulelist.Count > 0)
			{
				var memcardconfiglist = await memberCardConfigRepo.GetList(mallID);

				foreach (var item in gradechangerulelist)
				{
					var C_memcard = memcardconfiglist.Where(x => x.ID == item.CurrentMemberCardConfigID).FirstOrDefault();
					var P_memcard = memcardconfiglist.Where(x => x.ID == item.PositionMemberCardConfigID).FirstOrDefault();
					if (C_memcard == null || P_memcard == null)
					{
						success = false;
						return Json(new { success = success, err = "会员卡不存在！" });
					}
					if (item.GradeType == GradeType.Upgrade)
					{
						if ((int)C_memcard.CardLevel >= (int)P_memcard.CardLevel)
						{
							success = false;
							return Json(new { success = success, err = "会员卡升级后的等级必须大于升级前的等级！" });
						}
					}
					else if (item.GradeType == GradeType.Degrade)
					{
						if ((int)P_memcard.CardLevel >= (int)C_memcard.CardLevel)
						{
							success = false;
							return Json(new { success = success, err = "会员卡降级后的等级必须小于降级前的等级！" });
						}
					}
					var list_up = gradechangerulelist.Where(x => x.GradeType == GradeType.Upgrade && x.CurrentMemberCardConfigID == item.CurrentMemberCardConfigID && x.PositionMemberCardConfigID == item.PositionMemberCardConfigID);
					if (list_up.Count() >= 2)
					{
						success = false;
						return Json(new { success = success, err = "会员卡升级发生重复！" });
					}
					var list_de = gradechangerulelist.Where(x => x.GradeType == GradeType.Degrade && x.CurrentMemberCardConfigID == item.CurrentMemberCardConfigID && x.PositionMemberCardConfigID == item.PositionMemberCardConfigID);
					if (list_de.Count() >= 2)
					{
						success = false;
						return Json(new { success = success, err = "会员卡降级发生重复！" });
					}
				}

				var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
				if (mallcardsetting != null)
				{
					var oldomcc = mallcardsetting.ToBsonDocument();
					mallcardsetting.IsCardAutoUpgrade = iscardautoupgrade;
					mallcardsetting.IsCardAutoDegrade = iscardautodegrade;
					mallcardsetting.UpdatorID = Identity.CMSUser.ID;
					mallcardsetting.Updator = Identity.CMSUser.Name;
					mallcardsetting.UpdateTime = DateTime.Now;
					await mallCardSettingRepo.UpdateAsync(x => x.MallID == mallID, mallcardsetting, oldomcc);
				}

				foreach (var item in gradechangerulelist)
				{
					if (item.ID < 1)
					{
						item.MallID = mallID;
						item.Creator = Identity.CMSUser.Name;
						item.CreatorID = Identity.CMSUser.ID;
						item.CreateTime = DateTime.Now;
						item.Updator = Identity.CMSUser.Name;
						item.UpdatorID = Identity.CMSUser.ID;
						item.UpdateTime = DateTime.Now;
						await gradeChangeRuleRepo.InsertAsync(item);
					}
					else
					{
						var entity = await gradeChangeRuleRepo.GetAsync(x => x.ID == item.ID);

						var oldentity = entity.ToBsonDocument();
						if (entity != null)
						{
							entity.CurrentMemberCardConfigID = item.CurrentMemberCardConfigID;
							entity.PositionMemberCardConfigID = item.PositionMemberCardConfigID;
							entity.UpGradeBonusCondition = item.UpGradeBonusCondition;
							entity.UpGradeTimeCondition = item.UpGradeTimeCondition;
							entity.DeGradeTimeCondition = item.DeGradeTimeCondition;
							entity.DeGradeBonusCondition = item.DeGradeBonusCondition;
							entity.BonusCondition = item.BonusCondition;
							entity.Updator = Identity.CMSUser.Name;
							entity.UpdatorID = Identity.CMSUser.ID;
							entity.UpdateTime = DateTime.Now;
							await gradeChangeRuleRepo.UpdateAsync(x => x.ID == item.ID, entity, oldentity);
						}
						else
						{
							success = false;
							return Json(new { success = success, err = "参数错误，不存在该数据" });
						}
					}
				}

			}
			else
			{
				await gradeChangeRuleRepo.UpdateManyAsync(x => x.MallID == mallID && x.Status == Status.Normal, t => t.Set(x => x.Status, Status.Deleted));
			}
			success = true;
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态（-1为删除状态值）
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.GradeChangeRuleEdit)]
		public async Task<JsonResult> UpdateStatusGradeChangeRule(int ID, int status)
		{
			bool success = false;
			string err = "错误，操作失败！";

			if ((status > -2 && status < 2))
			{
				var obj = await gradeChangeRuleRepo.GetAsync(x => x.ID == ID);

				if (obj != null)
				{
					await gradeChangeRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, (Status)status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
					success = true;
				}
			}

			return Json(new { success = success, err = err });
		}
		#endregion

		#region 自动升降级V2
		/// <summary>
		/// 自动升降级-列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.GradeChangeRuleList)]
		public async Task<ActionResult> GradeChangeRuleListV2(long? mallID)
		{
			if (mallID.HasValue)
			{
				var mall = await mallRepo.GetAsync(x => x.ID == mallID.Value && x.Status == Status.Normal);
				var memcardconfiglist = await memberCardConfigRepo.GetList(mallID);
				var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);

				var shopList = await shopRepo.GetListAsync(g => g.MallID == mallID.Value && g.Status == Status.Normal, includeFieldExp: p => new { p.ID, p.Name, p.Status, p.ShopCode });

				Dictionary<int, string> cardleveldict = new Dictionary<int, string>();
                Dictionary<string, string> cardleveldict_Code = new Dictionary<string, string>();
				foreach (var item in DataDict.CardLevelDict)
				{
					var memcardconfig = memcardconfiglist.Where(x => x.CardLevel == item.Key).FirstOrDefault();
					if (memcardconfig != null)
					{
						cardleveldict.Add((int)memcardconfig.ID, item.Value + " " + memcardconfig.Title);
						if (!string.IsNullOrWhiteSpace(memcardconfig.Code))
						{
							if (!cardleveldict_Code.ContainsKey(memcardconfig.Code))
							{
								cardleveldict_Code.Add(memcardconfig.Code, item.Value + " " + memcardconfig.Title);
							}
						}
					}
				}
				if (mallCardSetting != null)
				{
					if (mallCardSetting.CRMType == 1 || mallCardSetting.CRMType == 2)
					{ }
					else
					{
                        var thirdPartContext = await ThirdPartContext.GetUserHelper(mallID.Value);
						var res = await thirdPartContext.GetNewGradeChangeRuleList(mallID.Value, 0);
						if (res.Code == 1)
						{
							ViewBag.NewGradeChangeRuleList = res.Data;
                        }

						var crmMallCardSetting_res = await thirdPartContext.GetMallCardSettingAsync(mallID.Value);
						if (crmMallCardSetting_res.Code == 1)
						{
							ViewBag.crmMallCardSetting = crmMallCardSetting_res.Data;
                        }
                    }
				}



				ViewBag.shopList = shopList;
                ViewBag.cardleveldict = cardleveldict;
				ViewBag.cardleveldict_Code = cardleveldict_Code;
                ViewBag.mall = mall;
				ViewBag.mallID = mallID.Value;
				ViewBag.mallcardsetting = mallCardSetting;
			}
			return View();
		}
		/// <summary>
		/// 自动升降级-列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.GradeChangeRuleList)]
		public async Task<ActionResult> GradeChangeRuleListViewV2(long? mallid, GradeType? gradeType, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			var list = await gradeChangeRuleV2Repo.GetList(mallid, gradeType, pageIndex, pageSize);
			var count = await gradeChangeRuleV2Repo.GetCount(mallid, gradeType);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "(" + (int)gradeType.Value + ",{0})");

			var memcardconfiglist = await memberCardConfigRepo.GetList(mallid);
			Dictionary<int, string> cardleveldict = new Dictionary<int, string>();
			foreach (var item in DataDict.CardLevelDict)
			{
				var memcardconfig = memcardconfiglist.Where(x => x.CardLevel == item.Key).FirstOrDefault();
				if (memcardconfig != null)
				{
					cardleveldict.Add((int)memcardconfig.ID, item.Value + " " + memcardconfig.Title);
				}
			}
			ViewBag.cardleveldict = cardleveldict;

			ViewBag.list = list;
			ViewBag.pager = pager;
			//ViewBag.memcardconfiglist = memcardconfiglist;
			if (gradeType.HasValue && gradeType.Value == GradeType.Degrade)
			{
				return View("GradeChangeRuleListView2V2");
			}
			return View();
		}

		[HttpPost]
		[CheckPermission(PermissionList.GradeChangeRuleEdit)]
		public async Task<JsonResult> SaveGradeChangeRuleV2(long mallID, string formdata, bool iscardautoupgrade, bool iscardautodegrade, int fiscalStartMonth,int strategyType, string strategyTypeURL)
		{
			bool success = false;
			string err = string.Empty;

			var gradechangerulelist = JsonConvert.DeserializeObject<List<GradeChangeRuleV2>>(formdata, settings);

			if (gradechangerulelist != null && gradechangerulelist.Count > 0)
			{
				var memcardconfiglist = await memberCardConfigRepo.GetList(mallID);

				#region 升降级规则验证
				foreach (var item in gradechangerulelist)
				{
					var C_memcard = memcardconfiglist.Where(x => x.ID == item.CurrentMemberCardConfigID).FirstOrDefault();
					var P_memcard = memcardconfiglist.Where(x => x.ID == item.PositionMemberCardConfigID).FirstOrDefault();

					if (item.CurrentMemberCardConfigID != -1)
					{
						if (C_memcard == null || P_memcard == null)
						{
							success = false;
							return Json(new { success = success, err = "会员卡不存在！" });
						}

						if (item.GradeType == GradeType.Upgrade)
						{
							if ((int)C_memcard.CardLevel >= (int)P_memcard.CardLevel)
							{
								success = false;
								return Json(new { success = success, err = "会员卡升级后的等级必须大于升级前的等级！" });
							}
						}
						else if (item.GradeType == GradeType.Degrade)
						{
							if ((int)P_memcard.CardLevel >= (int)C_memcard.CardLevel)
							{
								success = false;
								return Json(new { success = success, err = "会员卡降级后的等级必须小于降级前的等级！" });
							}
						}
					}
					else
					{
						if (P_memcard == null)
						{
							success = false;
							return Json(new { success = success, err = "会员卡不存在！" });
						}

						if (item.GradeType == GradeType.Upgrade)
						{
							if ((int)item.CurrentMemberCardConfigID >= (int)P_memcard.CardLevel)
							{
								success = false;
								return Json(new { success = success, err = "会员卡升级后的等级必须大于升级前的等级！" });
							}

							if (memcardconfiglist != null && memcardconfiglist.Count > 0)
							{
								var minCard = memcardconfiglist.Min(t => t.CardLevel);
								if (P_memcard.CardLevel == minCard)
								{
									success = false;
									return Json(new { success = success, err = "会员卡升级后的等级必须大于最低等级！" });
								}
							}

						}
						else if (item.GradeType == GradeType.Degrade)
						{
							if ((int)P_memcard.CardLevel >= (int)C_memcard.CardLevel)
							{
								success = false;
								return Json(new { success = success, err = "会员卡降级后的等级必须小于降级前的等级！" });
							}

							var nextMemberCard = memcardconfiglist.OrderByDescending(t => t.CardLevel).FirstOrDefault(t => t.CardLevel < C_memcard.CardLevel);
							if (P_memcard.CardLevel != nextMemberCard.CardLevel)
							{
								success = false;
								return Json(new { success = success, err = "会员卡降级不能配置跨级降级！" });
							}
						}
					}

					var list_up = gradechangerulelist.Where(x => x.GradeType == GradeType.Upgrade && x.CurrentMemberCardConfigID == item.CurrentMemberCardConfigID && x.PositionMemberCardConfigID == item.PositionMemberCardConfigID);
					if (list_up.Count() >= 2)
					{
						success = false;
						return Json(new { success = success, err = "会员卡升级发生重复！" });
					}
					var list_de = gradechangerulelist.Where(x => x.GradeType == GradeType.Degrade && x.CurrentMemberCardConfigID == item.CurrentMemberCardConfigID && x.PositionMemberCardConfigID == item.PositionMemberCardConfigID);
					if (list_de.Count() >= 2)
					{
						success = false;
						return Json(new { success = success, err = "会员卡降级发生重复！" });
					}

					if (item.GradeType == GradeType.Upgrade)
					{
						UpGradeTimeCondition condTime = new UpGradeTimeCondition();
						UpGradeCondition condUp = new UpGradeCondition();
						foreach (var condition in item.GradeConditionList)
						{
							if (condTime == 0 && condUp == 0)
							{
								condTime = condition.UpGradeTimeCondition;
								condUp = condition.UpGradeCondition;
							}
							else if (condTime == condition.UpGradeTimeCondition && condUp == condition.UpGradeCondition)
							{
								success = false;
								return Json(new { success = success, err = "会员卡升级规则条件发生了重复！" });
							}
						}
					}
				}
				#endregion

				var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
				if (mallcardsetting != null)
				{
					var oldomcc = mallcardsetting.ToBsonDocument();
					mallcardsetting.IsCardAutoUpgrade = iscardautoupgrade;
					mallcardsetting.IsCardAutoDegrade = iscardautodegrade;
					mallcardsetting.StrategyType = strategyType;
					mallcardsetting.StrategyURL = strategyTypeURL;
                    mallcardsetting.FiscalStartMonth = fiscalStartMonth;
					mallcardsetting.UpdatorID = Identity.CMSUser.ID;
					mallcardsetting.Updator = Identity.CMSUser.Name;
					mallcardsetting.UpdateTime = DateTime.Now;
					await mallCardSettingRepo.UpdateAsync(x => x.MallID == mallID, mallcardsetting, oldomcc);
				}

				foreach (var item in gradechangerulelist)
				{
					if (item.ID < 1)
					{
						item.MallID = mallID;
						item.Creator = Identity.CMSUser.Name;
						item.CreatorID = Identity.CMSUser.ID;
						item.CreateTime = DateTime.Now;
						item.Updator = Identity.CMSUser.Name;
						item.UpdatorID = Identity.CMSUser.ID;
						item.UpdateTime = DateTime.Now;
						await gradeChangeRuleV2Repo.InsertAsync(item);
					}
					else
					{
						var entity = await gradeChangeRuleV2Repo.GetAsync(x => x.ID == item.ID);

						var oldentity = entity.ToBsonDocument();
						if (entity != null)
						{
							entity.CurrentMemberCardConfigID = item.CurrentMemberCardConfigID;
							entity.PositionMemberCardConfigID = item.PositionMemberCardConfigID;
							entity.GradeConditionList = item.GradeConditionList;
							entity.Updator = Identity.CMSUser.Name;
							entity.UpdatorID = Identity.CMSUser.ID;
							entity.UpdateTime = DateTime.Now;
							await gradeChangeRuleV2Repo.UpdateAsync(x => x.ID == item.ID, entity, oldentity);
						}
						else
						{
							success = false;
							return Json(new { success = success, err = "参数错误，不存在该数据" });
						}
					}
				}

			}
			else
			{
				var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
				if (mallcardsetting != null)
				{
					var oldomcc = mallcardsetting.ToBsonDocument();
					mallcardsetting.IsCardAutoUpgrade = iscardautoupgrade;
					mallcardsetting.IsCardAutoDegrade = iscardautodegrade;
					mallcardsetting.FiscalStartMonth = fiscalStartMonth;
                    mallcardsetting.StrategyType = strategyType;
                    mallcardsetting.StrategyURL = strategyTypeURL;
                    mallcardsetting.UpdatorID = Identity.CMSUser.ID;
					mallcardsetting.Updator = Identity.CMSUser.Name;
					mallcardsetting.UpdateTime = DateTime.Now;
					await mallCardSettingRepo.UpdateAsync(x => x.MallID == mallID, mallcardsetting, oldomcc);
				}

				await gradeChangeRuleV2Repo.UpdateManyAsync(x => x.MallID == mallID && x.Status == Status.Normal, t => t.Set(x => x.Status, Status.Deleted));
			}
			success = true;
			return Json(new { success = success, err = err });
		}



		[HttpPost]
		[CheckPermission(PermissionList.GradeChangeRuleEdit)]
		public async Task<JsonResult> SaveGradeChangeRule_StrategyTypeV2(long mallID, int strategyType, string strategyTypeURL)
		{
			bool success = false;
			string err = string.Empty;

			var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID);
			if (mallcardsetting != null)
			{
				var oldomcc = mallcardsetting.ToBsonDocument();
				mallcardsetting.StrategyType = strategyType;
				mallcardsetting.StrategyURL = strategyTypeURL;
				mallcardsetting.UpdatorID = Identity.CMSUser.ID;
				mallcardsetting.Updator = Identity.CMSUser.Name;
				mallcardsetting.UpdateTime = DateTime.Now;
				await mallCardSettingRepo.UpdateAsync(x => x.MallID == mallID, mallcardsetting, oldomcc);
			}

			success = true;
			return Json(new { success = success, err = err });
		}


        /// <summary>
        /// 修改规则状态（-1为删除状态值）
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
		[CheckPermission(PermissionList.GradeChangeRuleEdit)]
		public async Task<JsonResult> UpdateStatusGradeChangeRuleV2(int ID, int status)
		{
			bool success = false;
			string err = "错误，操作失败！";

			if ((status > -2 && status < 2))
			{
				var obj = await gradeChangeRuleV2Repo.GetAsync(x => x.ID == ID);

				if (obj != null)
				{
					await gradeChangeRuleV2Repo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, (Status)status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
					success = true;
					err = "成功";

                }
			}

			return Json(new { success = success, err = err });
		}
		#endregion

		#region 活跃积分规则
		/// <summary>
		/// 活跃积分规则列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.ActiveBonusRuleList)]
		public async Task<ActionResult> ActiveBonusRuleList(long? mallID)
		{
			ViewBag.cardConfigList = await memberCardConfigRepo.GetList(mallID: mallID);
			return View();
		}

		/// <summary>
		/// 活跃积分规则列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.ActiveBonusRuleList)]
		public async Task<ActionResult> ActiveBonusRuleListView(long? mallID, BonusAction? bonusAction, DateTime? expTimeStart, DateTime? expTimeEnd, long? cardConfig, long? id, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 20)
		{
			if (!mallID.HasValue)
			{
				mallID = Identity.MallID;
			}
			var activebonusrulelist = await activeBonusRuleRepo.GetList(mallID, bonusAction, expTimeStart, expTimeEnd, cardConfig, id, status, pageIndex, pageSize);
			long count = await activeBonusRuleRepo.GetCount(mallID, bonusAction, expTimeStart, expTimeEnd, cardConfig, id, status);
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			ViewBag.ActiveBonusRuleList = activebonusrulelist;
			ViewBag.pager = pager;
			var membercardconfigList = await memberCardConfigRepo.GetListByIdList(null, mallID);
			ViewBag.membercardconfigList = membercardconfigList;
			return View();
		}

		/// <summary>
		/// 编辑活跃积分规则
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.ActiveBonusRuleEdit)]
		public async Task<ActionResult> ActiveBonusRuleEdit(long? id, long? mallID)
		{
			var model = new ActiveBonusRule();
			if (id.HasValue && id.Value > 0)
			{//编辑
				model = await activeBonusRuleRepo.GetAsync(t=>t.ID== id.Value && t.MallID == mallID.Value);

			}
			var membercardconfigList = await memberCardConfigRepo.GetListByIdList(null, mallID);
			ViewBag.membercardconfigList = membercardconfigList;
			return View(model);
		}


		[HttpPost]
		[CheckPermission(PermissionList.ActiveBonusRuleEdit)]
		public async Task<JsonResult> SaveActiveBonusRule(string postData)
		{
			bool success = false;
			string err = string.Empty;
			DateTime now = DateTime.Now;
			try
			{
				var obj = JsonConvert.DeserializeObject<ActiveBonusRule>(postData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(obj.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }
                obj.UpdateTime = now;
				obj.UpdatorID = Identity.CMSUser.ID;
				obj.Updator = Identity.CMSUser.Name;
				if (obj.ID == 0)
				{//新增
					obj.MallID = Identity.MallID;
					obj.MallName = Identity.MallName;
					obj.CreateTime = now;
					obj.CreatorID = Identity.CMSUser.ID;
					obj.Creator = Identity.CMSUser.Name;


					//检测
					await activeBonusRuleRepo.InsertAsync(obj);
					success = true;
				}
				else
				{//编辑
					var entity = await activeBonusRuleRepo.GetAsync(x => x.ID == obj.ID && x.MallID == obj.MallID);
					if (entity == null)
					{
						return Json(new { success = success, err = "数据不存在！" });
					}
					var oldomcc = entity.ToBsonDocument();
					obj.Status = entity.Status;
					await activeBonusRuleRepo.UpdateAsync(x => x.ID == obj.ID, obj, oldomcc);
					success = true;
				}
			}
			catch (Exception ex)
			{
				success = false; err = "操作失败，请重试！";
			}

			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态（-1为删除状态值）
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.ActiveBonusRuleEdit)]
		public async Task<JsonResult> ChangeDeleteStatus(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";

			var obj = await activeBonusRuleRepo.GetAsync(x => x.ID == ID && x.MallID == mallID.Value);

			if (obj != null)
			{
				await activeBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.ActiveBonusRuleEdit)]
		public async Task<JsonResult> ChangeEnabledStatus(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";

			var obj = await activeBonusRuleRepo.GetAsync(x => x.ID == ID && x.MallID == mallID.Value);

			if (obj != null)
			{
				await activeBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.ActiveBonusRuleEdit)]
		public async Task<JsonResult> ChangeDisabledStatus(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";

			var obj = await activeBonusRuleRepo.GetAsync(x => x.ID == ID && x.MallID == mallID.Value);

			if (obj != null)
			{
				await activeBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}
			return Json(new { success = success, err = err });
		}


		#endregion

		#region 消费积分活动规则
		/// <summary>
		/// 消费积分活动规则
		/// </summary>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleList)]
		public async Task<ActionResult> MBonusActivityRuleList()
		{
			List<MallCategory> MallCategoryList = new List<MallCategory>();
			var mall = await mallRepo.GetAsync(Identity.MallID);
			#region 获取商场业态
			if (mall != null)//独有业态
			{
				MallCategoryList = await mallCategoryRepo.GetList(mallID: Identity.MallID, parentID: 0);
			}
			#endregion

			ViewBag.MallCategoryList = MallCategoryList;
			ViewBag.cardConfigList = await memberCardConfigRepo.GetList(mallID: Identity.MallID);
			return View();
		}

		/// <summary>
		/// 消费积分活动规则列表
		/// </summary>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleList)]
		public async Task<ActionResult> MBonusActivityRuleListView(long? mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? ShopID, long? cardConfig, string RuleName, long? id, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 20)
		{
			var model = await mBonusActivityRuleRepo.GetList(mallID, RuleLevel, divCategory, ShopID, cardConfig, RuleName, id, status, pageIndex, pageSize);
			List<long> categoryIDList = new List<long>();
			List<long> shopIDList = new List<long>();
			List<long> cardIDList = new List<long>();

			//业态id vs name
			model.ForEach(t =>
			{
				if (t.MallCategoryIDList != null)
					categoryIDList.AddRange(t.MallCategoryIDList);
			});
			//var categoryDict = MallCategoryBLL.GetListByIds(categoryIDList).ToDictionary(k => k.ID);
			var categoryList = await mallCategoryRepo.GetListByIds(categoryIDList);

			//商户id vs name
			model.ForEach(t =>
			{
				if (t.ShopIDList != null)
					shopIDList.AddRange(t.ShopIDList);
			});
			//var shopDict = ShopBLL.GetListByIds(shopIDList).ToDictionary(k => k.ID);
			var shopList = await shopRepo.GetListByIds(shopIDList);

			//会员卡id vs name
			model.ForEach(t =>
			{
				if (t.MemberCardConfigIDList != null)
				{
					cardIDList.AddRange(t.MemberCardConfigIDList);
				}
			});
			//var cardDict = MemberCardConfigBLL.GetListByIds(cardIDList).ToDictionary(k => k.ID);
			var cardList = await memberCardConfigRepo.GetListByIds(cardIDList);


			var exDatas = new Dictionary<long, ViewModel.MBonusRuleViewModel>();
			if (model != null)
			{
				model.ForEach(t =>
				{
					string categoryStr = "";//业态
					string shopStr = "";    //商户
					string cardStr = "";    //会员卡

					switch (t.RuleLevel)
					{
						case MBonusRuleLevel.Mall:
							categoryStr = "全部业态";
							shopStr = "全部商户";
							break;
						case MBonusRuleLevel.Commercial:
							if (t.MallCategoryIDList != null)
							{
								var cg = categoryList.Where(k => t.MallCategoryIDList.Contains(k.ID)).Select(y => y.Name).ToList();
								foreach (var x in cg)
								{
									categoryStr += x + "，";
								}
								if (categoryStr != "")
								{
									categoryStr = categoryStr.Substring(0, categoryStr.Length - 1);
								}
							}
							shopStr = "全部商户";
							break;
						case MBonusRuleLevel.Shop:
							categoryStr = "";
							if (t.ShopIDList != null)
							{
								var sh = shopList.Where(k => t.ShopIDList.Contains(k.ID)).Select(y => y.Name).ToList();
								foreach (var x in sh)
								{
									shopStr += x + "，";
								}
								if (shopStr != "")
								{
									shopStr = shopStr.Substring(0, shopStr.Length - 1);
								}
							}
							break;
						default:
							break;
					}

					//会员卡
					if (t.MemberCardConfigIDList != null)
					{
						var cd = cardList.Where(k => t.MemberCardConfigIDList.Contains(k.ID)).ToList();
						foreach (var x in cd)
						{
							cardStr += x.Title + "，";
						}
						if (cardStr != "")
						{
							cardStr = cardStr.Substring(0, cardStr.Length - 1);
						}
					}
					exDatas.Add(t.ID, new ViewModel.MBonusRuleViewModel(categoryStr, shopStr, cardStr));
				});
			}

			ViewBag.exDatas = exDatas;
			return View(model);
		}

		/// <summary>
		/// 编辑消费积分规则
		/// </summary>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<ActionResult> MBonusActivityRuleEdit(long? id, long? copyid)
		{
			var model = new MBonusActivityRule();
			//var cardList = new List<MemberCardConfig>();
			if (id.HasValue && id.Value > 0)
			{//编辑
				model = await mBonusActivityRuleRepo.GetAsync(id.Value);
			}
			else
			{
				if (copyid.HasValue)
				{
					var copyModel = await mBonusActivityRuleRepo.GetAsync(copyid.Value);
					if (copyModel != null)
					{
						model.Multiple = copyModel.Multiple;
						model.EnjoyAlone = copyModel.EnjoyAlone;
					}

				}
			}
			return View(model);
		}

		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<JsonResult> SaveMBonusActivityRule(string postData)
		{
			bool success = false;
			string err = string.Empty;
			DateTime now = DateTime.Now;
			try
			{
				var obj = JsonConvert.DeserializeObject<MBonusActivityRule>(postData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(obj.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }

                if (obj.ID == 0)
				{//新增
					obj.MallID = Identity.MallID;
					obj.MallName = Identity.MallName;
					obj.CreateTime = now;
					obj.CreatorID = Identity.CMSUser.ID;
					obj.Creator = Identity.CMSUser.Name;
					obj.UpdateTime = now;
					obj.UpdatorID = Identity.CMSUser.ID;
					obj.Updator = Identity.CMSUser.Name;

					//检测
					await mBonusActivityRuleRepo.InsertAsync(obj);
					success = true;
				}
				else
				{//编辑
					var orgin = await mBonusActivityRuleRepo.GetAsync(obj.ID);
					if (orgin != null)
					{
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(orgin.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var update = MBonusActivityRuleRepo.Update.Set(x => x.EnjoyAlone, obj.EnjoyAlone).
							Set(x => x.RuleName, obj.RuleName).
							Set(x => x.StartTime, obj.StartTime).
							Set(x => x.EndTime, obj.EndTime).
							Set(x => x.Multiple, obj.Multiple).
							Set(x => x.MemberCardConfigIDList, obj.MemberCardConfigIDList).
							Set(x => x.MallCategoryIDList, obj.MallCategoryIDList).
							Set(x => x.ShopIDList, obj.ShopIDList).
							Set(x => x.ISBirthDay, obj.ISBirthDay).
							Set(x => x.Weight, obj.Weight).
							Set(x => x.BirthDayType, obj.BirthDayType).
							//Set(x => x.Status, obj.Status).
							Set(x => x.UpdateTime, now).
							Set(x => x.UpdatorID, Identity.CMSUser.ID).
							Set(x => x.Updator, Identity.CMSUser.Name);

						await mBonusActivityRuleRepo.FindOneAndUpdateAsync(x => x.ID == orgin.ID, update, orgin.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
						success = true;
					}
					else
					{
						success = false; err = "操作失败，找不到规则：" + obj.ID.ToString() + "！";
					}
				}
			}
			catch (Exception ex)
			{
				success = false; err = "操作失败，请重试！";
			}

			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<JsonResult> ChangeDeleteStatus_MAR(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";

			var obj = await mBonusActivityRuleRepo.GetAsync(t=>t.ID== ID && t.MallID == mallID.Value);

			if (obj != null)
			{
				await mBonusActivityRuleRepo.FindOneAndUpdateAsync(x => x.ID == ID, MBonusActivityRuleRepo.Update.Set("Status", Status.Deleted), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<JsonResult> ChangeEnabledStatus_MAR(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";

			var obj = await mBonusActivityRuleRepo.GetAsync(t => t.ID == ID && t.MallID == mallID.Value);

			if (obj != null)
			{
				await mBonusActivityRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}
			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<JsonResult> ChangeDisabledStatus_MAR(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";

			var obj = await mBonusActivityRuleRepo.GetAsync(t => t.ID == ID && t.MallID == mallID.Value);

			if (obj != null)
			{
				await mBonusActivityRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}
			return Json(new { success = success, err = err });
		}


		#region 积分规则所用到的会员卡、业态、商户
		/// <summary>
		/// 动态生成积分规则的会员卡列表
		/// </summary>
		/// <param name="selCardIDs">当前所选会员卡类型</param>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<ActionResult> MBonusActivityRuleCardList(long? id, long mallID, MBonusRuleLevel? ruleLevel)
		{
			var model = new MBonusActivityRule();
			var cardList = new List<MemberCardConfig>();
			if (id.HasValue && id.Value > 0)
			{//编辑。调用场景：编辑规则初始化时（编辑时不能变更层级，因此不需要根据变更刷新会员卡）
				model = await mBonusActivityRuleRepo.GetAsync(id.Value);
				if (model != null)
				{
					cardList = await memberBusiness.GetMBonusActivityRuleCardList(model.ID, mallID, model.RuleLevel);
				}
			}
			else
			{
				//新增未选择任何层级时，会员卡列表为空。调用场景：新增规则初始化时/新增规则变更层级时
				if (ruleLevel.HasValue)
				{
					cardList = await memberBusiness.GetMBonusActivityRuleCardList(null, mallID, ruleLevel.Value);
				}
			}

			ViewBag.cardConfigList = cardList;
			return View(model);
		}

		/// <summary>
		/// 动态生成积分规则的业态列表
		/// </summary>
		/// <param name="selCardIDs">当前所选会员卡类型</param>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<ActionResult> MBonusActivityRuleCategoryList(long? id, long mallID, List<long> selCardIDs)
		{
			//新增时，选中业态层级后；/变更所选会员卡时；
			//编辑业态层级规则时，初始化进入时/变更所选会员卡时；
			var model = new MBonusActivityRule();
			if (id.HasValue && id.Value > 0)
			{
				model = await mBonusActivityRuleRepo.GetAsync(id.Value);
			}
			ViewBag.MallCategoryList = await memberBusiness.GetMBonusActivityRuleCategoryList(id, mallID, selCardIDs);
			return View(model);
		}

		/// <summary>
		/// 动态生成积分规则的商户列表
		/// </summary>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusActivityRuleEdit)]
		public async Task<JsonResult> MBonusActivityRuleShopList(long? id, long mallID, List<long> selCardIDs)
		{
			string myShopIDs = "";
			if (mallID > 0)
			{
				Mc.Mall.Entity.Mall mall = await mallRepo.GetAsync(mallID);

				if (mall != null)
				{
					List<Mc.Mall.Entity.Shop> list = new List<Mc.Mall.Entity.Shop>();
					if (selCardIDs != null && selCardIDs.Count > 0)
					{
						list = await shopRepo.GetShopList(mallID, null);

						#region 排除已配置规则的商户，不排除自身选择的商户（会员卡与商户对）
						var allSetted = await mBonusActivityRuleRepo.GetListByCards(mallID, selCardIDs);
						var setted = allSetted.Where(t => id.HasValue ? t.ID != id.Value : true).ToList();
						if (id.HasValue && id.Value > 0)
						{
							var my = allSetted.FirstOrDefault(t => t.ID == id.Value);
							if (my != null)
							{
								my.ShopIDList.ForEach(t => myShopIDs += t.ToString() + ",");
								if (myShopIDs.Length > 0)
								{
									myShopIDs = myShopIDs.Substring(0, myShopIDs.Length - 1);
								}
							}
						}

						setted.ForEach(t =>
						{
							if (t.ShopIDList != null && t.ShopIDList.Count > 0)
							{
								list.RemoveAll(x => t.ShopIDList.Contains(x.ID));
							}
						});
						#endregion
					}

					//判断业态数据是否为独有业态和商户数据是否存在
					if (list != null)
					{
						#region 独有业态

						List<MallCommercialTypeViewModel> MCList = new List<MallCommercialTypeViewModel>();
						List<ShopViewModel> SList = new List<ShopViewModel>();
						//通过一级业态ID分组
						var query = list.GroupBy(p => p.CommercialTypeID);

						//循环取得分组后的业态数据
						foreach (var item in query)
						{
							MCList.Add(new MallCommercialTypeViewModel() { ID = item.ToList()[0].CommercialTypeID, ParentId = 0, Name = item.ToList()[0].CommercialTypeName });
						}
						//循环生成传输实体
						foreach (var item in list)
						{
							SList.Add(new ShopViewModel() { ID = item.ID, Name = item.Name, Logo = item.Logo, MCT = new MallCommercialTypeViewModel() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 } });
						}

						return Json(new { success = true, data = SList, data2 = MCList, HaveCustCommercial = true, data3 = myShopIDs });

						#endregion
					}

					else
					{
						return Json(new { success = false, data = "无数据" });
					}
				}
				else
				{
					return Json(new { success = false, data = "商场ID错误" });
				}
			}
			else
			{
				return Json(new { success = false, data = "商场ID错误" });
			}
		}
		#endregion
		#endregion

		#region 消费积分规则
		/// <summary>
		/// 消费积分规则列表
		/// </summary>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleList)]
		public async Task<ActionResult> MBonusRuleList()
		{
			List<MallCategory> MallCategoryList = new List<MallCategory>();
			var mall = await mallRepo.GetAsync(Identity.MallID);
			#region 获取商场业态
			if (mall != null)//独有业态
			{
				MallCategoryList = await mallCategoryRepo.GetList(mallID: Identity.MallID, parentID: 0);
			}
			#endregion

			ViewBag.MallCategoryList = MallCategoryList;
			ViewBag.cardConfigList = await memberCardConfigRepo.GetList(mallID: Identity.MallID);
			return View();
		}

		/// <summary>
		/// 消费积分规则列表
		/// </summary>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleList)]
		public async Task<ActionResult> MBonusRuleListView(long mallID, MBonusRuleLevel? RuleLevel, long? divCategory, long? ShopID, long? cardConfig, string RuleName, long? id, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 20)
		{
			var model = await mBonusRuleRepo.GetList(mallID, RuleLevel, divCategory, ShopID, cardConfig, RuleName, id, status, pageIndex, pageSize);
			List<long> categoryIDList = new List<long>();
			List<long> shopIDList = new List<long>();
			List<long> cardIDList = new List<long>();

			//业态id vs name
			model.ForEach(t =>
			{
				if (t.MallCategoryIDList != null)
					categoryIDList.AddRange(t.MallCategoryIDList);
			});
			//var categoryDict = MallCategoryBLL.GetListByIds(categoryIDList).ToDictionary(k => k.ID);
			var categoryList = await mallCategoryRepo.GetListByIds(categoryIDList);

			//商户id vs name
			model.ForEach(t =>
			{
				if (t.ShopIDList != null)
					shopIDList.AddRange(t.ShopIDList);
			});
			//var shopDict = ShopBLL.GetListByIds(shopIDList).ToDictionary(k => k.ID);
			var shopList = await shopRepo.GetListByIds(shopIDList);

			//会员卡id vs name
			model.ForEach(t =>
			{
				if (t.MemberCardMBonusRuleList != null)
				{
					var memberCardConfigIDList = t.MemberCardMBonusRuleList.Select(x => x.MemberCardConfigID).ToList();
					cardIDList.AddRange(memberCardConfigIDList);
				}
			});
			//var cardDict = MemberCardConfigBLL.GetListByIds(cardIDList).ToDictionary(k => k.ID);
			var cardList = await memberCardConfigRepo.GetListByIds(cardIDList);


			var exDatas = new Dictionary<long, MBonusRuleViewModel>();
			if (model != null)
			{
				model.ForEach(t =>
				{
					string categoryStr = "";//业态
					string shopStr = "";    //商户
					string cardStr = "";    //会员卡
					List<string> ruleItems = new List<string>();    //规则明细

					switch (t.RuleLevel)
					{
						case MBonusRuleLevel.Mall:
							categoryStr = "全部业态";
							shopStr = "全部商户";
							break;
						case MBonusRuleLevel.Commercial:
							if (t.MallCategoryIDList != null)
							{
								var cg = categoryList.Where(k => t.MallCategoryIDList.Contains(k.ID)).Select(y => y.Name).ToList();
								foreach (var x in cg)
								{
									categoryStr += x + "，";
								}
								if (categoryStr != "")
								{
									categoryStr = categoryStr.Substring(0, categoryStr.Length - 1);
								}
							}
							shopStr = "全部商户";
							break;
						case MBonusRuleLevel.Shop:
							categoryStr = "";
							if (t.ShopIDList != null)
							{
								var sh = shopList.Where(k => t.ShopIDList.Contains(k.ID)).Select(y => y.Name).ToList();
								foreach (var x in sh)
								{
									shopStr += x + "，";
								}
								if (shopStr != "")
								{
									shopStr = shopStr.Substring(0, shopStr.Length - 1);
								}
							}
							break;
						default:
							break;
					}

					//会员卡
					if (t.MemberCardMBonusRuleList != null)
					{
						var memberCardConfigIDList = t.MemberCardMBonusRuleList.Select(x => x.MemberCardConfigID).ToList();
						var cd = cardList.Where(k => memberCardConfigIDList.Contains(k.ID)).ToList();
						foreach (var x in cd)
						{
							var multiple = t.MemberCardMBonusRuleList.Where(y => y.MemberCardConfigID == x.ID).Select(y => y.Multiple).FirstOrDefault();
							cardStr += x.Title + "(" + multiple + "倍)，";
						}
						if (cardStr != "")
						{
							cardStr = cardStr.Substring(0, cardStr.Length - 1);
						}
					}

					//换算规则
					string formatString = "单笔 {0} ~ {1}元，每 {2}元 → {3}积分";
					string formatStringMax = "单笔 {0} 元以上，每 {2}元 → {3}积分";
					string formatStringSimple = "每 {2}元 → {3}积分";
					Func<double?, double?, double, double, string> funcGetRuleString = (BeginTotalAmount, EndTotalAmount, Unit, Bonus) =>
					{
						string aFormatString = "";
						if (t.IsSimpleRuleMode)
						{
							aFormatString = formatStringSimple;
						}
						else
						{
							if (EndTotalAmount == 99999999)//无穷大
							{
								aFormatString = formatStringMax;
							}
							else
							{
								aFormatString = formatString;
							}
						}
						return string.Format(aFormatString, BeginTotalAmount, EndTotalAmount, Unit, Bonus);
					};

					ruleItems = t.RuleItemList.Select(x => funcGetRuleString(x.BeginTotalAmount, x.EndTotalAmount, x.Unit, x.Bonus)).ToList();

					exDatas.Add(t.ID, new MBonusRuleViewModel(categoryStr, shopStr, cardStr, ruleItems));
				});
			}

			ViewBag.exDatas = exDatas;
			return View(model);
		}

		/// <summary>
		/// 编辑消费积分规则
		/// </summary>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<ActionResult> MBonusRuleEdit(long? id, long? copyid)
		{
			var model = new MBonusRule();
			//var cardList = new List<MemberCardConfig>();
			if (id.HasValue && id.Value > 0)
			{//编辑
				model = await mBonusRuleRepo.GetAsync(id.Value);
				//cardList = MBonusRuleCardList(model.ID, model.RuleLevel);
			}
			else
			{
				//新增未选择任何层级，因此会员卡列表为空
				if (copyid.HasValue)
				{
					var copyModel = await mBonusRuleRepo.GetAsync(copyid.Value);
					if (copyModel != null)
					{
						model.IsSimpleRuleMode = copyModel.IsSimpleRuleMode;
						model.RuleItemList = copyModel.RuleItemList;
					}

				}
			}

			//ViewBag.cardConfigList = cardList;

			return View(model);
		}

		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<JsonResult> SaveMBonusRule(string postData)
		{
			bool success = false;
			string err = string.Empty;
			DateTime now = DateTime.Now;
			try
			{
				var obj = JsonConvert.DeserializeObject<MBonusRule>(postData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(obj.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }

                if (obj.ID == 0)
				{//新增
					obj.MallID = Identity.MallID;
					obj.MallName = Identity.MallName;
					obj.CreateTime = now;
					obj.CreatorID = Identity.CMSUser.ID;
					obj.Creator = Identity.CMSUser.Name;
					obj.UpdateTime = now;
					obj.UpdatorID = Identity.CMSUser.ID;
					obj.Updator = Identity.CMSUser.Name;

					//检测
					await mBonusRuleRepo.InsertAsync(obj);
					success = true;
				}
				else
				{//编辑
					var orgin = await mBonusRuleRepo.GetAsync(obj.ID);
					if (orgin != null)
					{
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(orgin.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var update = MBonusRuleRepo.Update.Set(x => x.IsSimpleRuleMode, obj.IsSimpleRuleMode).
							Set(x => x.RuleName, obj.RuleName).
							Set(x => x.EffectiveTime, obj.EffectiveTime).
							Set(x => x.ComputingMode, obj.ComputingMode).
							Set(x => x.MemberCardMBonusRuleList, obj.MemberCardMBonusRuleList).
							Set(x => x.MallCategoryIDList, obj.MallCategoryIDList).
							Set(x => x.ShopIDList, obj.ShopIDList).
							Set(x => x.RuleItemList, obj.RuleItemList).

							Set(x => x.UpdateTime, now).
							Set(x => x.UpdatorID, Identity.CMSUser.ID).
							Set(x => x.Updator, Identity.CMSUser.Name);
						await mBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == orgin.ID, update, orgin.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
						success = true;
					}
					else
					{
						success = false; err = "操作失败，找不到规则：" + obj.ID.ToString() + "！";
					}
				}
			}
			catch (Exception ex)
			{
				success = false; err = "操作失败，请重试！";
			}

			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态（-1为删除状态值）
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<JsonResult> ChangeDeleteStatus_MR(int ID,long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";
			var obj = await mBonusRuleRepo.GetAsync(t=>t.ID==ID && t.MallID == mallID.Value);

			if (obj != null)
			{
				await mBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == ID, MBonusRuleRepo.Update.Set("Status", Status.Deleted), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}

			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<JsonResult> ChangeEnabledStatus_MR(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";
			var obj = await mBonusRuleRepo.GetAsync(t => t.ID == ID && t.MallID == mallID.Value);

			if (obj != null)
			{
				await mBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}

			return Json(new { success = success, err = err });
		}

		/// <summary>
		/// 修改规则状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<JsonResult> ChangeDisabledStatus_MR(int ID, long? mallID)
		{
			bool success = false;
			string err = "错误，操作失败！";
			var obj = await mBonusRuleRepo.GetAsync(t => t.ID == ID && t.MallID == mallID.Value);

			if (obj != null)
			{
				await mBonusRuleRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
				success = true;
			}

			return Json(new { success = success, err = err });
		}

		#region 积分规则所用到的会员卡、业态、商户
		/// <summary>
		/// 动态生成积分规则的会员卡列表
		/// </summary>
		/// <param name="selCardIDs">当前所选会员卡类型</param>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<ActionResult> MBonusRuleCardList(long? id, long mallID, MBonusRuleLevel? ruleLevel)
		{
			var model = new MBonusRule();
			var cardList = new List<MemberCardConfig>();
			if (id.HasValue && id.Value > 0)
			{//编辑。调用场景：编辑规则初始化时（编辑时不能变更层级，因此不需要根据变更刷新会员卡）
				model = await mBonusRuleRepo.GetAsync(t=>t.ID==id.Value && t.MallID == mallID);
				if (model != null)
				{
					cardList = await memberBusiness.GetMBonusRuleCardList(model.ID, mallID, model.RuleLevel);
				}
			}
			else
			{
				//新增未选择任何层级时，会员卡列表为空。调用场景：新增规则初始化时/新增规则变更层级时
				if (ruleLevel.HasValue)
				{
					cardList = await memberBusiness.GetMBonusRuleCardList(null, mallID, ruleLevel.Value);
				}
			}

			ViewBag.cardConfigList = cardList;
			return View(model);
		}

		/// <summary>
		/// 动态生成积分规则的业态列表
		/// </summary>
		/// <param name="selCardIDs">当前所选会员卡类型</param>
		/// <returns></returns>
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<ActionResult> MBonusRuleCategoryList(long? id, long mallID, List<long> selCardIDs)
		{
			//新增时，选中业态层级后；/变更所选会员卡时；
			//编辑业态层级规则时，初始化进入时/变更所选会员卡时；
			var model = new MBonusRule();
			if (id.HasValue && id.Value > 0)
			{
				model = await mBonusRuleRepo.GetAsync(t => t.ID == id.Value && t.MallID == mallID);
			}
			ViewBag.MallCategoryList = await memberBusiness.GetMBonusRuleCategoryList(id, mallID, selCardIDs);
			return View(model);
		}

		/// <summary>
		/// 动态生成积分规则的商户列表
		/// 主要代码来源：ShopController/GetByMallId
		/// </summary>
		/// <returns></returns>
		[HttpPost]
		//[ThirdCrm]
		[CheckPermission(PermissionList.MBonusRuleEdit)]
		public async Task<JsonResult> MBonusRuleShopList(long? id, long mallID, List<long> selCardIDs)
		{
			string myShopIDs = "";
			if (mallID > 0)
			{
				var mall = await mallRepo.GetAsync(mallID);

				if (mall != null)
				{
					List<Shop> list = new List<Shop>();
					if (selCardIDs != null && selCardIDs.Count > 0)
					{
						list = await shopRepo.GetShopList(mallID, null);

						#region 排除已配置规则的商户，不排除自身选择的商户（会员卡与商户对）
						var allSetted = await mBonusRuleRepo.GetListByCards(mallID, selCardIDs);
						var setted = allSetted.Where(t => id.HasValue ? t.ID != id.Value : true).ToList();
						if (id.HasValue && id.Value > 0)
						{
							var my = allSetted.FirstOrDefault(t => t.ID == id.Value);
							if (my != null)
							{
								my.ShopIDList.ForEach(t => myShopIDs += t.ToString() + ",");
								if (myShopIDs.Length > 0)
								{
									myShopIDs = myShopIDs.Substring(0, myShopIDs.Length - 1);
								}
							}
						}

						setted.ForEach(t =>
						{
							if (t.ShopIDList != null && t.ShopIDList.Count > 0)
							{
								list.RemoveAll(x => t.ShopIDList.Contains(x.ID));
							}
						});
						#endregion
					}

					//判断业态数据是否为独有业态和商户数据是否存在

					#region 独有业态

					List<MallCommercialTypeViewModel> MCList = new List<MallCommercialTypeViewModel>();
					List<ShopViewModel> SList = new List<ShopViewModel>();
					//通过一级业态ID分组
					var query = list.GroupBy(p => p.CommercialTypeID);

					//循环取得分组后的业态数据
					foreach (var item in query)
					{
						MCList.Add(new MallCommercialTypeViewModel() { ID = item.ToList()[0].CommercialTypeID, ParentId = 0, Name = item.ToList()[0].CommercialTypeName });
					}
					//循环生成传输实体
					foreach (var item in list)
					{
						SList.Add(new ShopViewModel() { ID = item.ID, Name = item.Name, Logo = item.Logo, MCT = new MallCommercialTypeViewModel() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 } });
					}

					return Json(new { success = true, data = SList, data2 = MCList, data3 = myShopIDs });

					#endregion

				}
				else
				{
					return Json(new { success = false, data = "商场ID错误" });
				}
			}
			else
			{
				return Json(new { success = false, data = "商场ID错误" });
			}
		}
		#endregion
		#endregion

		#region 线下会员列表
		/// <summary>
		/// 用户列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.OffLineUserList)]
		public ActionResult OffLineUserList()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 猫酷会员-数据列表
		/// </summary>
		/// <param name="shopId"></param>
		/// <param name="jsFunc"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.OffLineUserList)]
		public async Task<ActionResult> OffLineUserListView(long? mallid, string userName, string cardno, string mobile, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			var list = await offLineMallCardRepo.GetList(mallid, userName, cardno, mobile, pageIndex, pageSize);
			var count = await offLineMallCardRepo.GetCount(mallid, userName, cardno, mobile);
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			ViewBag.list = list;
			ViewBag.pager = pager;
			return View();
		}

		[CheckPermission(PermissionList.OffLineUserEdit)]
		public ActionResult Excel(long mallid)
		{
			ViewBag.MallID = mallid;

			return View();
		}
		public ActionResult ExcelUserAndMallcard(long mallid)
		{
			ViewBag.MallID = mallid;

			return View();
		}
		#endregion

		#region 异步开卡列表
		/// <summary>
		/// 异步开卡列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.AddMemberList)]
		[HenLongThirdCrm]
		public ActionResult AddMemberList()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		[CheckPermission(PermissionList.AddMemberList)]
		[HenLongThirdCrm]
		public async Task<ActionResult> AddMemberListView(long? mallid, long? uid, string mobile, SyncState? syncstate, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}

			Tuple<List<Entity.CRMSync.AddMember>, long> data = null;
			bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_AddMember"]);
			//int openEs = AppSettingsConfig.EsData_AddMember;
			if (openEs)
			{
				data = await addMemberRepoEs.GetList(mallid, uid, mobile, syncstate, pageIndex, pageSize);
			}
			else
			{
				data = await addMemberRepo.GetTupleList(mallid, uid, mobile, syncstate, pageIndex, pageSize);
			}
			var list = data.Item1;
			var count = (int)data.Item2;

			//var list = await addMemberRepo.GetList(mallid, uid, mobile, syncstate, pageIndex, pageSize);
			//var count = await addMemberRepo.GetCount(mallid, uid, mobile, syncstate);
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			ViewBag.list = list;
			ViewBag.pager = pager;
			//获取CMSUser信息
			//var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
			var cmsUser = Identity.CMSUser;
			ViewBag.CMSUser = cmsUser;
			return View();
		}

		[CheckPermission(PermissionList.AddMemberEdit)]
		[HenLongThirdCrm]
		public async Task<JsonResult> UpdateStatus(long mallid, string ids)
		{
			if (string.IsNullOrEmpty(ids))
			{
				return JsonResult(new { success = false, err = "请选择数据" });
			}

			var mall = await mallRepo.GetAsync(x => x.ID == mallid);
			if (mall == null)
			{
				return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
			}
			try
			{
				var idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();

				await addMemberRepo.UpdateManyAsync(x => idlist.Contains(x.ID), t => t.Set(x => x.SyncState, SyncState.Processing).Set(x => x.SyncTimes, 0).Set(x => x.LockSate, 0).Set(x => x.StartTime, DateTime.Now));
			}
			catch (Exception)
			{
				return JsonResult(new { success = false, err = "发生错误，请重试！" });
			}

			return JsonResult(new { success = true, err = "" });
		}

		/// <summary>
		/// 修改状态
		/// </summary>
		/// <param name="userID"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.AddMemberEdit)]
		[HenLongThirdCrm]
		public async Task<JsonResult> ChangeDeleteStatus_AddMem(long mallID, string ids)
		{
			bool success = false;
			string err = "错误，操作失败！";

			if (string.IsNullOrEmpty(ids))
			{
				return JsonResult(new { success = false, err = "请选择数据" });
			}

			var mall = await mallRepo.GetAsync(x => x.ID == mallID);
			if (mall == null)
			{
				return JsonResult(new { success = false, err = "参数错误，不存在此商场" });
			}
			try
			{
				var idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();

				await addMemberRepo.UpdateManyAsync(x => idlist.Contains(x.ID), AddMemberRepo.Update.Set("Status", Status.Deleted));
			}
			catch (Exception)
			{
				return JsonResult(new { success = false, err = "操作失败，请重试！" });
			}

			return JsonResult(new { success = true, err = "" });
		}
		#endregion

		#region 用户手机号变更记录
		/// <summary>
		/// 更换手机号
		/// </summary>
		/// <param name="mallid"></param>
		/// <param name="userid"></param>
		/// <param name="layout"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.ChangeMobileHistoryEdit)]
		//[HenLongThirdCrm]
		public async Task<ActionResult> ChangeMobileHistory(long mallid, long userid, int layout = 0)
		{
			mallid = mallid == 0 ? Identity.MallID : mallid;
			var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
			if (projectconfig != null)
			{
				var user = await userRepo.GetAsync(x => x.ID == userid && x.ProjectType == projectconfig.ID, t => new { t.Mobile });
				if (user != null)
				{
					ViewBag.mobile = user.Mobile;
				}
				ViewBag.mallID = mallid;
				ViewBag.userid = userid;
				ViewBag.layout = layout;

                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == Identity.MallID);
                ViewBag.mallConfig = mallConfig;
                if (mallConfig != null && mallConfig.IsInternationalMobileNumber)
                {
                    var internationalMobileCodeList = await internationalMobileCodeRepo.GetAll();
                    ViewBag.internationalMobileCodeList = internationalMobileCodeList;
                }
            }
			return View();
		}

		/// <summary>
		/// 手机号变更记录列表
		/// </summary>
		/// <param name="mallid"></param>
		/// <param name="userid"></param>
		/// <param name="jsFunc"></param>
		/// <param name="layout"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.ChangeMobileHistoryList)]
		//[HenLongThirdCrm]
		public async Task<ActionResult> ChangeMobileHistoryListView(long mallid, long userid, string jsFunc, int layout = 0, int pageIndex = 1, int pageSize = 10)
		{
			mallid = mallid == 0 ? Identity.MallID : mallid;
			var list = await changeMobileHistoryRepo.GetList(mallid, userid, pageIndex, pageSize);
			var count = await changeMobileHistoryRepo.GetCount(mallid, userid);
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			ViewBag.list = list;
			ViewBag.pager = pager;
			ViewBag.layout = layout;
			return View();
		}

		[HttpPost]
		[CheckPermission(PermissionList.ChangeMobileHistoryEdit,PermissionList.MemberServiceDeskOp)]
		//[HenLongThirdCrm]
		public async Task<JsonResult> PostSendCode(long MallID, long UserID, string NewMobile)
		{
			if (!string.IsNullOrEmpty(NewMobile))
			{
				Service.ContractModel.ChangeUserMobileRequest request = new Service.ContractModel.ChangeUserMobileRequest
				{
					MallID = MallID,
					UID = UserID,
					Mobile = NewMobile,
					Updator = Identity.CMSUser.Updator,
					UpdatorID = Identity.CMSUser.UpdatorID
				};
				var response = await ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(request);
				if (response != null)
				{
					if (response.Code == 1)
					{
						Service.ContractModel.SendSMSCodeRequest request1 = new Service.ContractModel.SendSMSCodeRequest
						{
							MallID = MallID,
							Mobile = NewMobile,
							GraphicType = 1,
							Scene = MobileType.UpdatePhone,
							SMSType = SMSType.ChangeMobile
						};
						var response1 = await ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(request1);
						if (response1 != null)
						{
							if (response1.Code == 1)
							{
								return Json(new { success = true, err = "" });
							}
							else
							{
								return Json(new { success = false, err = response1.Message });
							}
						}
						else
						{
							return Json(new { success = false, err = "操作失败，请重试！" });
						}
					}
					else
					{
						return Json(new { success = false, err = response.Message });
					}
				}
				else
				{
					return Json(new { success = false, err = "操作失败，请重试！" });
				}
			}
			else
			{
				return Json(new { success = false, err = "手机号不能为空！" });
			}
		}

		[HttpPost]
		[CheckPermission(PermissionList.ChangeMobileHistoryEdit,PermissionList.MemberServiceDeskOp)]
		//[HenLongThirdCrm]
		public async Task<JsonResult> PostChangeMobile(long MallID, long UserID, string NewMobile, string VCode)
		{
			if (!string.IsNullOrEmpty(NewMobile))
			{
				//var mconfig = await mallConfigRepo.GetAsync(x => x.MallID == MallID, t => new { t.IsAllowChangeMobile });
				//if (mconfig == null || (mconfig != null && !mconfig.IsAllowChangeMobile))
				//{
				//    return Json(new { success = false, err = "暂不支持更换手机号，如需更换手机号，请先打开允许更换手机号的开关！" });
				//}
				Service.ContractModel.ChangeUserMobileRequest request = new Service.ContractModel.ChangeUserMobileRequest
				{
					MallID = MallID,
					UID = UserID,
					Mobile = NewMobile,
					Updator = Identity.CMSUser.Name,
					UpdatorID = Identity.CMSUser.ID
				};
				var response = await ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(request);
				if (response != null)
				{
					if (response.Code == 1)
					{
						Service.ContractModel.VerSMSCodeRequest request1 = new Service.ContractModel.VerSMSCodeRequest
						{
							MallID = MallID,
							SMSType = SMSType.ChangeMobile,
							Mobile = NewMobile,
							Scene = MobileType.UpdatePhone,
							VCode = VCode
						};
						var response1 = await ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request1);
						if (response1 != null)
						{
							if (response1.Code == 1)
							{
								Service.ContractModel.ChangeUserMobileRequest request2 = new Service.ContractModel.ChangeUserMobileRequest
								{
									MallID = MallID,
									Mobile = NewMobile,
									UID = UserID,
									Updator = Identity.CMSUser.Name,
									UpdatorID = Identity.CMSUser.ID
								};
								var response2 = await ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileAsync(request2);
								if (response2 != null)
								{
									if (response2.Code == 1)
									{
										return Json(new { success = true, err = "" });
									}
									else
									{
										return Json(new { success = false, err = response2.Message });
									}
								}
								else
								{
									return Json(new { success = false, err = "操作失败，请重试！" });
								}
							}
							else
							{
								return Json(new { success = false, err = response1.Message });
							}
						}
						else
						{
							return Json(new { success = false, err = "操作失败，请重试！" });
						}
					}
					else
					{
						return Json(new { success = false, err = response.Message });
					}
				}
				else
				{
					return Json(new { success = false, err = "操作失败，请重试！" });
				}

			}
			else
			{
				return Json(new { success = false, err = "手机号不能为空！" });
			}
		}
		#endregion

		#region 用户临时导出
		public async Task<JsonResult> ExportUserTemp(long mallid)
		{
			List<long> mallids = new List<long>();
			mallids.Add(mallid);
			//总数
			var count = await userRepo.GetCount(mallids, "", "", null, null, null, null, null);

			if (count <= 0)
			{
				return JsonResult(new { success = false, mess = "没有可以导出的数据" });
			}

			try
			{
				int pageSize = 10000;  //每页显示条数
				var title = "用户列表";
				DateTime dt = DateTime.Now;
				string filePath = Request.GetServerMapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
				int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pageSize)); //总页数
																								   // 开始翻页
				for (int pageIndex = 1; pageIndex <= pagecount; pageIndex++)
				{
					var list = await userRepo.GetList(mallids, "", "", null, null, null, null, pageIndex, pageSize);
					var uidlist = list.Select(x => x.ID).ToList();
					var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == mallid && x.Status == Status.Normal && uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);
					string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + pageIndex + "].xls";
					Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetUserExcelDataTableTemp(list, usersnsinfolist), filePath, _fileName);

				}
				#region 后勤压缩删除操作
				if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
				{
					string errStr = "";
					bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/User/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
					if (!issure)
					{
						var itemDesc = "压缩文件出错";
						return JsonResult(new { success = false, mess = "导出失败，请重试" });
					}
					//删除临时导出目录
					if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
					{
						System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
					}
					var path = Request.GetServerMapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
					var dpath = "User/" + mallid + ".zip";
					var (uploadErr, uploadFullPath, _) = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload, "OCRBatchTest", path);
					var downloadurl = uploadFullPath;
					if (System.IO.File.Exists(path))
					{
						System.IO.File.Delete(path);
					}
					if (string.IsNullOrWhiteSpace(uploadErr))
					{
						return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
					}
					else
					{
						return JsonResult(new { success = false, mess = "导出失败，请重试" });
					}
				}
				else
				{
					return JsonResult(new { success = false, mess = "导出失败，请重试" });
				}
				#endregion
			}
			catch (Exception ex)
			{
				return JsonResult(new { success = false, mess = "导出失败，请重试" });
			}
		}

		#endregion

		#region 会员标签
		[CheckPermission(PermissionList.MemberTagList)]
		public ActionResult MemberTag(long mallID)
		{
			return View();
		}

		[CheckPermission(PermissionList.MemberTagList)]
		public async Task<ActionResult> MemberTagListView(long mallID, string s_tagname, string s_content, string jsFunc, int pageIndex = 1, int pageSize = 20)
		{
			var list = await memberTagRepo.GetList(mallID, s_tagname, s_content, pageIndex, pageSize);
			long count = await memberTagRepo.GetCount(mallID, s_tagname, s_content);
			var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

			ViewBag.list = list;
			ViewBag.pager = pager;
			return View();
		}

		[HttpPost]
		[CheckPermission(PermissionList.MemberTagEdit)]
		public async Task<JsonResult> DoMemberTagSave(string postData)
		{
			bool flag = false;
			string msg = string.Empty;

			try
			{
				if (!string.IsNullOrEmpty(postData))
				{
					var model = JsonConvert.DeserializeObject<MemberTag>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    model.UpdatorID = Identity.CMSUser.ID;
					model.Updator = Identity.CMSUser.Name;
					model.UpdateTime = DateTime.Now;
					if (model.ID == 0)
					{
						var total = await memberTagRepo.CountAsync(x => x.MallID == model.MallID && x.IsDel == false);
						if (total >= 100)
						{
							return Json(new { success = flag, err = "最多添加100个标签！" });
						}
						var temp = await memberTagRepo.GetListAsync(x => x.MallID == model.MallID && x.TagName == model.TagName && x.IsDel == false);
						if (temp != null && temp.Count > 0)
						{
							return Json(new { success = flag, err = "标签名称已存在！" });
						}

						model.CreatorID = Identity.CMSUser.ID;
						model.Creator = Identity.CMSUser.Name;
						model.CreateTime = DateTime.Now;
						await memberTagRepo.InsertAsync(model);
					}
					else
					{
						var temp = await memberTagRepo.GetListAsync(x => x.MallID == model.MallID && x.TagName == model.TagName && x.IsDel == false && x.ID != model.ID);
						if (temp != null && temp.Count > 0)
						{
							return Json(new { success = flag, err = "标签名称已存在！" });
						}

						var orginModel = await memberTagRepo.GetAsync(model.ID);
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(orginModel.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var oldomcc = orginModel.ToBsonDocument();
						await memberTagRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
					}

					//成功
					flag = true;
					return Json(new { success = flag });
				}
				else
				{
					return Json(new { success = flag, err = "数据错误，请重试！" });
				}
			}
			catch (Exception ex)
			{
				return Json(new { success = flag, err = ex.Message });
			}

		}

		[HttpPost]
		[CheckPermission(PermissionList.MemberTagEdit)]
		public async Task<JsonResult> DoDelMemberTag(long id, long mallId)
		{
			var flag = false;
			try
			{
				if (id > 0)
				{
					var model = await memberTagRepo.GetAsync(t => t.ID == id && t.MallID == mallId);
					if (model != null)
					{
						var oldmcc = model.ToBsonDocument();

						model.IsDel = true;
						model.UpdatorID = Identity.CMSUser.ID;
						model.Updator = Identity.CMSUser.Name;
						model.UpdateTime = DateTime.Now;

						await memberTagRepo.UpdateAsync(t => t.ID == id, model, oldmcc);

						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				return Json(new { success = flag, err = ex.Message });
			}
			return Json(new { success = flag });
		}

		[HttpPost]
		[CheckPermission(PermissionList.MemberTagEdit)]
		public async Task<JsonResult> CheckMemberTagIsExist(long id, long mallId, string tagname)
		{
			try
			{
				if (!string.IsNullOrEmpty(tagname))
				{
					var model = await memberTagRepo.GetAsync(t => t.MallID == mallId && t.TagName == tagname && t.ID != id && t.IsDel == false);
					if (model != null)
					{
						return Json(new { success = false, err = "标签名称已存在" });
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

		#region 批量打标签（Page）
		[CheckPermission(PermissionList.MemberBatchUploadTag)]
		public ActionResult MemberBatchUploadTag(string mallID, string groupid)
		{
			ViewBag.mallID = mallID;
			ViewBag.groupid = groupid;
			return this.View();
		}
		#endregion

		#region MP用户中心运营工具
		[CheckPermission(PermissionList.MemberBatchUploadTagManage)]
		public ActionResult MemberBatchUploadTagManage(string mallID, string groupid)
		{
			ViewBag.mallID = mallID;
			ViewBag.groupid = groupid;
			return View();
		}
		#endregion

		#region 批量打标签save

		/// <summary>
		/// 批量打标签save
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberBatchUploadTag)]
		public async Task<JsonResult> UploadExcelUserInfoTag(long mallID)
		{
			try
			{
				var projectconfig = await projectConfigRepo.GetAsync((t => t.IDList.Contains((mallID))));
				if (projectconfig == null)
				{
					return this.Json(new { IsSuccess = false, err = $"mallID不存在" });
				}
				var upLoadFile = Request.Form.Files["Filedata"];
				string strFileName = upLoadFile.FileName;
				string file = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
				upLoadFile.SaveAs(file);
				var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, null, true);
				//清除临时文件
				if (System.IO.File.Exists(file)) System.IO.File.Delete(file);

				if (dt == null) return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });

				if (dt.Rows.Count == 0) return Json(new { IsSuccess = false, err = "不存在任何数据" });

				if (dt.Columns.Count != 5) return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });

				if (dt.Columns[0].ToString() != "手机号" || dt.Columns[1].ToString() != "userid" ||
					dt.Columns[2].ToString() != "会员卡号"
					|| dt.Columns[3].ToString() != "标签id" || dt.Columns[4].ToString() != "备注")
				{
					return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });
				}

				Dictionary<long, string> d = new Dictionary<long, string>();

				long i = 0;
				long errorLength = 0;
				StringBuilder sbError = new StringBuilder();
				foreach (DataRow dr in dt.Rows)
				{
					if (errorLength == 10) break;
					i++;

					#region 判断用户是否存在
					if (string.IsNullOrEmpty(dr["手机号"].ToString()) && string.IsNullOrEmpty(dr["userid"].ToString()) && string.IsNullOrEmpty(dr["会员卡号"].ToString()))
					{
						sbError.Append($"第 {i + 1} 行错误“手机号码”、“userid”和“会员卡号”每行中必须有一个填写，");
						errorLength++;
						continue;
					}
					long? userId1 = null;
					if (!string.IsNullOrEmpty(dr["userid"].ToString()))
					{
						long userId = 0;
						if (!long.TryParse(dr["userid"].ToString(), out userId))
						{
							sbError.Append($"第 {i + 1} 行错误用户ID格式错误，");
							errorLength++;
							continue;
						}

						List<User> listuser = await userRepo.GetListAsync(w => w.ProjectType == projectconfig.ID && w.ID == userId, includeFieldExp: p => new { p.ID });
						if (listuser?.Count > 0)
						{
							userId1 = listuser.FirstOrDefault().ID;
						}
					}
					else if (!string.IsNullOrEmpty(dr["手机号"].ToString()))
					{
						List<User> listuser = await userRepo.GetListAsync(w => w.ProjectType == projectconfig.ID && w.Mobile == dr["手机号"].ToString(), includeFieldExp: p => new { p.ID });
						if (listuser?.Count > 0)
						{
							userId1 = listuser.FirstOrDefault().ID;
						}
					}
					else if (!string.IsNullOrEmpty(dr["会员卡号"].ToString()))
					{
						List<MallCard> listMallCard = await mallCardRepo.GetListAsync(w => w.MallID == mallID && w.CardNo == dr["会员卡号"].ToString(), includeFieldExp: p => new { p.UID });
						if (listMallCard?.Count > 0)
						{
							userId1 = listMallCard.FirstOrDefault().UID;
						}
					}
					if (userId1 == null)
					{
						sbError.Append($"第 {i + 1} 行数据不存在，");
						errorLength++;
						continue;
					}
					#endregion

					long memberTagId = 0;
					if (!long.TryParse(dr["标签id"].ToString(), out memberTagId))
					{
						sbError.Append($"第 {i + 1} 行标签id格式错误，");
						errorLength++;
						continue;
					}
					long memberTagCount = await memberTagRepo.CountAsync(w => w.MallID == mallID && w.ID == memberTagId);
					List<MemberTag> list22 = await memberTagRepo.GetListAsync(w => w.MallID == mallID);
					if (memberTagCount == 0)
					{
						sbError.Append($"第 {i + 1} 行标签id不存在，");
						errorLength++;
						continue;
					}

					d.Add(i, userId1.Value + "," + memberTagId);
				}

				if (errorLength > 0)
				{
					return this.Json(new { IsSuccess = false, err = $"{sbError.ToString()}请修改数据后重新上传" });
				}

				Task objts = new Task(async () =>
				{

					long j = 0;
					foreach (var dr in d)
					{
						j++;
						long userId = long.Parse(dr.Value.Split(',')[0]);

						long memberTagId = long.Parse(dr.Value.Split(',')[1]);
						UserInfo objuserinfo = await userInfoRepo.GetAsync(w => w.UID == userId);
						if (objuserinfo == null)
						{
							objuserinfo = new UserInfo();
							List<long> listTag = new List<long> { memberTagId };
							objuserinfo.MemberTagIDList = listTag;
							objuserinfo.UID = userId;
							await userInfoRepo.InsertAsync(objuserinfo);
						}
						else
						{
							List<long> listTag = objuserinfo.MemberTagIDList ?? new List<long>();
							if (listTag.Any(a => a == memberTagId))
							{
								continue;
							}
							listTag.Add(memberTagId);
							objuserinfo.MemberTagIDList = listTag;
							await userInfoRepo.UpdateManyAsync(f => f.ID == objuserinfo.ID, UserInfoRepo.Update.Set("MemberTagIDList", listTag).Set(t => t.UpdateTime, DateTime.Now));
						}
					}

				});
				objts.Start();

				return this.Json(new { IsSuccess = true, err = $"数据正在后台执行中，请稍后再到相关功能中查看数据正确性！" });
				// return this.Json(new { IsSuccess = true, err = $"成功保存 {j} 条" });

			}
			catch (Exception e)
			{
				return this.Json(new { IsSuccess = false, err = e.Message });
			}
		}


		#endregion

		#region 批量开卡
		[CheckPermission(PermissionList.MemberBatchUploadOpenCard)]
		public ActionResult MemberBatchUploadOpenCard(long mallID)
		{
			ViewBag.mallID = mallID;
			return this.View();
		}

		/// <summary>
		/// 批量开卡导入
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberBatchUploadOpenCard)]
		public async Task<JsonResult> UploadExcelOpenCard(long mallID)
		{
			try
			{
				if (mallID <= 0)
				{
					mallID = Identity.MallID;
				}

				var projectconfig = await projectConfigRepo.GetAsync((t => t.IDList.Contains((mallID))));
				if (projectconfig == null)
				{
					return this.Json(new { IsSuccess = false, err = $"mallID不存在" });
				}
				var upLoadFile = Request.Form.Files["Filedata"];
				string strFileName = upLoadFile.FileName;
				string file = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
				upLoadFile.SaveAs(file);
				var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, null, true);
				//清除临时文件
				if (System.IO.File.Exists(file)) System.IO.File.Delete(file);

				if (dt == null) return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });

				if (dt.Rows.Count == 0) return Json(new { IsSuccess = false, err = "不存在任何数据" });

				if (dt.Columns.Count != 3) return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });

				if (dt.Columns[0].ToString() != "Mobile" || dt.Columns[1].ToString() != "UserName" ||
					dt.Columns[2].ToString() != "Gender")
				{
					return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });
				}

				long i = 0;
				long errorLength = 0;
				StringBuilder sbError = new StringBuilder();
				foreach (DataRow dr in dt.Rows)
				{
					if (errorLength == 10) break;
					i++;

					#region Excel 验证
					if (string.IsNullOrEmpty(dr["Mobile"].ToString()))
					{
						sbError.Append($"第 {i} 行错误“Mobile”必须填写;");
						errorLength++;
						continue;
					}
					#endregion
				}

				if (errorLength > 0)
				{
					return this.Json(new { IsSuccess = false, err = $"{sbError.ToString()}请修改数据后重新上传" });
				}

				i = 0;
				long j = 0;
				foreach (DataRow dr in dt.Rows)
				{
					i++;
					var userInfo = "{";
					if (!string.IsNullOrEmpty(dr["UserName"].ToString()))
					{
						userInfo = userInfo + string.Format("\"{0}\":\"{1}\"", "UserName", dr["UserName"].ToString());
					}

					if (!string.IsNullOrEmpty(dr["Gender"].ToString()))
					{
						int gender = 0;
						if (dr["Gender"].ToString() == "男")
						{
							gender = 1;
						}
						else if (dr["Gender"].ToString() == "女")
						{
							gender = 2;
						}

						if (gender > 0)
						{
							if (userInfo.Length > 10)
							{
								userInfo = userInfo + string.Format(",\"{0}\":\"{1}\"", "Gender", gender);
							}
							else
							{
								userInfo = userInfo + string.Format("\"{0}\":\"{1}\"", "Gender", gender);
							}
						}
					}

					userInfo = userInfo + "}";

					var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new Service.ContractModel.MallCardPostRequestV2()
					{
						MallCardPostCModel = new Service.ContractModel.MallCardPostCModel() { MallID = mallID, Mobile = dr["Mobile"].ToString(), DataSource = DataSource.ManagementBackstage },
						UserInfo = userInfo.Length > 10 ? userInfo : ""
					});

					if (response.Code == 1)
					{
						j++;
					}
					else
					{
						sbError.Append($"第 {i} 行错误:" + response.Message + ";");
					}
					//if (!string.IsNullOrEmpty(dr["userid"].ToString()))
					//{
					//    userId = long.Parse(dr["userid"].ToString());
					//}
					//else if (!string.IsNullOrEmpty(dr["手机号"].ToString()))
					//{
					//    List<User> objUser = await userRepo.GetListAsync(w => w.ProjectType == projectconfig.ID && w.Mobile == dr["手机号"].ToString());
					//    userId = objUser.FirstOrDefault().ID;
					//}
					//else if (!string.IsNullOrEmpty(dr["会员卡号"].ToString()))
					//{
					//    List<MallCard> objMallCard = await mallCardRepo.GetListAsync(w => w.MallID== mallID && w.CardNo == dr["会员卡号"].ToString());
					//    userId = objMallCard.FirstOrDefault().UID;
					//}
					//long memberTagId = long.Parse(dr["标签id"].ToString());
					//long memberTagId = long.Parse(dr.Value.Split(',')[1]);
					//UserInfo objuserinfo = await userInfoRepo.GetAsync(w => w.UID == userId);
					//if (objuserinfo == null)
					//{
					//    objuserinfo = new UserInfo();
					//    List<long> listTag = new List<long> { memberTagId };
					//    objuserinfo.MemberTagIDList = listTag;
					//    objuserinfo.UID = userId;
					//    await userInfoRepo.InsertAsync(objuserinfo);
					//}
					//else
					//{
					//    List<long> listTag = objuserinfo.MemberTagIDList ?? new List<long>();
					//    if (listTag.Any(a => a == memberTagId))
					//    {
					//        continue;
					//    }
					//    listTag.Add(memberTagId);
					//    objuserinfo.MemberTagIDList = listTag;
					//    await userInfoRepo.UpdateManyAsync(f => f.ID == objuserinfo.ID, UserInfoRepo.Update.Set("MemberTagIDList", listTag));
					//}
				}
				if (sbError.Length == 0 && j > 0)
				{
					return this.Json(new { IsSuccess = true, err = $"成功执行 {j} 条" });
				}
				else if (sbError.Length > 0 && j == 0)
				{
					return this.Json(new { IsSuccess = false, err = $"全部失败，失败原因：" + sbError.ToString() });
				}
				else if (sbError.Length > 0 && j > 0)
				{
					return this.Json(new { IsSuccess = true, err = $"成功执行 {j} 条；部分失败，失败原因：" + sbError.ToString() });
				}
				return this.Json(new { IsSuccess = true, err = $"成功执行 {j} 条" });
			}
			catch (Exception e)
			{
				return this.Json(new { IsSuccess = false, err = e.Message });
			}
		}
		#endregion

		#region 批量修改会员信息
		[CheckPermission(PermissionList.MemberBatchUploadUpdateMember)]
		public ActionResult MemberBatchUploadUpdateMember(string mallID, string groupid)
		{
			ViewBag.mallID = mallID;
			ViewBag.groupid = groupid;
			return this.View();
		}

		#endregion

		#region 定制导出用户信息
		/// <summary>
		/// 用户列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserList)]
		public ActionResult ExportUserList()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		[CheckPermission(PermissionList.UserListExcel)]
		public async Task<JsonResult> ProjectExportUserByCondition(long? mallid, DateTime? createTimeStart, DateTime? createTimeEnd)
		{
			if (!mallid.HasValue)
			{
				mallid = Identity.MallID;
			}
			List<long> mallids = new List<long>();
			var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallid.Value));
			if (projectconfig != null)
			{
				mallids = projectconfig.IDList;
			}

			long mallCardCount = await mallCardRepo.GetCountProject(mallid.Value, createTimeStart, createTimeEnd);
			//long count = await userRepo.GetCount(mallids, nickName, mobile, applytimestart, applytimeend, status, userId);

			if (mallCardCount > 0)
			{
				ExportUserViewModel vm = new ExportUserViewModel
				{
					MallID = mallid.Value,
					ApplyTimeStart = createTimeStart.HasValue ? createTimeStart.Value.ToString() : "",
					ApplyTimeEnd = createTimeEnd.HasValue ? createTimeEnd.Value.ToString() : "",
				};

				ExportExcel exportexcel = new ExportExcel();
				exportexcel.UID = Identity.CMSUser.ID;
				exportexcel.MallID = mallid.Value;
				exportexcel.ExportExcelType = ExportExcelType.UserList;
				exportexcel.FilterExp = vm.ToJson();
				exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
				exportexcel.ExportInTime = DateTime.Now;
				await exportExcelRepo.InsertAsync(exportexcel);


				try
				{
					int pagesize = 10000;
					int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(mallCardCount) / pagesize));
					var list = await mallCardRepo.GetListProjectExport(mallid, createTimeStart, createTimeEnd, pagesize, null);
					if (list != null && list.Count > 0)
					{
						//导出Excel文件
						var title = "用户列表";
						DateTime dt = DateTime.Now;
						string filePath = Request.GetServerMapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
						//var uidlist = list.Select(x => x.ID).ToList();
						string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
						var uidlist = list.Select(t => t.UID).ToList();
						var userList = await userRepo.GetListAsync(t => uidlist.Contains(t.ID));
						var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal && uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);
						Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetUserProjectExcelDataTable(list, userList, usersnsinfolist), filePath, fileName);

						var tempid = list[list.Count - 1].ID;

						for (int i = 1; i < pagecount; i++)
						{
							var _list = await mallCardRepo.GetListProjectExport(mallid, createTimeStart, createTimeEnd, pagesize, tempid);

							if (_list != null && _list.Count() > 0)
							{
								var _uidlist = _list.Select(x => x.UID).ToList();
								var _userList = await userRepo.GetListAsync(t => _uidlist.Contains(t.ID));
								var _usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == mallid.Value && x.Status == Status.Normal && _uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);
								int index = i + 1;
								string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + index + "].xls";
								Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetUserProjectExcelDataTable(_list, _userList, _usersnsinfolist), filePath, _fileName);

								tempid = _list[_list.Count() - 1].ID;
							}
							else
							{
								break;
							}
						}
						if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
						{
							string errStr = "";
							bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/User/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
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

							var path = Request.GetServerMapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
							//var dpath = "User/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
							//var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
							var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
							var uploadUrl = WebConfig.Site_Upload;
							//var ossUrl = WebConfig.Site_Oss;
							var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "User", path);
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

		#region 支付宝付费会员
		/// <summary>
		/// 支付宝付费会员列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.AliPayVipMemberList)]
		public async Task<ActionResult> AliPayVipMemberList()
		{
			ViewBag.mccList = await aliPayVipMemberCardConfigRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Status.Normal);
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 支付宝付费会员列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.AliPayVipMemberList)]
		public async Task<ActionResult> AliPayVipMemberListView(long? mallId, string cardNo, string mobile, long? userId, string cardtypeid, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			if (!mallId.HasValue)
			{
				mallId = Identity.MallID;
			}

			var list = await aliPayVipMemberRepo.GetList(mallId.Value, userId, cardNo, mobile, cardtypeid, pageIndex, pageSize);
			var count = await aliPayVipMemberRepo.GetCount(mallId.Value, userId, cardNo, mobile, cardtypeid);
			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			ViewBag.memberCardConfigList = await aliPayVipMemberCardConfigRepo.GetList(mallId);
			ViewBag.list = list;
			ViewBag.pager = pager;
			return View();
		}
		#endregion

		#region 查询会员更新积分
		public async Task<JsonResult> GetMallCard(long mallID, long userID)
		{
			var request = new Service.ContractModel.MallCardGetRequest()
			{
				MallID = mallID,
				UserID = userID,
				ISRealBonus = true
			};
			try
			{
				var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
				if (res.Code != CodeEnum.Success.GetValue())
				{
					return Json(new { success = false, msg = res.Message });
				}
			}
			catch
			{
			}
			return Json(new { success = true });
		}
		#endregion

		#region 注销用户列表
		/// <summary>
		/// 注销用户列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.LoginOffUserList)]
		public ActionResult LoginOffUserList()
		{
			ViewBag.mallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 注销用户列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.LoginOffUserList)]
		public async Task<ActionResult> LoginOffUserListView(long? userid, long? mallid, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			ViewBag.mallID = Identity.MallID;
			if (!mallid.HasValue || mallid.Value == 0)
			{
				return View();
			}
			List<long> mallids = new List<long>();
			var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallid.Value) && x.Status == Status.Normal);
			if (projectconfig == null || projectconfig.IDList == null || projectconfig.IDList.Count == 0)
			{
				return View();
			}
			mallids = projectconfig.IDList;
			//Tuple<List<UserLoginOffHistory>, long> data = null;
			//bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_LoginOffUser"]);

			//if (openEs)
			//{
			//    data = await userRepoEs.GetLoginOffList(mallids, mobile, applytimestart, applytimeend, loginOffTimeStart, loginOffTimeEnd, userid, pageIndex, pageSize);
			//}
			//else
			//{
			//    data = await userRepo.GetLoginOffTupleList(mallids, mobile, applytimestart, applytimeend, loginOffTimeStart, loginOffTimeEnd, userid, pageIndex, pageSize);
			//}
			var data = await userLoginOffHistoryRepo.GetTupleList(mallids, mobile, applytimestart, applytimeend, loginOffTimeStart, loginOffTimeEnd, userid, pageIndex, pageSize);

			var list = data.Item1;
			var count = (int)data.Item2;

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");

			ViewBag.list = list;
			ViewBag.pager = pager;
			return View();
		}

        #endregion

        #region 注销会员日志列表
        /// <summary>
        /// 注销会员日志列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.LoginOffUserList)]
        public ActionResult LoginOffMemberList()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 注销会员日志列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.LoginOffUserList)]
        public async Task<ActionResult> LoginOffMemberListView(long? mallid, long? userid, string mobile, string cardNo, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, UserLoginOffWays? loginOffWays,
            string cardTitle, long? cardTypeID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.mallID = Identity.MallID;
            if (!mallid.HasValue || mallid.Value == 0)
            {
                return View();
            }
			/*List<long> mallids = new List<long>();
            var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallid.Value) && x.Status == Status.Normal);
            if (projectconfig == null || projectconfig.IDList == null || projectconfig.IDList.Count == 0)
            {
                return View();
            }
            mallids = projectconfig.IDList;*/

			//仅查询当前商场
			List<long> mallids = new List<long>() {mallid.Value };
            var data = await memberLoginOffHistoryRepo.GetTupleList(mallids, userid, mobile, cardNo, loginOffTimeStart, loginOffTimeEnd, loginOffWays, cardTitle, cardTypeID, pageIndex, pageSize);

            var list = data.Item1;
            var count = (int)data.Item2;

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        #endregion

        #region 会员工具

        #region {修改批量上传任务状态}
        /// <summary>
        /// 修改批量上传任务--执行
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
		public async Task<JsonResult> ChangeTaskExecuteStatus_BatchUpload(long id,long mallID)
		{
			DateTime curTime = DateTime.Now;
			var task = await batchUpLoadTaskRepo.GetAsync(t => t.ID == id && t.MallID == mallID && t.ProcessState == BatchUploadProcessState.NotProcess);
			if (task != null)
			{
				var taskLog = await batchUpLoadTaskLogRepo.GetAsync(t => t.RefID == task.ID && t.HandleType == BatchUploadHandleType.Processing);
				if (taskLog == null)
				{
					await batchUpLoadTaskLogRepo.InsertAsync(new Entity.Task.BatchUploadTaskLog()
					{
						MallID = task.MallID,
						RefID = task.ID,
						BusinessType = task.BusinessType,
						HandleType = BatchUploadHandleType.Execute,
						ExecuteBeforeTime = curTime,
						ExecuteAfterTime = curTime,
						CreatorID = Identity.CMSUser.ID,
						Creator = Identity.CMSUser.Name,
						UpdatorID = Identity.CMSUser.ID,
						Updator = Identity.CMSUser.Name,
						IsSucess = true,
						Code = "1"
					});
				}

				await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == id && t.ProcessState == BatchUploadProcessState.NotProcess, BatchUpLoadTaskRepo.Update
				.Set(t => t.ProcessState, BatchUploadProcessState.LineUp)
				.Set(t => t.UpdateTime, curTime)
				.Set(t => t.Updator, Identity.CMSUser.Name)
				.Set(t => t.UpdatorID, Identity.CMSUser.ID));
			}
			return Json(new { success = true });
		}

		/// <summary>
		/// 修改批量上传任务--取消
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<JsonResult> ChangeTaskCancelStatus_BatchUpload(long id, long mallID)
		{
			DateTime curTime = DateTime.Now;
			var task = await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == id && t.MallID == mallID, BatchUpLoadTaskRepo.Update
				.Set(t => t.ProcessState, BatchUploadProcessState.Cancel)
				.Set(t => t.UpdateTime, curTime)
				.Set(t => t.Updator, Identity.CMSUser.Name)
				.Set(t => t.UpdatorID, Identity.CMSUser.ID));
			if (task != null)
			{
				var taskLog = await batchUpLoadTaskLogRepo.GetAsync(t => t.RefID == task.ID && t.HandleType == BatchUploadHandleType.Cancel);
				if (taskLog == null)
				{
					await batchUpLoadTaskLogRepo.InsertAsync(new Entity.Task.BatchUploadTaskLog()
					{
						MallID = task.MallID,
						RefID = task.ID,
						BusinessType = task.BusinessType,
						HandleType = BatchUploadHandleType.Cancel,
						ExecuteBeforeTime = curTime,
						ExecuteAfterTime = curTime,
						CreatorID = Identity.CMSUser.ID,
						Creator = Identity.CMSUser.Name,
						UpdatorID = Identity.CMSUser.ID,
						Updator = Identity.CMSUser.Name,
						IsSucess = true,
						Code = "1"
					});
				}
			}
			return Json(new { success = true });
		}
		#endregion
		/// <summary>
		/// 批量上传任务列表--根据单个TaskID
		/// </summary>
		/// <param name="taskID"></param>
		/// <returns></returns>
		public async Task<ActionResult> BatchUploadTaskLogByTaskIDListView(long taskID)
		{
			ViewBag.list = await batchUpLoadTaskLogRepo.GetListAsync(t => t.RefID == taskID, sortExp: t => t.ID, sortType: SortType.Ascending);
			return View();
		}

		/// <summary>
		/// 批量上传异常下载Txt
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<FileResult> BatchUploadTaskDownloadTxt(long id)
		{
			var batchUploadTask = await batchUpLoadTaskRepo.GetAsync(t => t.ID == id);
			if (batchUploadTask != null && !string.IsNullOrWhiteSpace(batchUploadTask.ErrMessage))
			{
                /*string txtFilePath = Request.GetServerMapPath("~/Temp/BatchUploadErrMessage.txt");//创建txt文件的具体路径

				StreamWriter sw = new StreamWriter(txtFilePath, false, Encoding.Default);//实例化StreamWriter

				sw.Write(batchUploadTask.ErrMessage);
				sw.Flush();
				sw.Close();*/
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(batchUploadTask.MallID, Identity.CMSUser))
                {
                    return null;
                }

                byte[] bytes = Encoding.UTF8.GetBytes(batchUploadTask.ErrMessage);

                return File(bytes, "text/plain", "BatchUploadErrMessage.txt");
			}

			return null;
		}

		#region {批量修改会员信息任务}

		/// <summary>
		/// 批量修改会员信息任务列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberBatchUploadUpdateMember)]
		public async Task<ActionResult> BatchUploadUpdateMemberList()
		{
			ViewBag.MallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == Identity.MallID);
			ViewBag.MallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 批量修改会员信息任务列表
		/// </summary>
		/// <returns></returns>
		public async Task<ActionResult> BatchUploadUpdateMemberListView(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			mallID = Identity.MallID;
			if (!mallID.HasValue || mallID.Value == 0)
			{
				return View();
			}

			var list = await batchUpLoadTaskRepo.GetList(mallID.Value, createTimeStart, createTimeEnd, 1, pageIndex, pageSize);
			var count = await batchUpLoadTaskRepo.GetCount(mallID.Value, createTimeStart, createTimeEnd, 1);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			List<Mc.Mall.Entity.Mall> listSourceMalls = new List<Mall.Entity.Mall>();

			ViewBag.list = list;
			ViewBag.pager = pager;

			return View();
		}

		[HttpPost]
		public async Task<ActionResult> addBatchUploadTask(long mallID, string fileName, int busType, string fileUrl)
		{
			//创建批量上传任务Task
			var taskEntity = new Entity.Task.BatchUploadTask()
			{
				MallID = mallID,
				FileName = fileName,
				FileUrl = fileUrl,
				BusinessType = busType,
				Creator = Identity.CMSUser.Name,
				CreatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID
			};

			await batchUpLoadTaskRepo.InsertAsync(taskEntity);

			//创建批量上传任务操作日志
			var taskLogEntity = new Entity.Task.BatchUploadTaskLog()
			{
				MallID = mallID,
				RefID = taskEntity.ID,
				BusinessType = busType,
				HandleType = BatchUploadHandleType.CreateEventTask,
				CreatorID = Identity.CMSUser.ID,
				Creator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name
			};

			await batchUpLoadTaskLogRepo.InsertAsync(taskLogEntity);

			return Json(new { success = true, err = "" });
		}

		/// <summary>
		/// 导入线下用户及会员(批量修改会员信息)
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<ActionResult> UploadExcelUserAndMallcard(long mallID)
		{
			var upLoadFile = Request.Form.Files["Filedata"];
			//文件名
			string strFileName = upLoadFile.FileName;
			//上传后的文件名
			var dpath = string.Format("{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName);
			//文件路径
			string path = Request.GetServerMapPath(string.Format("~/Temp/{0}", dpath));
			upLoadFile.SaveAs(path);
			System.Threading.Thread.Sleep(1000);
			var unFilePath = System.IO.Path.GetDirectoryName(path) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), "BatchUploadUpdateMember");
			//解压zip文件
			if (!Mc.ClientUser.Util.FileUtil.UnZipFile(path, unFilePath))
			{
				return Json(new { IsSuccess = false, err = "没有找到这个压缩文件：" + path });
			}

			//判断解压后的文件夹是否存在
			if (!Directory.Exists(unFilePath))
			{
				return Json(new { IsSuccess = false, err = "没有找到这个压缩包解压后的文件：" + unFilePath });
			}

			var excelFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x.ToLower().EndsWith(".xlsx") || x.ToLower().EndsWith(".xls") || x.ToLower().EndsWith("csv"));
			if (!System.IO.File.Exists(excelFile))
			{
				if (System.IO.File.Exists(path))
				{
					//删除文件
					System.IO.File.Delete(path);
				}

				if (System.IO.Directory.Exists(unFilePath))
				{
					//清空文件夹
					Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
					//删除文件夹
					System.IO.Directory.Delete(unFilePath);
				}
				return Json(new { IsSuccess = false, err = "没有找到Excel文件" });
			}

			//Excel文件中的数据导入到DataTable
			var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(excelFile, "批量修改会员信息", true);
			///文件上传OSS
			//var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
			var uploadUrl = WebConfig.Site_Upload;
			//var ossUrl = WebConfig.Site_Oss;
			var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "BatchUpdateMallCard", path);
			if (System.IO.File.Exists(excelFile))
			{
				System.IO.File.Delete(excelFile);
			}

			//if (!isFlag)
			//{
			//    return Json(new { IsSuccess = true, err = "导入失败，请重试！" }, JsonRequestBehavior.AllowGet);
			//}
			if (!string.IsNullOrEmpty(uploadResult.Item1))
			{
				return Json(new { IsSuccess = true, err = "导入失败，请重试！" });
			}
			//OSS文件路径
			//var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
			var downloadurl = uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(dpath);

			if (dt == null || dt.Rows.Count < 1)
			{
				return Json(new { IsSuccess = false, err = "数据格式不正确，请参考模板" });
			}

			//创建批量上传任务Task
			var taskEntity = new Entity.Task.BatchUploadTask()
			{
				MallID = mallID,
				FileName = strFileName,
				FileUrl = downloadurl,
				BusinessType = 1,
				Creator = Identity.CMSUser.Name,
				CreatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID
			};

			await batchUpLoadTaskRepo.InsertAsync(taskEntity);

			//创建批量上传任务操作日志
			var taskLogEntity = new Entity.Task.BatchUploadTaskLog()
			{
				MallID = mallID,
				RefID = taskEntity.ID,
				BusinessType = 1,
				HandleType = BatchUploadHandleType.CreateEventTask,
				CreatorID = Identity.CMSUser.ID,
				Creator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name
			};

			await batchUpLoadTaskLogRepo.InsertAsync(taskLogEntity);

			return Json(new { IsSuccess = true, err = "" });

		}
		#endregion

		#region {批量上传会员标签任务}

		/// <summary>
		/// 批量上传会员标签任务列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberBatchUploadTag)]
		public ActionResult BatchUploadMemberTagList()
		{
			ViewBag.MallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 批量上传会员标签任务列表
		/// </summary>
		/// <returns></returns>
		public async Task<ActionResult> BatchUploadMemberTagListView(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			mallID = Identity.MallID;
			if (!mallID.HasValue || mallID.Value == 0)
			{
				return View();
			}

			var list = await batchUpLoadTaskRepo.GetList(mallID.Value, createTimeStart, createTimeEnd, 2, pageIndex, pageSize);
			var count = await batchUpLoadTaskRepo.GetCount(mallID.Value, createTimeStart, createTimeEnd, 2);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			List<Mc.Mall.Entity.Mall> listSourceMalls = new List<Mall.Entity.Mall>();

			ViewBag.list = list;
			ViewBag.pager = pager;

			return View();
		}

		/// <summary>
		/// 导入会员标签
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<ActionResult> UploadExcelMemberTag(long mallID)
		{
			var upLoadFile = Request.Form.Files["Filedata"];
			//文件名
			string strFileName = upLoadFile.FileName;
			//上传后的文件名
			var dpath = string.Format("BatchUploadMemberTag/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName);
			//文件路径
			string path = Request.GetServerMapPath(string.Format("~/Temp/{0}", dpath));
			upLoadFile.SaveAs(path);

			//Excel文件中的数据导入到DataTable
			var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(path, "批量导入会员标签", true);

			///文件上传OSS
			//var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
			var uploadUrl = WebConfig.Site_Upload;
			//var ossUrl = WebConfig.Site_Oss;
			var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "BatchUploadMemberTag", path);
			if (System.IO.File.Exists(path))
			{
				System.IO.File.Delete(path);
			}

			if (!string.IsNullOrEmpty(uploadResult.Item1))
			{
				return Json(new { IsSuccess = true, err = "导入失败，请重试！" });
			}
			//if (!isFlag)
			//{
			//    return Json(new { IsSuccess = true, err = "导入失败，请重试！" }, JsonRequestBehavior.AllowGet);
			//}
			//OSS文件路径
			//var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
			var downloadurl = uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(dpath);
			//if (dt == null || dt.Rows.Count < 1)
			//{
			//    return Json(new { IsSuccess = false, err = "数据格式不正确，请参考模板" }, JsonRequestBehavior.AllowGet);
			//}

			if (dt == null) return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });

			if (dt.Rows.Count == 0) return Json(new { IsSuccess = false, err = "不存在任何数据" });

			if (dt.Columns.Count != 5) return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });

			if (dt.Columns[0].ToString() != "手机号" || dt.Columns[1].ToString() != "userid" ||
				dt.Columns[2].ToString() != "会员卡号"
				|| dt.Columns[3].ToString() != "标签id" || dt.Columns[4].ToString() != "备注")
			{
				return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });
			}

			//创建批量上传任务Task
			var taskEntity = new Entity.Task.BatchUploadTask()
			{
				MallID = mallID,
				FileName = strFileName,
				FileUrl = downloadurl,
				BusinessType = 2,
				Creator = Identity.CMSUser.Name,
				CreatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID
			};
			await batchUpLoadTaskRepo.InsertAsync(taskEntity);
			//创建批量上传任务操作日志
			var taskLogEntity = new Entity.Task.BatchUploadTaskLog()
			{
				MallID = mallID,
				RefID = taskEntity.ID,
				BusinessType = 2,
				HandleType = BatchUploadHandleType.CreateEventTask,
				CreatorID = Identity.CMSUser.ID,
				Creator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name
			};

			await batchUpLoadTaskLogRepo.InsertAsync(taskLogEntity);

			return Json(new { IsSuccess = true, err = "" });

		}

		#endregion

		#region {批量开卡任务}


		/// <summary>
		/// 批量开卡任务列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberBatchUploadOpenCard)]
		public ActionResult BatchUploadOpenCardList()
		{
			ViewBag.MallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 批量开卡任务列表
		/// </summary>
		/// <returns></returns>
		public async Task<ActionResult> BatchUploadOpenCardListView(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			mallID = Identity.MallID;
			if (!mallID.HasValue || mallID.Value == 0)
			{
				return View();
			}

			var list = await batchUpLoadTaskRepo.GetList(mallID.Value, createTimeStart, createTimeEnd, 3, pageIndex, pageSize);
			var count = await batchUpLoadTaskRepo.GetCount(mallID.Value, createTimeStart, createTimeEnd, 3);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			List<Mc.Mall.Entity.Mall> listSourceMalls = new List<Mall.Entity.Mall>();

			ViewBag.list = list;
			ViewBag.pager = pager;

			return View();
		}

		/// <summary>
		/// 导入会员开卡
		/// </summary>
		/// <param name="mallID"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<ActionResult> UploadExcelMemberOpenCard(long mallID)
		{
			var upLoadFile = Request.Form.Files["Filedata"];
			//文件名
			string strFileName = upLoadFile.FileName;
			//上传后的文件名
			var dpath = string.Format("BatchUploadOpenCard/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName);
			//文件路径
			string path = Request.GetServerMapPath(string.Format("~/Temp/{0}", dpath));
			upLoadFile.SaveAs(path);

			//Excel文件中的数据导入到DataTable
			var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(path, "批量导入会员开卡", true);

			///文件上传OSS
			//var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
			var uploadUrl = WebConfig.Site_Upload;
			//var ossUrl = WebConfig.Site_Oss;
			var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "BatchUploadMemberOpenCard", path);
			if (System.IO.File.Exists(path))
			{
				System.IO.File.Delete(path);
			}

			if (!string.IsNullOrEmpty(uploadResult.Item1))
			{
				return Json(new { IsSuccess = true, err = "导入失败，请重试！" });
			}
			//if (!isFlag)
			//{
			//    return Json(new { IsSuccess = true, err = "导入失败，请重试！" }, JsonRequestBehavior.AllowGet);
			//}
			//OSS文件路径
			//var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
			var downloadurl = uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(dpath);
			//if (dt == null || dt.Rows.Count < 1)
			//{
			//    return Json(new { IsSuccess = false, err = "数据格式不正确，请参考模板" }, JsonRequestBehavior.AllowGet);
			//}

			if (dt == null) return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });

			if (dt.Rows.Count == 0) return Json(new { IsSuccess = false, err = "不存在任何数据" });

			if (dt.Columns.Count != 3) return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });

			if (dt.Columns[0].ToString() != "Mobile" || dt.Columns[1].ToString() != "UserName" ||
				dt.Columns[2].ToString() != "Gender")
			{
				return Json(new { IsSuccess = false, err = "Excel格式错误，请下载模板重新上传" });
			}

			//创建批量上传任务Task
			var taskEntity = new Entity.Task.BatchUploadTask()
			{
				MallID = mallID,
				FileName = strFileName,
				FileUrl = downloadurl,
				BusinessType = 3,
				Creator = Identity.CMSUser.Name,
				CreatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID
			};

			await batchUpLoadTaskRepo.InsertAsync(taskEntity);
			//创建批量上传任务操作日志
			var taskLogEntity = new Entity.Task.BatchUploadTaskLog()
			{
				MallID = mallID,
				RefID = taskEntity.ID,
				BusinessType = 3,
				HandleType = BatchUploadHandleType.CreateEventTask,
				CreatorID = Identity.CMSUser.ID,
				Creator = Identity.CMSUser.Name,
				UpdatorID = Identity.CMSUser.ID,
				Updator = Identity.CMSUser.Name
			};

			await batchUpLoadTaskLogRepo.InsertAsync(taskLogEntity);

			return Json(new { IsSuccess = true, err = "" });

		}

		#endregion

		#region 批量调整会员等级任务
		/// <summary>
		/// 批量调整会员等级务列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.MemberBatchUploadUpdateLevel)]
		public ActionResult BatchUploadUpdateMemberLevelList()
		{
			ViewBag.MallID = Identity.MallID;
			return View();
		}

		/// <summary>
		/// 批量调整会员等级务列表
		/// </summary>
		/// <returns></returns>
		public async Task<ActionResult> BatchUploadUpdateMemberLevelListView(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			mallID = Identity.MallID;
			if (!mallID.HasValue || mallID.Value == 0)
			{
				return View();
			}

			var list = await batchUpLoadTaskRepo.GetList(mallID.Value, createTimeStart, createTimeEnd, 4, pageIndex, pageSize);
			var count = await batchUpLoadTaskRepo.GetCount(mallID.Value, createTimeStart, createTimeEnd, 4);

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
			List<Mc.Mall.Entity.Mall> listSourceMalls = new List<Mall.Entity.Mall>();

			ViewBag.list = list;
			ViewBag.pager = pager;

			return View();
		}

		#endregion

		#region 会员工具下载异常数据文件
		/// <summary>
		/// 批量上传异常数据文件下载
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<FileResult> BatchUploadTaskFailDataFileDownload(long id)
		{
			var batchUploadTask = await batchUpLoadTaskRepo.GetAsync(t => t.ID == id);
			if (batchUploadTask != null && !string.IsNullOrWhiteSpace(batchUploadTask.FailFlieUrl))
			{
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(batchUploadTask.MallID, Identity.CMSUser))
                {
                    return null;
                }
                await MemberBusiness.GetFileContent(Response, batchUploadTask.FailFlieUrl.Replace("http:", ""));
			}

			return null;
		}
		#endregion
		#endregion

		#region 注销会员
		/// <summary>
		/// 注销会员
		/// </summary>
		/// <param name="uid"></param>
		/// <param name="mallid"></param>
		/// <returns></returns>
		[HttpPost]
		[CheckPermission(PermissionList.LoginOffMallCard, PermissionList.MemberServiceDeskOp)]
		public async Task<JsonResult> DoLoginOffMallCard(long id, long mallid,string remarks)
		{
			try
			{
				var mallCard = await mallCardRepo.GetAsync(t => t.ID == id && t.MallID == mallid && t.Status != Status.Deleted);
				if (mallCard == null)
				{
					return Json(new { success = true });
				}

				Service.ContractModel.LoginOffMallCardRequest request = new Service.ContractModel.LoginOffMallCardRequest()
				{
					MallCardID = id,
					MallID = mallid,
					Remarks= remarks,
					Operator= Identity.CMSUser.Name,
					OperatorID= Identity.CMSUser.ID
                };

				var res = await ClientUser.Service.Client.APIClient.GetInstance.LoginOffMallCardAsync(request);

				if (res.Code != 1)
				{
					return Json(new { success = false, err = res.Message });
				}

				return Json(new { success = true });

			}
			catch (Exception ex)
			{
				return Json(new { success = false, err = ex.Message });
			}

		}
        #endregion

        #region 注销用户
        /// <summary>
        /// 注销用户
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.LoginOffMallCard, PermissionList.MemberServiceDeskOp)]
        public async Task<JsonResult> DoLoginOffUser(long id, long mallid,string remark)
        {
            try
            {
                var user = await userRepo.GetAsync(t => t.ID == id && t.Status != Status.Deleted);
                if (user == null)
                {
                    return Json(new { success = true });
                }

                Service.ContractModel.LoginOffRequest request = new Service.ContractModel.LoginOffRequest()
                {
                    UserID = id,
                    MallID = mallid,
                    LoginOffType=(int)UserLoginOffType.LoginOff,
                    UserLoginOffWays = UserLoginOffWays.Mp,
					Remarks=remark,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID
                };

                var res = await ClientUser.Service.Client.APIClient.GetInstance.LoginOffAsync(request);

                if (res.Code != 1)
                {
                    return Json(new { success = false, err = res.Message });
                }

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

        }
        #endregion

        /// <summary>
        /// 下载文件
        /// </summary>
        /// <param name="url">下载地址</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.ExportExcelList)]
        public async Task DownLoadOSSFile(string url)
		{
			if (!string.IsNullOrEmpty(url))
			{
				await MemberBusiness.GetFileContent(Response, url.Replace("http:", ""));
			}
		}

		/// <summary>
		/// 用户资料变更记录列表
		/// </summary>
		/// <param name="userid"></param>
		/// <param name="mallid"></param>
		/// <param name="jsFunc"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserList)]
		public async Task<ActionResult> UserInfoChangeHistoryListView(long? userid, long? mallid, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			ViewBag.mallID = Identity.MallID;
			if (!mallid.HasValue || mallid.Value <= 0 || !userid.HasValue || userid.Value <= 0)
			{
				return View();
			}

			var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserInfoChangeHistoryAsync(new Service.ContractModel.GetUserInfoChangeHistoryRequest()
			{
				MallID = mallid.Value,
				UserID = userid.Value,
				PageIndex = pageIndex,
				PageSize = pageSize
			});

			if (res.Code != CodeEnum.Success.GetValue())
			{
				return View();
			}

			if (res.Data == null)
			{
				return View();
			}

			var list = res.Data.List;

			var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, res.Data.TotalCount, jsFunc + "({0})");

			ViewBag.list = list;
			ViewBag.pager = pager;
			return View();
		}

		[CheckPermission(PermissionList.UserList)]
		public async Task<ActionResult> UserInfoChangeHistoryDetail(long? userid, long? mallid, long? historyid)
		{
			ViewBag.mallID = Identity.MallID;
			List<Mc.ClientUser.Service.ContractModel.UserInfoChangeItemsModel> list = null; 
			if (!mallid.HasValue || mallid.Value <= 0 || !userid.HasValue || userid.Value <= 0 || !historyid.HasValue || historyid.Value <= 0)
			{
				return View();
			}

			var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserInfoChangeItemsAsync(new Service.ContractModel.GetUserInfoChangeItemsRequest()
			{
				MallID = mallid.Value,
				UserID = userid.Value,
				HistoryID=historyid.Value,
				PageSize=100
			});

			if (res.Code != CodeEnum.Success.GetValue())
			{
                return View();
            }

			if (res.Data == null)
			{
                return View();
            }

			ViewBag.list = res.Data.List;
            return View();
        }


    }
}