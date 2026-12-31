using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using System.Data;

namespace Mc.CardVoucher.MP.WebSite.ControllerPublic
{
    public class CouponInfoPublic
    {
        #region 初始化

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 投放渠道业务
        /// </summary>
        private static PutInChannelService dcService = new PutInChannelService();

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();

        /// <summary>
        /// 卡券详细信息服务
        /// </summary>
        private CardVoucherInfoService cviService = new CardVoucherInfoService();
        #endregion

        #region 券明细列表导出Excel
        /// <summary>
        /// 券明细列表导出Excel
        /// </summary>
        /// <param name="param">查询入参</param>
        /// <param name="currentUserID">当前操作用户ID</param>
        /// <returns></returns>
        public async Task<dynamic> VoucherDetailExport(VoucherDetailsListViewNoNumber param, long currentUserID)
        {
            DateTime nowTime = DateTime.Now;

            int _minute = Convert.ToInt32(WebConfig.Search_Minute);

            await HandleSearchWhere(param);

            string paramJson = await cviService.GetSelectWhereJson(param);

            bool flag = await uetService.GetByTimeSlot(currentUserID, paramJson, _minute, Enum.ExportTaskType.CardVoucherInfoList);
            if (flag) { return new { success = true, mess = _minute + "分钟内已下载过" }; }

            //是否集团层（有MallID：表示不是集团层）
            bool isGroup = param.MallID > 0 ? false : true;

            #region 开始查询数据及处理
            //获取要导出的总数据量
            param.PageSize = 1;
            var data = await cviService.GetPageWithOutPageNumber(param);
            if (data.Code == Code.Success && data.Count > 0)
            {
                //查询结果大于 单次最大数量 时，走原始的mongodb排队导出，否则直接在es中导出
                if (data.Count > WebConfig.ES_OneGetMax)
                {
                    return await VoucherDetailExport_ES_Queue(param, data.Count, currentUserID);
                }
                else
                {
                    return await VoucherDetailExport_ES(param, isGroup, currentUserID, paramJson, data.Count);
                }
            }
            else
            {
                //导出任务记录（导出失败）
                string desc = data.Code == Code.Success ? "当前查询条件下无任何数据" : data.Message;
                await SaveUserExport(param.MallID, param.GroupID, currentUserID, paramJson, ExportTaskStatus.ExportSuccess, nowTime, desc, 0, null, ExportTaskType.CardVoucherInfoList);
            }
            #endregion

            return new { success = true, mess = "请等待一段时间后去下载页面下载" };
        }

        #region 券详细导出【ES】
        /// <summary>
        /// 券详细导出【ES】
        /// </summary>
        /// <param name="param">查询条件对象</param>
        /// <param name="isGroup">是否集团层导出</param>
        /// <param name="currentUserID">当前操作用户ID</param>
        /// <param name="paramJson">查询条件对象字符串</param>
        /// <param name="sumCount">满足当前条件的总数据量</param>
        /// <returns></returns>
        private async Task<dynamic> VoucherDetailExport_ES(VoucherDetailsListViewNoNumber param, bool isGroup, long currentUserID, string paramJson, long sumCount)
        {
            DateTime nowTime = DateTime.Now;

            bool haveSensitiveDataExport = CheckLoginUtil.IsAppointHasPermission(currentUserID, PermissionList.SensitiveDataExport, 2);
            var cmsUser = CheckLoginUtil.GetUserByID(currentUserID);

            //导出任务记录（导出中）
            UserExportTask userExportTask = await SaveUserExport(param.MallID, param.GroupID, currentUserID, paramJson, ExportTaskStatus.ExportIn, nowTime, null, sumCount, nowTime, ExportTaskType.CardVoucherInfoList);

            //获取 单次最大数量 数据进行导出
            param.PageType = PageType.HomePage;
            param.PageSize = WebConfig.ES_OneGetMax;
            var data = await cviService.GetPageWithOutPageNumber(param);

            var cav2IDList = data.Data.Select(x => x.CAV2ID).Distinct().ToList();
            List<CouponAffiliateV2> cardRuleList = await cvrService.GetExportAffiliateList(cav2IDList);
            var channelIDList = data.Data.Select(x => x.PutInChannelID).Distinct().ToList();//渠道编号 需创建索引
            List<PutInChannel> channelList = await dcService.GetChannelListByIDs(channelIDList);
            List<UseChannel> useChannelList = await UseChannelService.GetInstance.GetAll();
            var vrIDList = data.Data.Select(x => x.VerifiRuleVersionID).Distinct().ToList();
            List<VerificationRule> vrList = await cvrService.GetVerifiRuleListByVersionIDs(vrIDList);

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + "CouponExport/" + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/" + nowTime.ToString("HH_mm_ss_fff") + currentUserID + "/";
            string fileName = string.Format("券明细列表 {0}.xls", nowTime.ToString("yyyyMMddHHmmssfff"));
            //生成DataTable
            var table = DataTableBusiness.CouponToDataTable(isGroup, haveSensitiveDataExport, cmsUser, data.Data, cardRuleList, channelList, useChannelList, vrList);
            Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);

