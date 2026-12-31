using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Request;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 勋章优惠
    /// </summary>
    public class MemberActivityBusiness
    {
        #region GetInstance

        private static Lazy<MemberActivityBusiness> _instance = new Lazy<MemberActivityBusiness>(() => new MemberActivityBusiness());
        public static MemberActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();
        MemberRuleRepository medalRuleRep => RepositoryContainer.Resolve<MemberRuleRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();
        #endregion

        /// <summary>
        /// 获取勋章列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetMedalsDto>> GetMedals(GetMedalsRequest request)
        {
            PageResult<List<GetMedalsDto>> result = new PageResult<List<GetMedalsDto>>();
            result.Data = new List<GetMedalsDto>();
            var activities = memberActivityRep.GetList(request.MallId, request.ActivityType, request.Name, request.BeginTime, request.EndTime, request.IsOnline, request.PageIndex, request.PageSize);
            if (activities.Count == 0) { return result; }
            var rules = medalRuleRep.GetListByIds(activities.Select(x => x.ID).ToList());

            foreach (var item in activities)
            {
                GetMedalsDto dto = ConvertToDto(item, rules.Where(x => x.ActivityId == item.ID).ToList());
                result.Data.Add(dto);
            }
            long count = memberActivityRep.GetCount(request.MallId, request.ActivityType, request.Name, request.BeginTime, request.EndTime, request.IsOnline);
            result.Count = Convert.ToInt32(count);
            return result;
        }

        /// <summary>
        /// 勋章保存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result> SaveActivity(SaveMedalActivityRequest request, long uid, string uName)
        {
            //数据校验
            var result = CheckData(request);
            if (result.Code != CodeEnum.Success) { return result; }
            //勋章更新 防止寻找的名称有调整
            await UpdateMedalName(request);
            await UpdateCardName(request);
            if (request.ID == 0) { return AddData(request, uid, uName); }
            return UpdataData(request, uid, uName);
        }

        /// <summary>
        /// 更新卡级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task UpdateCardName(SaveMedalActivityRequest request)
        {
            if (request.ActivityType != MemberActivityType.Member)
            {
                return;
            }
            try
            {
                var tup = ProductBusiness.GetInstance.GetCardLevelByMallID(request.MallId);
                foreach (var item in request.Rules)
                {
                    foreach (var it in item.ConditionList)
                    {
                        if (it.IsPro)
                        {
                            it.Title = string.IsNullOrWhiteSpace(tup.Item3) ? it.Title : tup.Item3;
                            it.Name = tup.Item2?.FirstOrDefault(x => x.ID == it.Id)?.CardLevelName ?? it.Name;
                        }
                        else
                        {
                            it.Name = tup.Item1?.FirstOrDefault(x => x.ID == it.Id)?.Title ?? it.Name;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 更新商场勋章名称
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task UpdateMedalName(SaveMedalActivityRequest request)
        {
            if (request.ActivityType != MemberActivityType.Medal) { return; }
            var mallMedalReult = await GetMallMedalService.GetInstance.Execute(new GetMallMedalRequest
            {
                mallID = request.MallId,
                status = 1,
            }, request.MallId, request.MallId + "");
            //若接口失败 不做调整
            if (mallMedalReult.Code != 1)
            {
                return;
            }
            var medalList = request.Rules.SelectMany(x => x.ConditionList).ToList();
            foreach (var item in medalList)
            {
                item.Name = mallMedalReult.Data.FirstOrDefault(x => x.Id == item.Id)?.Name ?? item.Name;
            }

        }


        /// <summary>
        /// 获取相同时段参与的商品或商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<MemberSamePeriodDTO> GetSamePeriod(MemberSamePeriodRequest request)
        {
            var result = new Result<MemberSamePeriodDTO>();
            var avtivities = memberActivityRep.GetDuplicateActs(request.ActivityId, request.MallId, request.BeginTime, request.EndTime, request.ActivityType);
            if (avtivities.Count == 0) { return result; }
            result.Data = new MemberSamePeriodDTO();
            foreach (var act in avtivities)
            {
                if (act.JoinType == MedalJoinType.Shop) { result.Data.ShopIDList.AddRange(act.JoinItems.Select(x => x.ShopId).ToList()); }
                else if (act.JoinType == MedalJoinType.Product)
                {
                    result.Data.ProductList.AddRange(act.JoinItems.Select(x => new SamePeriodProductDTO
                    {
                        ProductID = x.ProductId,
                        ShopID = x.ShopId,
                        SkuID = x.SkuId
                    }).ToList());
                }
            }
            return result;
        }

        /// <summary>
        /// 获取勋章活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<MedalDto> GetInfo(GetInfoRequest request)
        {
            Result<MedalDto> result = new Result<MedalDto>();
            var entity = memberActivityRep.GetInfo(request.MallId, request.ActivityId);
            if (entity == null)
            {
                result.SetError("数据不存在");
                return result;
            }
            result.Data = Web.Util.ModelConverter.ConvertObject<MemberActivity, MedalDto>(entity);
            result.Data.ItemDtos = GetJoinItemDto(request, entity);
            result.Data.RuleDtos = GetRuleDto(entity);
            return result;
        }


        /// <summary>
        /// 获取商场得所有可用勋章
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Result<List<MallMedalDto>>> GetMallMedals(long mallId)
        {
            var result = new Result<List<MallMedalDto>>();
            var mallMedals = await GetMallMedalService.GetInstance.Execute(new GetMallMedalRequest
            {
                mallID = mallId,
                status = 1
            }, mallId, mallId + "");
            if (mallMedals.Code != 1)
            {
                result.SetError("获取商场勋章失败");
                return result;
            }
            result.Data = new List<MallMedalDto>();
            foreach (var item in mallMedals.Data)
            {
                result.Data.Add(new MallMedalDto
                {
                    Id = item.Id,
                    Name = item.Name
                });
            }

            return result;
        }

        /// <summary>
        /// 活动上下架
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        public Result Online(MemberActOnlineRequest request, long uid, string uName)
        {
            var result = new Result();
            var entity = memberActivityRep.GetBase(request.MallId, request.ActivityId);
            if (entity == null)
            {
                result.SetError("数据不存在，刷新后重试");
                return result;
            }
            if (entity.IsOnline == request.IsOnline)
            {
                result.SetError($"活动已{(request.IsOnline ? "上线" : "下线")}，请勿重复操作");
                return result;
            }
            memberActivityRep.UpdateOne(x => x.ID == request.ActivityId, x => x.Set(t => t.IsOnline, request.IsOnline)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
            return result;
        }

        /// <summary>
        /// 删除活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="isOnline"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <returns></returns>
        public Result DelActivity(MemberActDelRequest request, long uid, string uName)
        {
            var result = new Result();
            var entity = memberActivityRep.GetBase(request.MallId, request.ActivityId);
            if (entity == null)
            {
                result.SetError("数据不存在，刷新后重试");
                return result;
            }
            memberActivityRep.UpdateOne(x => x.ID == request.ActivityId, x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
          .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
            medalRuleRep.UpdateMany(x => x.ActivityId == request.ActivityId && x.Status != Mc.Mall.Enum.Status.Deleted, x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
            return result;
        }

        /// <summary>
        /// 勋章活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Export(GetMedalsRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = request.ActivityType == MemberActivityType.Medal ? DownLoadType.MedalList : DownLoadType.MemberPromotionList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallId, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/moneyOff/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetMedals(request).Count;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }

            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;

            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetMedals(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                if (request.ActivityType == MemberActivityType.Member)
                {
                    ToExcelForMember(searchResult.Data, tempFilePath, fileName);
                }
                else
                {
                    ToExcel(searchResult.Data, tempFilePath, fileName);
                }
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;
        }


        #region private

        /// <summary>
        /// 获取活动规则
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private List<MemberRuleDto> GetRuleDto(MemberActivity entity)
        {
            var list = new List<MemberRuleDto>();
            var rules = medalRuleRep.GetListByIds(new List<long> { entity.ID });
            foreach (var item in rules)
            {
                List<RuleItem> ruleList = new List<RuleItem>();
                if (item.RuleList != null && item.RuleList.Count > 0)
                {
                    ruleList = ModelConverter.ConvertObject<List<MemberRuleItem>, List<RuleItem>>(item.RuleList);
                }
                list.Add(new MemberRuleDto
                {
                    ConditionPrice = item.ConditionPrice,
                    PromotionLimit = item.PromotionLimit,
                    Promotion = item.Promotion,
                    PromotionType = item.PromotionType,
                    RuleId = item.ID,
                    ConditionList = Web.Util.ModelConverter.ConvertObject<List<MemberCondition>, List<ConditionDto>>(item.ConditionList),
                    RuleList = ruleList
                });
            }
            return list;
        }

        /// <summary>
        /// 获取活动参与 商品或商户
        /// </summary>
        /// <param name="request"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private List<JoinItemDto> GetJoinItemDto(GetInfoRequest request, MemberActivity entity)
        {
            var list = new List<JoinItemDto>();
            if (entity.JoinType == Enum.MedalJoinType.Product)
            {
                var products = ProductBusiness.GetInstance.GetProductDefault(request.MallId, entity.JoinItems.Select(x => x.ProductId).ToList(), entity.JoinItems.Select(x => x.SkuId).ToList());
                var shops = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallId, entity.JoinItems.Select(x => x.ShopId).ToList());
                foreach (var item in entity.JoinItems)
                {
                    var product = products.FirstOrDefault(x => x.PropertyValueIds == item.SkuId);
                    if (product == null) { continue; }
                    var shop = shops.FirstOrDefault(x => x.ShopID == item.ShopId);
                    list.Add(new JoinItemDto
                    {
                        SkuId = product.PropertyValueIds,
                        ProductId = product.ProductID,
                        ShopId = shop?.ShopID ?? 0,
                        SkuName = product.PropertyValueNames,
                        ProductCode = product.ProductCode,
                        Url = product.PhotoFullUrl,
                        Store = product.StoreCount,
                        SumPrice = product.SumPrice,
                        ProductName = product.ProductName,
                        ShopName = shop?.ShopName ?? ""
                    });
                }
            }
            else
            {
                foreach (var item in entity.JoinItems)
                {
                    list.Add(new JoinItemDto
                    {
                        ShopId = item.ShopId,
                    });
                }
            }

            return list;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="item"></param>
        /// <param name="rules"></param>
        /// <returns></returns>
        private GetMedalsDto ConvertToDto(MemberActivity item, List<MemberRule> rules)
        {
            var dto = new GetMedalsDto();
            dto = Web.Util.ModelConverter.ConvertObject<MemberActivity, GetMedalsDto>(item);
            dto.RuleDtos = new List<MemberRuleDto>();
            foreach (var rule in rules)
            {
                MemberRuleDto model = Web.Util.ModelConverter.ConvertObject<MemberRule, MemberRuleDto>(rule);
                model.RuleId = rule.ID;
                dto.RuleDtos.Add(model);
            }
            dto.RuleDtos = dto.RuleDtos.OrderBy(x => x.RuleId).ToList();

            return dto;
        }

        /// <summary>
        /// 新增數據
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <returns></returns>
        private Result AddData(SaveMedalActivityRequest request, long uid, string uName)
        {
            var result = new Result();
            try
            {
                MemberActivity actEntity = new MemberActivity();
                actEntity.MallID = request.MallId;
                actEntity.Name = request.Name;
                actEntity.OpenBudget = request.OpenBudget;
                actEntity.BudgetDesc = request.BudgetDesc;
                actEntity.TotalBudget = Convert.ToInt64(request.TotalBudget * 100);
                actEntity.RemainBudget = actEntity.TotalBudget;
                actEntity.ActivityType = request.ActivityType;
                actEntity.BeginTime = request.BeginTime;
                actEntity.EndTime = request.EndTime;
                actEntity.JoinType = request.JoinType;
                actEntity.RuleType = request.RuleType;
                actEntity.FoldConfigList = request.FoldConfigList;
                actEntity.JoinItems = Web.Util.ModelConverter.ConvertObject<List<MedalJoinDto>, List<MemberJoinItem>>(request.JoinItems);
                actEntity.Creator = uName;
                actEntity.CreatorID = uid;
                actEntity.Updator = uName;
                actEntity.UpdatorID = uid;
                memberActivityRep.Insert(actEntity);
                AddRules(request.MallId, actEntity.ID, request.Rules, uid, uName);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }
            return result;
        }

        /// <summary>
        /// 添加活动规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="rules"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        private void AddRules(long mallId, long id, List<MemberRuleDto> rules, long uid, string uName)
        {
            List<MemberRule> ruleList = new List<MemberRule>();
            foreach (var item in rules)
            {
                var ruleItemList = new List<MemberRuleItem>();
                if (item.RuleList != null && item.RuleList.Count > 0)
                {
                    ruleItemList = Web.Util.ModelConverter.ConvertObject<List<RuleItem>, List<MemberRuleItem>>(item.RuleList);
                }
                ruleList.Add(new MemberRule()
                {
                    ActivityId = id,
                    MallId = mallId,
                    ConditionPrice = item.ConditionPrice,
                    PromotionLimit = item.PromotionLimit,
                    Promotion = item.Promotion,
                    PromotionType = item.PromotionType,
                    Creator = uName,
                    CreatorID = uid,
                    Updator = uName,
                    UpdatorID = uid,
                    ConditionList = Web.Util.ModelConverter.ConvertObject<List<ConditionDto>, List<MemberCondition>>(item.ConditionList),
                    RuleList = ruleItemList
                });
            }
            if (ruleList.Count > 0)
            {
                medalRuleRep.InsertBatch(ruleList);
            }
        }

        /// <summary>
        /// 活动更新
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <returns></returns>
        private Result UpdataData(SaveMedalActivityRequest request, long uid, string uName)
        {
            var result = new Result();
            var entity = memberActivityRep.GetBase(request.MallId, request.ID);
            if (entity == null)
            {
                result.SetError("参数有误");
                return result;
            }

            if (entity.IsOnline)
            {
                result.SetError("活动已上线，请下线后操作");
                return result;
            }
            try
            {
                var totalBudget = Convert.ToInt64(request.TotalBudget * 100);
                List<MemberJoinItem> joinItems = Web.Util.ModelConverter.ConvertObject<List<MedalJoinDto>, List<MemberJoinItem>>(request.JoinItems);
                long incBudget = totalBudget - entity.TotalBudget;
                memberActivityRep.UpdateOne(x => x.ID == request.ID,
                   x => x.Set(t => t.JoinType, request.JoinType).Set(t => t.Name, request.Name)
                   .Set(t => t.RuleType, request.RuleType).Set(t => t.JoinItems, joinItems)
                   .Set(t => t.ActivityType, request.ActivityType).Set(t => t.BeginTime, request.BeginTime)
                   .Set(t => t.BudgetDesc, request.BudgetDesc)
                   .Inc(t => t.TotalBudget, incBudget)
                   .Inc(t => t.RemainBudget, incBudget)
                   .Set(t => t.FoldConfigList, request.FoldConfigList)
                   .Set(t => t.EndTime, request.EndTime).Set(t => t.UpdateTime, DateTime.Now)
                   .Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));

                UpdataRules(request.MallId, request.ID, request.Rules, uid, uName);

            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }
            return result;
        }

        /// <summary>
        /// 更新活动规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="rules"></param>
        private void UpdataRules(long mallId, long activityId, List<MemberRuleDto> rules, long uid, string uName)
        {
            var rulesList = medalRuleRep.GetList(x => x.MallId == mallId && x.ActivityId == activityId && x.Status == Mc.Mall.Enum.Status.Normal);
            var ruleIds = rules.Where(x => x.RuleId > 0).Select(x => x.RuleId);
            var ruleListIds = rulesList.Select(x => x.ID);
            //取交集
            var exitIds = ruleIds.Intersect(ruleListIds).ToList();
            var delIds = ruleListIds.Except(exitIds).ToList();
            //逻辑删除
            if (delIds.Count() > 0)
            {
                medalRuleRep.UpdateMany(x => delIds.Contains(x.ID), x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
            }
            //修改规则
            foreach (var id in exitIds)
            {
                var info = rules.FirstOrDefault(x => x.RuleId == id);
                var ruleItemList = new List<MemberRuleItem>();
                if (info.RuleList != null && info.RuleList.Count > 0)
                {
                    ruleItemList = Web.Util.ModelConverter.ConvertObject<List<RuleItem>, List<MemberRuleItem>>(info.RuleList);
                }
                List<MemberCondition> conditions = Web.Util.ModelConverter.ConvertObject<List<ConditionDto>, List<MemberCondition>>(info.ConditionList);
                medalRuleRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.PromotionLimit, info.PromotionLimit)
                .Set(t => t.PromotionType, info.PromotionType)
                .Set(t => t.RuleList, ruleItemList)
                .Set(t => t.Promotion, info.Promotion)
                .Set(t => t.ConditionPrice, info.ConditionPrice).Set(t => t.ConditionList, conditions)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
            }
            //新增
            var newIds = ruleIds.Except(exitIds).ToList();
            newIds.AddRange(rules.Where(x => x.RuleId == 0).Select(x => x.RuleId).ToList());
            if (newIds.Count() > 0)
            {
                AddRules(mallId, activityId, rules.Where(x => newIds.Contains(x.RuleId)).ToList(), uid, uName);
            }
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(SaveMedalActivityRequest request)
        {
            var result = new Result();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                result.SetError("活动名称不能为空");
                return result;
            }

            if (request.BeginTime == default(DateTime) || request.EndTime == default(DateTime))
            {
                result.SetError("活动时间不能为空");
                return result;
            }
            if (request.BeginTime >= request.EndTime)
            {
                result.SetError("活动时间开始时间不能大于结束时间");
                return result;
            }

            if (request.JoinItems == null || request.JoinItems.Count == 0)
            {
                result.SetError("参与商品或者商户不能为空");
                return result;
            }

            if (request.Rules == null || request.Rules.Count == 0)
            {
                result.SetError($"请选择参与活动的{(request.ActivityType == MemberActivityType.Medal ? "勋章" : "卡级")}");
                return result;
            }
            if (request.ActivityType == MemberActivityType.Medal && request.RuleType != MedalRuleType.OnlyForVip && request.RuleType != MedalRuleType.Promotion && request.RuleType != MedalRuleType.VipPromotion)
            {
                result.SetError($"请选择活动规则");
                return result;
            }
            if (request.ActivityType == MemberActivityType.Member && request.RuleType != MedalRuleType.StepMoneyOff && request.RuleType != MedalRuleType.CycleMoneyOff)
            {
                result.SetError($"请选择优惠规则");
                return result;
            }
            if (request.ActivityType == MemberActivityType.Medal)
            {
                if ((request.RuleType == MedalRuleType.Promotion || request.RuleType == MedalRuleType.VipPromotion) && request.Rules.Any(t => t.Promotion <= 0))
                {
                    result.SetError("优惠折扣或金额必须大于0，最多支持两位小数");
                    return result;
                }

                if ((request.RuleType == MedalRuleType.Promotion || request.RuleType == MedalRuleType.VipPromotion) && request.Rules.Any(t => t.PromotionType == MedalPromotionType.Discount && t.Promotion > 9.9))
                {
                    result.SetError("优惠折扣请勿超过9.9折");
                    return result;
                }

                if ((request.RuleType == MedalRuleType.Promotion || request.RuleType == MedalRuleType.VipPromotion) && request.Rules.Any(t => t.PromotionType == MedalPromotionType.Discount && GetPointDigits((decimal)t.Promotion) > 1))
                {
                    result.SetError("优惠折扣最多支持1位小数");
                    return result;
                }
                if ((request.RuleType == MedalRuleType.Promotion || request.RuleType == MedalRuleType.VipPromotion) && request.Rules.Any(t => t.PromotionType == MedalPromotionType.Money && GetPointDigits((decimal)t.Promotion) > 2))
                {
                    result.SetError("优惠金额最多支持2位小数");
                    return result;
                }

                if (request.Rules.Any(t => t.PromotionType == MedalPromotionType.Money && t.Promotion > t.ConditionPrice && t.ConditionPrice > 0))
                {
                    result.SetError("优惠金额必须小于优惠门槛金额");
                    return result;
                }
                if (request.Rules.Any(t => t.PromotionType == MedalPromotionType.Money && t.Promotion > t.PromotionLimit))
                {
                    result.SetError("优惠金额必须小于单笔订单上限");
                    return result;
                }
                request.OpenBudget = false;
                request.BudgetDesc = "";
                request.TotalBudget = 0;
            }
            else
            {
                if (request.Rules.Exists(x => x.RuleList == null || x.RuleList.Count == 0))
                {
                    result.SetError($"缺少优惠信息");
                    return result;
                }
                if (request.Rules.Exists(x => x.RuleList.Any(t => t.Promotion <= 0)))
                {
                    result.SetError($"优惠折扣或金额必须大于0，最多支持两位小数");
                    return result;
                }
                if (request.Rules.Exists(t => t.RuleList.Any(x => x.PromotionType == MedalPromotionType.Discount && x.Promotion > 9.9)))
                {
                    result.SetError("优惠折扣请勿超过9.9折");
                    return result;
                }
                if (request.Rules.Exists(t => t.RuleList.Any(x => x.PromotionType == MedalPromotionType.Discount && GetPointDigits((decimal)x.Promotion) > 1)))
                {
                    result.SetError("优惠折扣最多支持1位小数");
                    return result;
                }
                if (request.Rules.Exists(t => t.RuleList.Any(x => x.PromotionType == MedalPromotionType.Money && GetPointDigits((decimal)x.Promotion) > 2)))
                {
                    result.SetError("优惠金额最多支持2位小数");
                    return result;
                }
                if (request.Rules.Exists(x => x.RuleList.Any(t => t.PromotionType == MedalPromotionType.Money && t.Promotion > t.ConditionPrice && t.ConditionPrice > 0)))
                {
                    result.SetError("优惠金额必须小于优惠门槛金额");
                    return result;
                }
                if (request.RuleType == MedalRuleType.CycleMoneyOff && request.Rules.Any(t => t.RuleList.Any(x => x.ConditionPrice <= 0)))
                {
                    result.SetError($"循环满减门槛值需大于0");
                    return result;
                }
                if (request.RuleType == MedalRuleType.CycleMoneyOff && request.Rules.Exists(x => x.RuleList.Count > 1))
                {
                    result.SetError($"循环满减每种条件最多仅有1级优惠");
                    return result;
                }
                if (request.Rules.Exists(x => x.RuleList.Count > 5))
                {
                    result.SetError($"每种条件最多仅有5级优惠");
                    return result;
                }
                if (request.Rules.Exists(x => x.RuleList.Count > 1) && request.Rules.Any(x => x.RuleList.Count > 1 && x.RuleList.Any(t => t.ConditionPrice <= 0)))
                {
                    result.SetError($"多级情况下，门槛必填");
                    return result;
                }
                if (request.OpenBudget)
                {

                    if (request.TotalBudget <= 0)
                    {
                        result.SetError($"请输入活动预算");
                        return result;
                    }
                    if (string.IsNullOrWhiteSpace(request.BudgetDesc))
                    {
                        result.SetError($"请填写活动预算说明");
                        return result;
                    }
                }
                else
                {
                    request.BudgetDesc = "";
                    request.TotalBudget = 0;
                }
                foreach (var item in request.Rules)
                {
                    int index = 0;
                    foreach (var it in item.RuleList)
                    {

                        if (request.RuleType == MedalRuleType.StepMoneyOff && it.PromotionType == MedalPromotionType.Money)
                        {
                            it.PromotionLimit = 0;
                        }
                        if (index > 0)
                        {
                            if (it.ConditionPrice <= item.RuleList[index - 1].ConditionPrice)
                            {
                                result.SetError($"下级优惠门槛不能低于上级优惠");
                                return result;
                            }
                        }
                        index++;
                    }
                }
            }
            if (request.JoinType == MedalJoinType.Shop)
            {
                var shopIds = request.JoinItems.Select(x => x.ShopId).ToList();
                var exsitShopIds = memberActivityRep.GetDuplicateShopIDs(request.ID, request.MallId, request.BeginTime, request.EndTime, shopIds, request.ActivityType);
                if (exsitShopIds.Count > 0)
                {
                    var shops = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallId, exsitShopIds);
                    StringBuilder s = new StringBuilder();
                    foreach (var item in shops)
                    {
                        int index = shops.IndexOf(item);
                        if (index == shops.Count - 1)
                        {
                            s.Append($"{item.ShopName}");
                        }
                        else
                        {
                            s.Append($"{item.ShopName},");
                        }
                    }
                    result.SetError($"以下商户在同一时段已存在勋章优惠：{s.ToString()}");
                    return result;
                }

            }
            else if (request.JoinType == MedalJoinType.Product)
            {
                var skuIds = request.JoinItems.Select(x => x.SkuId).ToList();
                var shopIds = request.JoinItems.Select(x => x.ShopId).ToList();
                var exsitSkuIds = memberActivityRep.GetDuplicateSkuIDs(request.ID, request.MallId, request.BeginTime, request.EndTime, skuIds, shopIds, request.ActivityType);
                if (exsitSkuIds.Count > 0)
                {
                    var productIds = request.JoinItems.Where(x => exsitSkuIds.Contains(x.SkuId)).Select(x => x.ProductId).ToList();
                    var products = ProductBusiness.GetInstance.GetInfoByIDs(request.MallId, productIds);
                    var skus = ProductSpecBusiness.GetInstance.GetSpecList(request.MallId, productIds, skuIds);
                    StringBuilder s = new StringBuilder();
                    foreach (var skuId in exsitSkuIds)
                    {
                        int index = exsitSkuIds.IndexOf(skuId);
                        long productId = request.JoinItems.FirstOrDefault(x => x.SkuId == skuId).ProductId;
                        var product = products.FirstOrDefault(x => x.ProductId == productId);
                        var sku = skus.FirstOrDefault(x => x.PropertyValueIds == skuId);
                        if (index == exsitSkuIds.Count - 1)
                        {
                            s.Append($"{product.Name} {sku.PropertyValueNames}");
                        }
                        else
                        {
                            s.Append($"{product.Name} {sku.PropertyValueNames},");
                        }
                    }
                    result.SetError($"以下商户在同一时段已存在勋章优惠：{s.ToString()}");
                    return result;
                }
            }

            return result;
        }

        /// <summary>
        ///     获取小数位数。
        /// </summary>
        private int GetPointDigits(decimal d)
        {
            int num = (int)d;
            var diff = d - num;
            if (diff == 0)
            {
                return 0;
            }

            return diff.ToString().Length - 2;
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<GetMedalsDto> data, string tempFilePath, string fileName)
        {
            var table = new List<MedalExcelModel>();
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                var rules = item.RuleDtos;
                MedalExcelModel m = new MedalExcelModel();
                m.ActivityDate = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                m.Name = item.Name;
                List<string> medalOnly = new List<string>();
                List<string> medalPromotion = new List<string>();
                for (int j = 0; j < rules.Count; j++)
                {
                    var rule = rules[j];
                    string medalStr = string.Join("+", rule.ConditionList.Select(x => x.Name).ToList());
                    if (item.RuleType == MedalRuleType.OnlyForVip || item.RuleType == MedalRuleType.VipPromotion) { medalOnly.Add(medalStr); }
                    if (item.RuleType == MedalRuleType.Promotion || item.RuleType == MedalRuleType.VipPromotion)
                    {
                        var promotionStr = medalStr;
                        promotionStr += rule.ConditionPrice > 0 ? $"满{rule.ConditionPrice}元" : "";
                        promotionStr += $"{(rule.PromotionType == MedalPromotionType.Money ? "减" : "打")}";
                        promotionStr += $"{rule.Promotion}";
                        promotionStr += $"{(rule.PromotionType == MedalPromotionType.Money ? "元" : "折")}";
                        promotionStr += $"{(rule.PromotionLimit > 0 ? $"最高优惠{rule.PromotionLimit}元" : "")}";
                        medalPromotion.Add(promotionStr);
                    }
                }
                m.MedalOnly = string.Join(";", medalOnly);
                m.MedalPromotion = string.Join(";", medalPromotion);
                m.Status = item.IsOnline ? "已上线" : "已下线";
                table.Add(m);
            }
            new ExcelUtils<MedalExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }

        /// <summary>
        /// 导入excel(会员权益)
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcelForMember(List<GetMedalsDto> data, string tempFilePath, string fileName)
        {
            var table = new List<MemberPromotionExcelModel>();
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                var rules = item.RuleDtos;
                MemberPromotionExcelModel m = new MemberPromotionExcelModel();
                m.ActivityDate = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                m.Name = item.Name;
                List<string> memberPromotion = new List<string>();

                for (int j = 0; j < rules.Count; j++)
                {
                    var rule = rules[j];
                    string medalStr = string.Join("、", rule.ConditionList.Select(x => x.Name).ToList());
                    foreach (var it in rule.RuleList)
                    {
                        var promotionStr = medalStr;
                        promotionStr += item.RuleType == MedalRuleType.CycleMoneyOff ? "每" : "";
                        promotionStr += rule.ConditionPrice > 0 ? $"满{rule.ConditionPrice}元" : "";
                        promotionStr += $"{(rule.PromotionType == MedalPromotionType.Money ? "减" : "打")}";
                        promotionStr += $"{rule.Promotion}";
                        promotionStr += $"{(rule.PromotionType == MedalPromotionType.Money ? "元" : "折")}";
                        promotionStr += $"{(rule.PromotionLimit > 0 ? $"最高优惠{rule.PromotionLimit}元" : "")}";
                        memberPromotion.Add(promotionStr);
                    }
                }
                m.PromotionDesc = string.Join(";", memberPromotion);

                m.BudgetDes = "--";
                if (item.OpenBudget)
                {
                    m.BudgetDes = $"{item.RemainBudget}/{item.TotalBudget}";
                }
                m.Status = item.IsOnline ? "已上线" : "已下线";
                table.Add(m);
            }
            new ExcelUtils<MemberPromotionExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }

        #endregion
    }
}
