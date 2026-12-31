using Mc.Mall.Service.ContractModel;
using Mc.MemberPro.Business;
using Mc.MemberPro.ContractModel.MP.API.Privilege;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.WebSite.Areas.API.Filters;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.MP.WebSite.Areas.API.Controllers
{
    public class MemberPlusPrivilegeAPIController : BaseController
    {
        #region 初始化
        private readonly MemberPlusPrivilegeRepo memberPlusPrivilegeRepo;
        private readonly PrivilegeRecordRepo privilegeRecordRepo;
        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        public MemberPlusPrivilegeAPIController(MemberPlusPrivilegeRepo memberPlusPrivilegeRepo, PrivilegeRecordRepo privilegeRecordRepo
            , CardLevelRepo cardLevelRepo)
        {
            this.memberPlusPrivilegeRepo = memberPlusPrivilegeRepo;
            this.privilegeRecordRepo = privilegeRecordRepo;
            this.cardLevelRepo = cardLevelRepo;
        }

        #endregion

        #region 权益编辑、保存

        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.MemberPlusPrivilegeEdit)]
        public async Task<ResponseModel<PrivilegeEditModel>> Edit(PrivilegeEditRequest request)
        {
            ResponseModel<PrivilegeEditModel> response = new ResponseModel<PrivilegeEditModel>();

            if (request.MallID <= 0)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = "MallID参数有误";
                return response;
            }
            PrivilegeEditModel data = new PrivilegeEditModel();
            MemberPlusPrivilege model = new MemberPlusPrivilege();
            var rulesJson = "";
            if (request.ID > 0)
            {
                model = await memberPlusPrivilegeRepo.GetAsync(t => t.MallID == request.MallID && t.ID == request.ID);
                if (model == null)
                {
                    response.Code = (int)Code.CodeEnum.ParamsError;
                    response.Message = "id参数有误：" + request.ID;
                    return response;
                }
               
            }
            else
            {
                model.MallID = request.MallID;
                await memberPlusPrivilegeRepo.CreateIncIDAsync(model);
            }

            data = Mc.Util.ModelConverter.ConvertObject<MemberPlusPrivilege, PrivilegeEditModel>(model);

            //获取所有可用卡级信息
            var CardLevelList = await cardLevelRepo.GetListAsync(A => A.Del == false && A.Status == 1 && A.MallID == request.MallID);

            if (CardLevelList != null && CardLevelList.Count > 0)
            {
                data.CardLevelList = Mc.Util.ModelConverter.ConvertObject<List<CardLevel>, List<ContractModel.Service.V1.MemberPlus.CardLevel>>(CardLevelList);
            }

            response.Data = data;
            return response;
        }

        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.MemberPlusPrivilegeEdit)]
        public async Task<ResponseModel<long>> DoSave(MemberPlusPrivilege model)
        {
            ResponseModel<long> response = new ResponseModel<long>();

            try
            {
                Valid(model);
                AdjustData(model);

                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;

                long returnID = model.ID;

                var exist =await memberPlusPrivilegeRepo.GetAsync(x => x.ID == model.ID);

                if (exist==null)
                {
                    model.Status = 1;//默认启用
                    await memberPlusPrivilegeRepo.InsertAsync(model, userID, userName);
                    returnID = model.ID;
                }
                else
                {
                    var originModel = await memberPlusPrivilegeRepo.GetAsync(x => x.ID == model.ID && x.Del == false);
                    if (originModel == null)
                    {
                        response.Code = (int)Code.CodeEnum.ParamsError;
                        response.Message = "参数错误，数据不存在！ID:" + model.ID;
                        return response;
                    }

                    var oldomcc = originModel.ToBsonDocument();
                    var originMallID = originModel.MallID;
                    var originCreatorID = originModel.CreatorID;
                    var originCreator = originModel.Creator;
                    var originCreateTime = originModel.CreateTime;

                    originModel = model;
                    originModel.MallID = originMallID;
                    originModel.CreatorID = originCreatorID;
                    originModel.Creator = originCreator;
                    originModel.CreateTime = originCreateTime;
                    originModel.Status = 0;
                    await memberPlusPrivilegeRepo.UpdateAsync(x => x.ID == originModel.ID, originModel, oldomcc, userID, userName);
                }

                response.Data = returnID;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = ex.Message;
                return response;
            }
        }

        private bool Valid(MemberPlusPrivilege model)
        {
            #region 基本数据
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (string.IsNullOrWhiteSpace(model.Name) || model.Name.Trim().Length > 10)
            {
                throw new Exception("请填写权益名称！最多10个字");
            }
            if (!string.IsNullOrWhiteSpace(model.SubName) && model.SubName.Trim().Length > 10)
            {
                throw new Exception("副标题最多10个字！");
            }
            if (string.IsNullOrWhiteSpace(model.Photo))
            {
                throw new Exception("请上传权益图标！");
            }
            if (model.PrivilegeType == 0)
            {
                throw new Exception("请选择权益类型！");
            }
            if (model.IncludeAllCardConfig == false && model.SupportCardList == "")
            {
                throw new Exception("至少选择一个支持的付费会员卡级！");
            }
            if (model.ShowForever == false && (model.ShowStartTime == null || model.ShowEndTime == null))
            {
                throw new Exception("请选择展示开始和截止时间");
            }
            if (model.ShowEndTime != null && model.ShowEndTime.Value <= DateTime.Now)
            {
                throw new Exception("截止时间应晚于当前时间");
            }
            #endregion


            var bItems = GetNeedItems(model);
            var i = 0;
            var bPagetype = bItems[i++];
            var bContent = bItems[i++];
            var bProcessbar = bItems[i++];
            var bBottommenu = bItems[i++];
            var bThirdpageurl = bItems[i++];
            var bAutomarketing = bItems[i++];

            if (bContent && string.IsNullOrWhiteSpace(model.Content))
            {
                throw new Exception("请填写权益详情！");
            }
            //if (bProcessbar && model.ProgressBarVisible && (model.ProgressBarCount <= 0 || model.ProgressBarCount > 999))
            //{
            //    throw new Exception("进度条权益总次数 填写有误！请输入正整数，不超过999");
            //}
            if (bBottommenu && model.BottomMenuVisible)
            {
                if (string.IsNullOrWhiteSpace(model.BottomMenuName) || model.BottomMenuName.Trim().Length > 15)
                {
                    throw new Exception("请填写底部按钮名称！最多15个字");
                }
                if (string.IsNullOrWhiteSpace(model.BottomMenuUrl) || !Utils.IsURL(model.BottomMenuUrl))
                {
                    throw new Exception("底部按钮跳转地址 填写有误！请检查");
                }
            }
            if (bThirdpageurl && (string.IsNullOrWhiteSpace(model.ThirdPageUrl) || !Utils.IsURL(model.ThirdPageUrl)))
            {
                throw new Exception("外部页面地址 填写有误！请检查");
            }
            if (bAutomarketing)
            {
                if (model.AutoMarketingRules == null || model.AutoMarketingRules.Count == 0)
                {
                    throw new Exception("请填写营销规则！");
                }
                if (model.AutoMarketingRules.Exists(t => t.Cost != 0 && (t.Cost <= 0 || t.Cost > 99999.99 || Utils.GetDigitCount(t.Cost) > 2) || Utils.ContainEScientific(t.Cost)))
                {
                    throw new Exception("营销规则的发放内容对应价值 填写有误！请输入正数，小数点后最多两位，不超过9999.99");
                }

                var array = model.AutoMarketingRules.GroupBy(t => t.RuleID).Select(t => new { t.Key, Count = t.Count() }).Where(t => t.Count > 1).Select(t => t.Key).ToArray();
                if (array.Length > 0)
                {
                    throw new Exception("营销规则列表中的营销规则id有重复，请检查！");
                }
            }

            return true;
        }

        private void AdjustData(MemberPlusPrivilege model)
        {
            model.Name = model.Name.Trim();
            model.SubName = model.SubName?.Trim();
            model.Content = model.Content?.Trim();
            model.BottomMenuUrl = model.BottomMenuUrl?.Trim();
            model.ThirdPageUrl = model.ThirdPageUrl?.Trim();

            var bItems = GetNeedItems(model);
            var i = 0;
            var bPagetype = bItems[i++];
            var bContent = bItems[i++];
            var bProcessbar = bItems[i++];
            var bBottommenu = bItems[i++];
            var bThirdpageurl = bItems[i++];
            var bAutomarketing = bItems[i++];

            if (!bPagetype)
            {
                model.PageType = 0;
            }
            if (!bContent)
            {
                model.Content = "";
            }
            if (!bProcessbar)
            {
                model.ProgressBarVisible = false;
            }
            if (!bProcessbar || !model.ProgressBarVisible)
            {
                model.ProgressBarCount = 0;
            }
            if (!bBottommenu)
            {
                model.BottomMenuVisible = false;
            }
            if (!bBottommenu || !model.BottomMenuVisible)
            {
                model.BottomMenuName = "";
                model.BottomMenuUrl = "";
            }
            if (!bThirdpageurl)
            {
                model.ThirdPageUrl = "";
            }
            if (!bAutomarketing)
            {
                model.AutoMarketingRules = null;
            }

            if (!string.IsNullOrWhiteSpace(model.Content))
            {
                model.Content = HttpUtility.UrlDecode(model.Content);
            }
        }

        private bool[] GetNeedItems(MemberPlusPrivilege model)
        {
            var rightType = model.PrivilegeType;
            var pageType = model.PageType;

            var bPagetype = false;
            var bContent = false;
            var bProcessbar = false;
            var bBottommenu = false;
            var bThirdpageurl = false;
            var bAutomarketing = false;

            bPagetype = true;
            bContent = true;
            bBottommenu = true;
            bProcessbar = true;
            switch (rightType)
            {
                case PrivilegeType.ShowOnly://只展示
                    if (pageType == PlusPrivilegePageType.Url3rd)
                    {
                        bContent = true;
                        bBottommenu = false;
                        bThirdpageurl = true;
                    }
                    bProcessbar = false;
                    break;

                case PrivilegeType.Third_Party://第三方权益
                    if (pageType == PlusPrivilegePageType.Url3rd)
                    {
                        bContent = true;
                        bBottommenu = false;
                        bThirdpageurl = true;
                        bProcessbar = false;
                    }
                    break;

                case PrivilegeType.Marketing_Automation://智能营销
                    bPagetype = false;
                    bAutomarketing = true;
                    break;
                case PrivilegeType.JoinRight://参与资格类权益
                    bPagetype = false;
                    bAutomarketing = true;
                    bBottommenu = false;
                    break;

                default:
                    break;
            }

            return new bool[] { bPagetype, bContent, bProcessbar, bBottommenu, bThirdpageurl, bAutomarketing };
        }


        #endregion

        #region 付费会员权益列表、禁启用、修改权重
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.MemberPlusPrivilegeList)]
        public async Task<ResponseModel<PrivilegeGetListResponse>> GetList(PrivilegeGetListRequest request)
        {
            ResponseModel<PrivilegeGetListResponse> response = new ResponseModel<PrivilegeGetListResponse>();

            if (request.MallID <= 0)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = "MallID参数有误";
                return response;
            }

            var list = await memberPlusPrivilegeRepo.GetList(request.MallID, request.Name,request.PrivilegeType,request.Status,request.ShowStartTime,request.ShowEndTime,
                pageIndex:request.PageIndex,pageSize:request.PageSize);
            long count = await memberPlusPrivilegeRepo.GetCount(request.MallID, request.Name, request.PrivilegeType, request.Status, request.ShowStartTime, request.ShowEndTime);


            var allCardLevel =await cardLevelRepo.GetListAsync(x => x.MallID == request.MallID && x.Status == 1 && x.Del==false);

            List<PrivilegeGetListModel> models = new List<PrivilegeGetListModel>();
            foreach (var item in list)
            {
                PrivilegeGetListModel model = Mc.Util.ModelConverter.ConvertObject<MemberPlusPrivilege, PrivilegeGetListModel>(item);

                if (model.IncludeAllCardConfig)
                {
                    model.SupportCardList = "全部付费会员";
                }
                else if(string.IsNullOrEmpty(model.SupportCardList)==false)
                {
                    var cardLevelIds= model.SupportCardList.Split(',').ToList().Select(x => Convert.ToInt64(x)).ToList();
                    var supporCardList = allCardLevel.Where(x => cardLevelIds.Contains(x.ID)).ToList();
                    model.SupportCardList = String.Join(",", supporCardList.Select(x => x.CardLevelName).ToList());
                }
                models.Add(model);
            }

            PrivilegeGetListResponse data = new PrivilegeGetListResponse();
            data.List = models;
            data.Count = count;
            data.PageIndex = request.PageIndex;
            data.PageSize = request.PageSize;

            response.Data = data;

            return response;
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.MemberPlusPrivilegeEdit)]
        public async Task<ResponseModel> ChangeStatus(PrivilegeChangeStatusRequest request)
        {
            ResponseModel response = new ResponseModel();

            try
            {
                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;
                var now = DateTime.Now;

                if (request.Status != -1 && request.Status != 0 && request.Status != 1)
                {
                    response.Code = (int)Code.CodeEnum.ParamsError;
                    response.Message = "参数有误，status：" + request.Status;
                    return response;
                }

                var model = await memberPlusPrivilegeRepo.GetAsync(t => t.MallID == request.MallID && t.ID == request.ID && t.Del == false);
                if (model == null)
                {
                    response.Code = (int)Code.CodeEnum.ParamsError;
                    response.Message = "找不到数据，id：" + request.ID;
                    return response;
                }
                if (request.Status == 1)
                {//启用时，检查营销规则是否重复
                    var otherEnabledList = await memberPlusPrivilegeRepo.GetListAsync(t => t.MallID == request.MallID && t.Del == false && t.Status == 1 && t.ID != request.ID && t.AutoMarketingRules != null);
                    ValidDuplication_MarketingRule(model, otherEnabledList);
                }

                var oldomcc = model.ToBsonDocument();
                model.UpdatorID = userID;
                model.Updator = userName;
                model.UpdateTime = DateTime.Now;
                if (request.Status == -1)
                {
                    model.Del = true;
                }
                else
                {
                    model.Status = request.Status;
                }
                await memberPlusPrivilegeRepo.UpdateAsync(x => x.ID == model.ID, model, oldomcc, userID, userName);

                var aUpdate = MemberPlusPrivilegeRepo.Update.Set("UpdatorID", userID)
                    .Set("Updator", userName)
                    .Set("UpdateTime", now);
                aUpdate = request.Status == -1 ? aUpdate.Set("Del", true) : aUpdate.Set("Status", request.Status);
                await memberPlusPrivilegeRepo.FindOneAndUpdateAsync(x => x.ID == request.ID && x.Del == false, aUpdate, 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                
            }
            catch (Exception ex)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = ex.Message;
                return response;
            }

            return response;
        }

        /// <summary>
        /// 修改排序值
        /// </summary>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.MemberPlusPrivilegeEdit)]
        public async Task<ResponseModel> ChangeRank(PrivilegeChangeRankRequest request)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;
                var now = DateTime.Now;

                var model = await memberPlusPrivilegeRepo.GetAsync(t => t.MallID == request.MallID && t.ID == request.ID && t.Del == false);
                if (model == null)
                {
                    response.Code = (int)Code.CodeEnum.ParamsError;
                    response.Message = "找不到数据，id：" + request.ID;
                    return response;
                }

                var oldomcc = model.ToBsonDocument();
                model.UpdatorID = userID;
                model.Updator = userName;
                model.UpdateTime = DateTime.Now;
                model.Rank = request.Rank;
                await memberPlusPrivilegeRepo.UpdateAsync(x => x.ID == model.ID, model, oldomcc, userID, userName);
            }
            catch (Exception ex)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = ex.Message;
                return response;
            }

            return response;
        }

        /// <summary>
        /// 开启时验证：自动化营销的规则id与现有已生效的权益是否有重复的
        /// </summary>
        private bool ValidDuplication_MarketingRule(MemberPlusPrivilege target, List<MemberPlusPrivilege> enabledList)
        {
            if (target.AutoMarketingRules == null || enabledList == null || enabledList.Count == 0 || target.PrivilegeType!=PrivilegeType.Marketing_Automation)
            {
                return true;
            }

            var bDup = false;
            foreach (var rule in target.AutoMarketingRules)
            {
                bDup = enabledList.Exists(t => t.AutoMarketingRules.Exists(x => x.RuleID == rule.RuleID));
                if (bDup)
                {
                    throw new Exception(string.Format("该权益营销规则id与其他生效中的权益重复，无法生效。重复权益id：{0}", rule.RuleID));
                }
            }
            return !bDup;
        }
        #endregion
    }
}