            try
            {
                #region 将生成的文件上传到 文件服务器
                string fileKey = WebConfig.UploadBaseKey + "/VoucherDetailExport/" + currentUserID;
                Tuple<string, string, string> uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload, fileKey, tempFilePath + fileName, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                if (!string.IsNullOrEmpty(uploadResult.Item1))
                {
                    return new { success = true, mess = uploadResult.Item1 };
                }
                #endregion

                //导出任务记录（导出成功）
                string downloadUrl = uploadResult.Item2 + "?alias=" + fileName;
                await uetService.Success(userExportTask.ID, downloadUrl);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //导出任务记录（导出失败）
                await uetService.Fail(userExportTask.ID, ex.ToString());
            }

            return new { success = true, mess = "请等待一段时间后去下载页面下载" };
        }
        #endregion

        #region 券消息导出【ES】【排队】
        /// <summary>
        /// 券消息导出【ES】【排队】
        /// </summary>
        /// <param name="param"></param>
        /// <param name="count"></param>
        /// <param name="currentUserID"></param>
        /// <returns></returns>
        private async Task<dynamic> VoucherDetailExport_ES_Queue(VoucherDetailsListViewBase param, long count, long currentUserID)
        {
            string selectWhereJson = await cviService.GetSelectWhereJson(param);
            DateTime? exportTiming = null;
            if (count > WebConfig.ES_CardVoucherInfo_TimingCount)
            {
                exportTiming = CouponBusiness.GetExportTiming();
            }
            string desc = CouponBusiness.GetExportTimingDesc(exportTiming);

            await SaveUserExport(param.MallID, param.GroupID, currentUserID, selectWhereJson, ExportTaskStatus.Queue, null, desc, count, exportTiming, ExportTaskType.CardVoucherInfoList);
            return new { success = true, mess = "请等待一段时间后去下载页面下载" };
        }
        #endregion

        //#region 券详细导出【Mongodb】
        ////商场层券查询条件
        ///// <summary>
        ///// 券详细导出【Mongodb】
        ///// </summary>
        ///// <param name="param">查询条件</param>
        ///// <param name="count">要导出的数据量</param>
        ///// <returns></returns>
        //private async Task<dynamic> VoucherDetailExport_Mongo(VoucherDetailsListView param, long count, long currentUserID)
        //{
        //    int _minute = Convert.ToInt32(WebConfig.Search_Minute);
        //    var conditions = new BsonDocument();

        //    #region 拼接条件

        //    #region 商场层和集团层和商户层处理
        //    if (param.MPLevelType == ContractModel.MPLevelType.Mall)    //商场层
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.MallID), param.MallID);
        //    }
        //    else if (param.MPLevelType == ContractModel.MPLevelType.Group)   //集团层
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.GroupID), param.GroupID);
        //        //1. 集团券（集团自建或分配到商场的券）
        //        conditions.Add(nameof(CardVoucherInfo.LevelType), LevelType.Group);
        //    }
        //    else   //商户层
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.MallID), param.MallID);
        //        conditions.Add(nameof(CardVoucherInfo.ShopID), param.ShopID);
        //        conditions.Add(nameof(CardVoucherInfo.LevelType), LevelType.Shop);
        //    }
        //    #endregion

        //    #region 券模板ID搜索处理
        //    //商场券模板ID
        //    if (param.CardVoucherRuleID > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.CouponCenterRuleID), param.CardVoucherRuleID);
        //    }
        //    //集团券模板ID
        //    if (param.GroupRuleID > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.GroupRuleID), param.GroupRuleID);
        //    }
        //    #endregion

        //    if (!string.IsNullOrEmpty(param.Name))
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.Name), param.Name);
        //    }

        //    #region 用户信息搜索
        //    if (param.UserID > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.UserID), param.UserID);
        //    }
        //    if (!string.IsNullOrEmpty(param.NickName))
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.NickName), param.NickName);
        //    }
        //    if (!string.IsNullOrEmpty(param.Mobile))
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.Mobile), param.Mobile);
        //    }
        //    #endregion

        //    if (!string.IsNullOrEmpty(param.VCode))
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.VCode), param.VCode);
        //    }
        //    if (param.Type > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.Type), param.Type);
        //    }
        //    //if (param.UseState > 0)
        //    //{
        //    //    conditions.Add(nameof(CardVoucherInfo.UseState), param.UseState);
        //    //}
        //    UseStateFilter(conditions, param.UseState);
        //    if (param.ReceiveState > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.ReceiveState), param.ReceiveState);
        //    }
        //    if (param.State > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.State), param.State);
        //    }

        //    if (!string.IsNullOrEmpty(param.ThirdPartyName))
        //    {
        //        //全字匹配
        //        conditions.Add(nameof(CardVoucherInfo.ThirdPartyName), param.ThirdPartyName);
        //        //模糊匹配（like "%快来领券%"）
        //        //conditions.Add(BsonDocument.Parse("{" + nameof(CardVoucherInfo.ThirdPartyName) + ":/" + param.ThirdPartyName + "/}"));
        //    }

        //    var stateBson = BsonDocument.Parse("{\"$ne\":1}");
        //    conditions.Add(nameof(PutInChannel.State), stateBson);

        //    if (param.PutInChannelIDs != null && param.PutInChannelIDs.Count > 0)
        //    {
        //        string ids = "[" + string.Join(",", param.PutInChannelIDs.ToArray()) + "]";

        //        var bson = BsonDocument.Parse("{ \"$in\":" + ids + "}");
        //        conditions.Add(nameof(PutInChannel.PICID), bson);
        //    }

        //    #region 各级渠道ID查询
        //    if (param.ThirdPartyIDs != null && param.ThirdPartyIDs.Count > 0)
        //    {
        //        string ids = SplicingCondition(param.ThirdPartyIDs);

        //        var bson = BsonDocument.Parse("{ \"$in\":" + ids + "}");
        //        conditions.Add(nameof(CardVoucherInfo.ThirdPartyID), bson);
        //    }

        //    if (param.ThirdPartyItemIDs != null && param.ThirdPartyItemIDs.Count > 0)
        //    {
        //        string ids = SplicingCondition(param.ThirdPartyItemIDs);

        //        var bson = BsonDocument.Parse("{ \"$in\":" + ids + "}");
        //        conditions.Add(nameof(PutInCouponManage.TPIID), bson);
        //    }

        //    if (param.BussinessIDs != null && param.BussinessIDs.Count > 0)
        //    {
        //        string ids = SplicingCondition(param.BussinessIDs);

        //        var bson = BsonDocument.Parse("{ \"$in\":" + ids + "}");
        //        conditions.Add(nameof(CardVoucherInfo.BussinessID), bson);
        //    }

        //    if (param.TraceIDs != null && param.TraceIDs.Count > 0)
        //    {
        //        string ids = SplicingCondition(param.TraceIDs);

        //        var bson = BsonDocument.Parse("{ \"$in\":" + ids + "}");
        //        conditions.Add(nameof(CardVoucherInfo.TraceID), bson);
        //    }
        //    #endregion

        //    #region 时间查询
        //    //领取时间
        //    if (param.CreateTimeBegin.HasValue && param.CreateTimeEnd.HasValue)
        //    {
        //        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.CreateTimeBegin.Value.Date + "\"), \"$lte\" : new Date(\"" + param.CreateTimeEnd.Value + "\") }");
        //        conditions.Add(nameof(CardVoucherInfo.CreateTime), bson);
        //    }
        //    else
        //    {
        //        if (param.CreateTimeBegin.HasValue && !param.CreateTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.CreateTimeBegin.Value.Date + "\")}");
        //            conditions.Add(nameof(CardVoucherInfo.CreateTime), bson);
        //        }
        //        else if (!param.CreateTimeBegin.HasValue && param.CreateTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$lte\" : new Date(\"" + param.CreateTimeEnd.Value + "\") }");
        //            conditions.Add(nameof(CardVoucherInfo.CreateTime), bson);
        //        }
        //    }

        //    //核销时间
        //    if (param.OperatorTimeBegin.HasValue && param.OperatorTimeEnd.HasValue)
        //    {
        //        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.OperatorTimeBegin.Value.Date + "\"), \"$lte\" : new Date(\"" + param.OperatorTimeEnd.Value + "\") }");
        //        conditions.Add(nameof(CardVoucherInfo.OperatorTime), bson);
        //    }
        //    else
        //    {
        //        if (param.OperatorTimeBegin.HasValue && !param.OperatorTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.OperatorTimeBegin.Value.Date + "\")}");
        //            conditions.Add(nameof(CardVoucherInfo.OperatorTime), bson);
        //        }
        //        else if (!param.OperatorTimeBegin.HasValue && param.OperatorTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$lte\" : new Date(\"" + param.OperatorTimeEnd.Value + "\") }");
        //            conditions.Add(nameof(CardVoucherInfo.OperatorTime), bson);
        //        }
        //    }

        //    //删除时间
        //    if (param.DelTimeBegin.HasValue && param.DelTimeEnd.HasValue)
        //    {
        //        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.DelTimeBegin.Value.Date + "\"), \"$lte\" : new Date(\"" + param.DelTimeEnd.Value + "\") }");
        //        conditions.Add(nameof(CardVoucherInfo.DelTime), bson);
        //    }
        //    else
        //    {
        //        if (param.DelTimeBegin.HasValue && !param.DelTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.DelTimeBegin.Value.Date + "\")}");
        //            conditions.Add(nameof(CardVoucherInfo.DelTime), bson);
        //        }
        //        else if (!param.DelTimeBegin.HasValue && param.DelTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$lte\" : new Date(\"" + param.DelTimeEnd.Value + "\") }");
        //            conditions.Add(nameof(CardVoucherInfo.DelTime), bson);
        //        }
        //    }

        //    //过期时间
        //    if (param.OverdueTimeBegin.HasValue && param.OverdueTimeEnd.HasValue)
        //    {
        //        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.OverdueTimeBegin.Value.Date + "\"), \"$lte\" : new Date(\"" + param.OverdueTimeEnd.Value + "\") }");
        //        conditions.Add(nameof(CardVoucherInfo.OverdueTime), bson);
        //    }
        //    else
        //    {
        //        if (param.OverdueTimeBegin.HasValue && !param.OverdueTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.OverdueTimeBegin.Value.Date + "\")}");
        //            conditions.Add(nameof(CardVoucherInfo.OverdueTime), bson);
        //        }
        //        else if (!param.OverdueTimeBegin.HasValue && param.OverdueTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$lte\" : new Date(\"" + param.OverdueTimeEnd.Value + "\") }");
        //            conditions.Add(nameof(CardVoucherInfo.OverdueTime), bson);
        //        }
        //    }

        //    //生效时间
        //    if (param.EnableTimeBegin.HasValue && param.EnableTimeEnd.HasValue)
        //    {
        //        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.EnableTimeBegin.Value.Date + "\"), \"$lte\" : new Date(\"" + param.EnableTimeEnd.Value + "\") }");
        //        conditions.Add(nameof(CardVoucherInfo.EnableTime), bson);
        //    }
        //    else
        //    {
        //        if (param.EnableTimeBegin.HasValue && !param.EnableTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.EnableTimeBegin.Value.Date + "\")}");
        //            conditions.Add(nameof(CardVoucherInfo.EnableTime), bson);
        //        }
        //        else if (!param.EnableTimeBegin.HasValue && param.EnableTimeEnd.HasValue)
        //        {
        //            var bson = BsonDocument.Parse("{ \"$lte\" : new Date(\"" + param.EnableTimeEnd.Value + "\") }");
        //            conditions.Add(nameof(CardVoucherInfo.EnableTime), bson);
        //        }
        //    }
        //    #endregion

        //    #region 核销人名、商场 或 商户名
        //    if (!string.IsNullOrWhiteSpace(param.OperatorName))
        //    {
        //        //全字匹配
        //        conditions.Add(nameof(CardVoucherInfo.OperatorName), param.OperatorName);
        //        //模糊匹配（like %julia%）
        //        //conditions.Add(BsonDocument.Parse("{" + nameof(CardVoucherInfo.OperatorName) + ":/" + param.OperatorName + "/}"));
        //    }
        //    if (param.OperatorMallOrShopIDList != null && param.OperatorMallOrShopIDList.Count > 0)
        //    {
        //        StringBuilder sb_mallID = new StringBuilder();
        //        StringBuilder sb_shopID = new StringBuilder();
        //        foreach (var omsn in param.OperatorMallOrShopIDList)
        //        {
        //            sb_mallID.Append("{OperatorMallID:\"" + omsn + "\"},");
        //            sb_shopID.Append("{OperatorShopID:\"" + omsn + "\"},");
        //        }
        //        var bson = BsonDocument.Parse("{$or:[" + sb_mallID.ToString() + sb_shopID.ToString().TrimEnd(',') + "]}");
        //        conditions.Add(bson);
        //    }
        //    #endregion

        //    if (param.PlatformType > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.PlatformType), param.PlatformType);
        //    }

        //    if (param.PutInLevelType > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.PutInLevelType), param.PutInLevelType);
        //    }

        //    if (param.Verification != VerificationType.None)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.Verification), param.Verification);
        //    }

        //    if (param.VerificationSource != CouponChangeChannelV2.None)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.VerificationSource), param.VerificationSource);
        //    }

        //    #region 券所属方查询
        //    switch (param.BlevelType)
        //    {
        //        case ContractModel.BlevelType.Mall:  //商场券
        //            conditions.Add(nameof(CardVoucherInfo.LevelType), LevelType.Mall);
        //            conditions.Add(nameof(CardVoucherInfo.CreateLevelType), CreateLevelType.OneSelf);
        //            break;
        //        case ContractModel.BlevelType.GroupToMall:  //集团分配至商场券
        //            conditions.Add(nameof(CardVoucherInfo.LevelType), LevelType.Group);
        //            conditions.Add(nameof(CardVoucherInfo.CreateLevelType), CreateLevelType.Distribution);
        //            break;
        //    }
        //    #endregion

        //    #region 相关MallID查询
        //    if (param.JoinMallIDList != null && param.JoinMallIDList.Count > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.JoinMallIDList), BsonDocument.Parse("{ \"$in\":" + SplicingCondition(param.JoinMallIDList) + "}"));
        //    }
        //    if (param.SendMallIDList != null && param.SendMallIDList.Count > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.MallID), BsonDocument.Parse("{ \"$in\":" + SplicingCondition(param.SendMallIDList) + "}"));
        //    }
        //    if (param.OperatorMallIDIDList != null && param.OperatorMallIDIDList.Count > 0)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.OperatorMallID), BsonDocument.Parse("{ \"$in\":" + SplicingCondition(param.OperatorMallIDIDList) + "}"));
        //    }
        //    #endregion

        //    //券转赠
        //    if (param.IsDonation.HasValue)
        //    {
        //        conditions.Add(nameof(CardVoucherInfo.IsDonation), param.IsDonation);
        //    }

        //    #endregion

        //    #region 查询条件是否在限定时间内再次查询
        //    //注：es的查询条件和mongodb的条件在字符串的表现上不一样，所以此处再做一次限制
        //    bool flag = await uetService.GetByTimeSlot(currentUserID, conditions.ToJson(), _minute, Enum.ExportTaskType.CardVoucherInfoList);
        //    if (flag)
        //    {
        //        return new { success = true, mess = _minute + "分钟内已下载过" };
        //    }
        //    else
        //    {
        //        await SaveUserExport(param.MallID, param.GroupID, currentUserID, conditions.ToJson(), ExportTaskStatus.Queue, null, null, count);
        //        return new { success = true, mess = "请等待一段时间后去下载页面下载" };
        //    }
        //    #endregion
        //}
        //#endregion

        #endregion

        //private void UseStateFilter(BsonDocument conditions, UseCouponState useState)
        //{
        //    if (useState <= 0)
        //    {
        //        return;
        //    }

        //    string nowTimeString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //    switch (useState)
        //    {
        //        case UseCouponState.Normal:
        //            conditions.Add(nameof(CardVoucherInfo.UseState), UseCouponState.Normal);
        //            conditions.Add(nameof(CardVoucherInfo.OverdueTime), BsonDocument.Parse("{ \"$gt\" : new Date(\"" + nowTimeString + "\") }"));
        //            break;
        //        case UseCouponState.Expire:
        //            string useStateString = "[" + (int)UseCouponState.Expire + "," + (int)UseCouponState.Normal + "]";
        //            conditions.Add(nameof(CardVoucherInfo.UseState), BsonDocument.Parse("{ \"$in\":" + useStateString + "}"));
        //            conditions.Add(nameof(CardVoucherInfo.OverdueTime), BsonDocument.Parse("{ \"$lte\" : new Date(\"" + nowTimeString + "\") }"));
        //            break;
        //        default:
        //            conditions.Add(nameof(CardVoucherInfo.UseState), useState);
        //            break;
        //    }
        //}

        #region 券明细列表
        /// <summary>
        /// 处理券明细列表的查询条件
        /// </summary>
        /// <param name="param">券查询条件DTO</param>
        /// <returns></returns>
        public async Task HandleSearchWhere(VoucherDetailsListViewBase param)
        {
            param.EnableTimeEnd = param.EnableTimeEnd.HasValue ? param.EnableTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : param.EnableTimeEnd;
            param.OverdueTimeEnd = param.OverdueTimeEnd != null ? param.OverdueTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : param.OverdueTimeEnd;
            param.CreateTimeEnd = param.CreateTimeEnd != null ? param.CreateTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : param.CreateTimeEnd;
            param.OperatorTimeEnd = param.OperatorTimeEnd != null ? param.OperatorTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : param.OperatorTimeEnd;
            param.DelTimeEnd = param.DelTimeEnd != null ? param.DelTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : param.DelTimeEnd;

            if (param.PutInChannelIDs != null)
            {
                param.PutInChannelIDs = param.PutInChannelIDs.Where(x => x > 0).ToList();
            }
            param.ThirdPartyIDs = GetListBySearchWhereSplit(param.ThirdPartyIDs);
            param.ThirdPartyItemIDs = GetListBySearchWhereSplit(param.ThirdPartyItemIDs);
            param.BussinessIDs = GetListBySearchWhereSplit(param.BussinessIDs);
            param.TraceIDs = GetListBySearchWhereSplit(param.TraceIDs);

            //param.OperatorMallOrShopNameList = GetListBySearchWhereSplit(param.OperatorMallOrShopNameList);

            //将商场券模板编号转换为ID
            if (param.CardVoucherRuleID <= 0 && !string.IsNullOrWhiteSpace(param.RuleNO))
            {
                param.CardVoucherRuleID = await cvrService.GetIDByRuleNo(param.MallID, param.RuleNO);
            }
            //将集团券模板编号转换为ID
            if (param.GroupRuleID <= 0 && !string.IsNullOrWhiteSpace(param.GroupRuleNo))
            {
                param.GroupRuleID = await cvrService.GetIDByGroupRuleNo(param.GroupID, param.GroupRuleNo);
            }
        }

        /// <summary>
        /// 获取单查询条件的多组值查询
        /// </summary>
        /// <param name="list">查询条件</param>
        /// <returns></returns>
        private List<string> GetListBySearchWhereSplit(List<string> list)
        {
            if (list == null) { return list; }
            list = list.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (list.Count != 1) { return list; }

            list = list.First().Split(new char[2] { ';', '；' }).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

            return list;
        }

        /// <summary>
        /// 获取券明细列表页面的券码是否要展示
        /// </summary>
        /// <param name="vcode"></param>
        /// <returns></returns>
        public bool GetVCodeShow(string vcode)
        {
            if (vcode == null || vcode.Trim().Length == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        //#region 拼接导出查询条件
        ///// <summary>
        ///// 拼接导出查询条件
        ///// </summary>
        ///// <param name="list">条件集合</param>
        ///// <returns>查询字符串</returns>
        //private string SplicingCondition(List<string> list)
        //{
        //    string ids = "[";
        //    foreach (var id in list)
        //    {
        //        ids += "\"" + id + "\",";
        //    }

        //    ids = ids.Substring(0, ids.Length - 1);
        //    ids += "]";
        //    return ids;
        //}

        ///// <summary>
        ///// 拼接导出查询条件
        ///// </summary>
        ///// <param name="list">条件集合</param>
        ///// <returns>查询字符串</returns>
        //private string SplicingCondition(List<long> list)
        //{
        //    List<string> stringList = list.Select(x => x.ToString()).ToList();
        //    return SplicingCondition(stringList);
        //}
        //#endregion

        /// <summary>
        /// 存储导出任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="userID">操作用户ID</param>
        /// <param name="queryString">插叙条件字符串</param>
        /// <param name="exportStatus">导出状态</param>
        /// <param name="exportTime">导出时间</param>
        /// <param name="desc">描述</param>
        /// <param name="count">导出数量</param>
        /// <param name="exportTiming">导出定时时间</param>
        /// <returns></returns>
        private async Task<UserExportTask> SaveUserExport(long mallID, long groupID, long userID, string queryString, ExportTaskStatus exportStatus
            , DateTime? exportTime, string desc, long count, DateTime? exportTiming, ExportTaskType exportTaskType)
        {
            //商场层：MallID > 0 
            //集团层：GroupID > 0
            //注：应该要用LevelType来区分，但时间紧急，来不及处理，之后可优化
            if (mallID > 0) { groupID = 0; }

            UserExportTask entity = new UserExportTask
            {
                QueryString = queryString,
                MallID = mallID,
                GroupID = groupID,
                UID = userID,
                ExportTaskType = exportTaskType,
                Status = exportStatus,
                Desc = desc,
                Count = count
            };
            if (exportTime.HasValue) { entity.ExportInTime = exportTime.Value; }
            if (exportTiming.HasValue) { entity.ExportTiming = exportTiming.Value; }
            //插入数据
            await uetService.TaskInsert(entity);

            return entity;
        }


        #region 券模板-适用商户导出
        /// <summary>
        /// 券明细列表导出Excel
        /// </summary>
        /// <param name="param">查询入参</param>
        /// <param name="currentUserID">当前操作用户ID</param>
        /// <returns></returns>
        public async Task<Result> JoinShopExport(JoinShopExportRequest request, long currentUserID)
        {
            DateTime nowTime = DateTime.Now;

            string paramJson = Newtonsoft.Json.JsonConvert.SerializeObject(request);

            //开始查询数据及处理
            Result<CardVoucherRule> ruleResult = await cvrService.GetByCVRIDAndMallID(request.RuleID, request.MallID, request.GroupID);
            if (ruleResult.Code != Code.Success || ruleResult.Data == null)
            {
                //导出任务记录（导出失败）
                string desc = ruleResult.Code == Code.Success ? "当前查询条件下无任何数据" : ruleResult.Message;
                await SaveUserExport(request.MallID, request.GroupID, currentUserID, paramJson, ExportTaskStatus.ExportSuccess, nowTime, desc, 0, null, ExportTaskType.JoinShopExport);
                return ruleResult;
            }
            if (ruleResult.Data.Verification != VerificationType.ShopVerification)
            {
                return new Result() { Code = Code.DataError, Message = "该券模板核销方不是商户，没有适用商户导出" };
            }

            //导出任务记录（导出中）
            UserExportTask userExportTask = await SaveUserExport(request.MallID, request.GroupID, currentUserID, paramJson, ExportTaskStatus.ExportIn, nowTime, null, 1, nowTime, ExportTaskType.JoinShopExport);

            //导出excel
            return await JoinShopExportExcel(ruleResult.Data, currentUserID, userExportTask.ID);
        }



        /// <summary>
        /// 券模板适用商户导出excel
        /// </summary>
        /// <param name="rule">券模板</param>
        /// <returns></returns>
        private async Task<Result> JoinShopExportExcel(CardVoucherRule rule, long currentUserID, long taskID)
        {
            DateTime nowTime = DateTime.Now;

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + "JoinShopExport/" + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/" + nowTime.ToString("HH_mm_ss_fff") + currentUserID + "/";
            string fileName = string.Format("券适用商户列表{0} {1}.xls", rule.RuleNo, nowTime.ToString("yyyyMMddHHmmssfff"));
            //生成DataTable
            var table = DataTableBusiness.JoinShopToDataTableForMc(rule);
            Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);

            try
            {
                #region 将生成的文件上传到 文件服务器
                string fileKey = WebConfig.UploadBaseKey + "/JoinShopExport/" + currentUserID;
                Tuple<string, string, string> uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload, fileKey, tempFilePath + fileName, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                if (!string.IsNullOrEmpty(uploadResult.Item1))
                {
                    return new Result() { Code = Code.Success, Message = uploadResult.Item1 };
                }
                #endregion

                //导出任务记录（导出成功）
                string downloadUrl = uploadResult.Item2 + "?alias=" + fileName;
                await uetService.Success(taskID, downloadUrl);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //导出任务记录（导出失败）
                await uetService.Fail(taskID, ex.ToString());
            }

            return new Result() { Code = Code.Success, Message = "请等待一段时间后去下载页面下载" };
        }
        #endregion
    }
}