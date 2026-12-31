using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.GroupRule;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.CouponCenter;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.CardVoucher.MP.Service.Group;
using Mc.CardVoucher.MP.Service.Redis;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.CouponCodeExport.Contract.Response;
using Mc.OPService.ContractModel.WxCard;
using MongoDB.Driver;
using MongoDB.Repository;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using mallServiceModel = Mc.Mall.Service.ContractModel;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;

namespace Mc.CardVoucher.MP.Service
{
    #region 卡券模板信息服务

    /// <summary>
    /// 卡券模板信息服务
    /// </summary>
    public class CardVoucherRuleService
    {
        #region 初始化

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 券中心的卡券模板映射表
        /// </summary>
        private CouponRuleRepositoryAsync ccCouponRuleRepAsync => RepositoryContainer.Resolve<CouponRuleRepositoryAsync>();

        ///// <summary>
        ///// 券中心 - 券附属模板表 异步仓储
        ///// </summary>
        //private CouponAffiliateRepositoryAsync ccCouponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        ///// <summary>
      ///// 券中心 - 券附属模板表 异步仓储 隐藏节点
        ///// </summary>
        //private CouponAffiliateRepositoryAsync_Hidden ccCouponAffiliateRepAsync_Hidden => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync_Hidden>();

        /// <summary>
        /// 券中心 - 券附属规则表V2 异步仓储 隐藏节点
        /// </summary>
        private CouponAffiliateV2RepositoryAsync_Hidden ccCouponAffiliateV2RepAsync_Hidden => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync_Hidden>();

        /// <summary>
        /// 券中心 - 券附属模板表V2 异步仓储
        /// </summary>
        private CouponAffiliateV2RepositoryAsync ccCouponAffiliateV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券中心 - 核销商户表 异步仓储
        /// </summary>
        private VerificationRuleRepositoryAsync ccVerifiRuleRepAsync => RepositoryContainer.Resolve<VerificationRuleRepositoryAsync>();

        /// <summary>
        /// 后台发券详情表-异步仓储
        /// </summary>
        private MPPutInCouponInfoRepositoryAsync mppiciRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInCouponInfoRepositoryAsync>();
            }
        }

        /// <summary>
        /// 第三方VCode异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync tpvcRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>();
            }
        }

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }


        /// <summary>
        /// 投放列表-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRep
        {
            get { return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>(); }
        }

        /// <summary>
        /// 券模板审核记录表 仓储实例
        /// </summary>
        private AuditRuleRecordRepositoryAsync auditRuleRecordRep => RepositoryContainer.Resolve<AuditRuleRecordRepositoryAsync>();

        /// <summary>
        /// 第三方VCode管理服务
        /// </summary>
        private static ThirdPartyVCodeService tpvcService = new ThirdPartyVCodeService();

        /// <summary>
        /// CMS系统相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 商户与业务绑定关系变更表 仓储
        /// </summary>
        private ShopRelationTaskRepository shopRelationTaskRep => RepositoryContainer.Resolve<ShopRelationTaskRepository>();

        /// <summary>
        /// 券中心 - 各渠道券模板变更通知任务表仓储
        /// </summary>
        private RuleChangeNotifyTaskRepository ruleChangeNotifyTaskRep => RepositoryContainer.Resolve<RuleChangeNotifyTaskRepository>();

        #endregion

        #region 获取用户数量
        /// <summary>
        /// 获取用户数量
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<long> CountUser(long mallID, long id)
        {
            return await mppiciRepAsync.CountUser(mallID: mallID, id: id);
        }
        #endregion

        #region 分页查询

        /// <summary>
        /// 分页查询【应该废弃了吧】
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Result<List<CardVoucherRuleResponse>>> GetPageList2(CardVoucherRule cvr, List<CardVoucherType> typeList, DateTime createTimeBegin, DateTime createTimeEnd, CheckState[] checkStatList = null, int pageSize = 10, int pageIndex = 1, long? shopID = 0, bool isStock = false)
        {
            var data = await cvrRepAsync.GetPageList2(cvr, typeList, createTimeBegin, createTimeEnd, checkStatList, pageSize, pageIndex, shopID, isStock);
            var result = new Result<List<CardVoucherRuleResponse>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = data.Item1 };
            #region 有效期
            if (result.Data != null && result.Data.Count > 0)
            {
                foreach (var item in result.Data)
                {
                    item.YXQ = CouponBusiness.GetUseSpanDsc(item.IndateType, item.FixedDateBegin, item.FixedDateEnd, item.DelayEffectiveDays, item.DelayEffectiveTime, item.EffectiveDays, item.EffectiveTime, item.DateCycleType);
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Result<List<CardVoucherPageModel>>> GetPageList3(CardVoucherRule cvr, DateTime createTimeBegin
            , DateTime createTimeEnd, CheckState[] checkStatList = null, int pageSize = 10, int pageIndex = 1
            , long? joinShopID = 0, bool isStock = false, bool isPWDVer = false, bool isThirdVCode = false
            , BlevelType blevelType = BlevelType.None, DateTime updateTimeBegin = default(DateTime), DateTime updateTimeEnd = default(DateTime))
        {
            if (cvr.MallID <= 0 && cvr.GroupID <= 0)
            {
                return new Result<List<CardVoucherPageModel>>() { Code = Code.ParameterError, Message = "请传入商场ID或者集团ID" };
            }
            var data = await cvrRepAsync.GetPageList3(cvr, createTimeBegin, createTimeEnd, checkStatList, pageSize, pageIndex, joinShopID, isStock, isPWDVer, isThirdVCode, blevelType, updateTimeBegin, updateTimeEnd);
            var newData = Mc.Util.ModelConverter.ConvertObject<List<CardVoucherRule>, List<CardVoucherPageModel>>(data.Item1);

            #region 获取其对应的投放数据
            var groupResult = await picmRep.GetPutInAggregate(0, cvr.MallID, newData.Select(l => l.ID));
            #endregion

            #region 如果是集团层券模板列表，则获取其对应的分配数据
            List<CardVoucherRule> distribList = await GetDistribByRules(cvr.GroupID, blevelType, newData);
            #endregion

            #region 如果是商场层自己的券模板列表，则获取其对应的券码导出配置信息
            List<CodeBaseInfoDto> codeInfoList = await GetCodePutInByRules(cvr.MallID, blevelType, newData);
            #endregion

            foreach (var item in newData)
            {
                #region 判断当前券模板是否进行过投放
                GetIsPutIn(groupResult, item);
                #endregion

                #region 判断当前券模板是否进行过分配
                item.IsDistrib = distribList.FirstOrDefault(x => x.GroupRuleID == item.GroupRuleID) != null;
                #endregion

                #region 判断当前券模板是否进行过券码投放和领取码设置
                HaveCodePutIn(item, codeInfoList);
                #endregion

                #region 当前是否为受赠券（商户赠与给商场的券）
                item.AreBestowal = item.LevelType == LevelType.Shop && item.CreateLevelType == CreateLevelType.Distribution;
                #endregion

                //类别描述
                item.TypeDesc = CouponBusiness.GetTypeDesc2(item.Type);
                //券有效期描述
                item.IndateDesc = CouponBusiness.GetUseSpanDsc(item.IndateType, item.FixedDateBegin, item.FixedDateEnd, item.DelayEffectiveDays, item.DelayEffectiveTime, item.EffectiveDays, item.EffectiveTime, item.DateCycleType);

                //券激活状态描述
                item.ActiveStatusDesc = item.ActiveStatus.Description();
            }

            return new Result<List<CardVoucherPageModel>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = newData };
        }

        /// <summary>
        /// 如果是集团层券模板列表，则获取其对应的分配数据
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="blevelType"></param>
        /// <param name="newData"></param>
        /// <returns></returns>
        private async Task<List<CardVoucherRule>> GetDistribByRules(long groupID, BlevelType blevelType, List<CardVoucherPageModel> newData)
        {
            if (blevelType != BlevelType.Group)
            {
                return new List<CardVoucherRule>();
            }

            return await cvrRepAsync.GetDistribByIDs(groupID, newData.Select(x => x.GroupRuleID));
        }

        /// <summary>
        /// 如果是商场层自己的券模板，则获取其对应的券码投放信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="blevelType"></param>
        /// <param name="newData"></param>
        /// <returns></returns>
        private async Task<List<CodeBaseInfoDto>> GetCodePutInByRules(long mallID, BlevelType blevelType, List<CardVoucherPageModel> newData)
        {
            if (blevelType != BlevelType.Mall)
            {
                return new List<CodeBaseInfoDto>();
            }

            var request = new CouponCodeExport.Contract.Request.GetCodeInfoByRulesRequest()
            {
                MallId = mallID,
                PlatformType = (int)PlatformType.Mallcoo,
                RuleNos = newData.Select(x => x.RuleNo).ToList()
            };
            var resposne = await Mc.CouponCodeExport.Client.ApiClient.GetInstance.GetCodeInfoByRulesAsync(request);
            if (resposne.Code != (int)Code.Success || resposne.Data.BizCode != (int)Code.Success || resposne.Data.Data == null)
            {
                return new List<CodeBaseInfoDto>();
            }

            return resposne.Data.Data;
        }

        /// <summary>
        /// 指定券模板是否有配置过券码导出
        /// </summary>
        /// <param name="ruleModel"></param>
        /// <param name="codeInfoList"></param>
        /// <returns></returns>
        private void HaveCodePutIn(CardVoucherPageModel ruleModel, List<CodeBaseInfoDto> codeInfoList)
        {
            CodeBaseInfoDto codeInfo = codeInfoList.FirstOrDefault(x => x.RuleNo == ruleModel.RuleNo);
            if (codeInfo == null)
            {
                return;
            }

            ruleModel.IsCodePutIn = codeInfo.HaveCodePutIn;
            ruleModel.CodePutInCount = codeInfo.CodePutInCount;
            ruleModel.IsGetCode = codeInfo.HaveGetCode;
        }

        #region 判断当前券模板是否进行过投放
        /// <summary>
        /// 判断当前券模板是否进行过投放
        /// </summary>
        /// <param name="groupResult"></param>
        /// <param name="item"></param>
        private void GetIsPutIn(List<AggregatePutInManageEntity> groupResult, CardVoucherPageModel item)
        {
            //如果未进行投放，则聚合出来的数据是不包含ID的
            if (groupResult.Any(l => l.ID == item.ID))
            {
                item.IsPutIn = item.StoreCount != item.StoreOverCount || groupResult.FirstOrDefault(l => l.ID == item.ID).Count > 0;
            }
            else
            {
                item.IsPutIn = false;
            }
        }
        #endregion

        #endregion

        #region 获取商场是否有分配过集团券
        /// <summary>
        /// 获取商场是否有分配过集团券
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns>true：分配过，false：未分配</returns>
        public async Task<bool> IsDistribByMallID(long mallID)
        {
            return await cvrRepAsync.IsDistribByMallID(mallID);
        }
        #endregion

        #region 查询最大的卡券模板编号

        /// <summary>
        /// 查询最大的卡券模板编号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="addType">新增类别，具体描述见“Add”方法</param>
        /// <returns></returns>
        private async Task<string> GetByMaxRuleNo(long mallID, long groupID, long shopID, int addType)
        {
            //商户券（addType != 5 是因为商家赠与商场的券应该走商场券模板编号规则）
            if (mallID > 0 && shopID > 0 && addType != 5)
            {
                return await cvrRepAsync.GetByMaxRuleNo_Shop(mallID, shopID);
            }
            //商场券 或 集团分配至商场券
            else if (mallID > 0)
            {
                return await cvrRepAsync.GetByMaxRuleNo_Mall(mallID);
            }
            //集团券
            else if (groupID > 0)
            {
                return await cvrRepAsync.GetByMaxRuleNo_Group(groupID);
            }

            return "-1";
        }


        /// <summary>
        /// 查询当前生成券模板编号时使用的最细主体ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="addType">新增类别，具体描述见“Add”方法</param>
        /// <returns></returns>
        private long GetMainBodyIDByMaxRuleNo(long mallID, long groupID, long shopID, int addType)
        {
            //商户券（addType != 5 是因为商家赠与商场的券应该走商场券模板编号规则）
            if (mallID > 0 && shopID > 0 && addType != 5)
            {
                return shopID;
            }
            //商场券 或 集团分配至商场券
            else if (mallID > 0)
            {
                return mallID;
            }
            //集团券
            else if (groupID > 0)
            {
                return groupID;
            }

            return 0;
        }

        #endregion

        #region 根据核销规则版本ID集合，批量获取对应核销信息
        /// <summary>
        /// 根据核销规则版本ID集合，批量获取对应核销信息
        /// </summary>
        /// <param name="versionIDs">版本ID集合</param>
        /// <returns></returns>
        public Task<List<VerificationRule>> GetVerifiRuleListByVersionIDs(IEnumerable<long> versionIDs)
        {
            return ccVerifiRuleRepAsync.GetListByVersionIDs(versionIDs);
        }
        #endregion

        #region 根据券ID集合批量获取券附属模板信息
        /// <summary>
        /// 批量获取券对应的附属模板信息集合
        /// </summary>
        /// <param name="couponIDList">券ID集合</param>
        /// <returns></returns>
        //public Task<List<CouponAffiliate>> GetPageAffiliateList(List<long> couponIDList)
        //{
        //    return ccCouponAffiliateRepAsync.GetPageList(couponIDList);
        //}
        public Task<List<CouponAffiliateV2>> GetPageAffiliateList(List<long> cav2IDList)
        {
            return ccCouponAffiliateV2RepAsync.GetPageList(cav2IDList);
        }

        /// <summary>
        /// 批量获取券对应的附属模板信息集合【导出使用】
        /// </summary>
        /// <param name="couponIDList">券ID集合</param>
        /// <returns></returns>
        //public async Task<List<CouponAffiliate>> GetExportAffiliateList(List<long> couponIDList)
        //{
        //    return await ccCouponAffiliateRepAsync_Hidden.GetExportList(couponIDList);
        //}
        public async Task<List<CouponAffiliateV2>> GetExportAffiliateList(List<long> cav2IDList)
        {
            return await ccCouponAffiliateV2RepAsync_Hidden.GetExportList(cav2IDList);
        }
        #endregion


        #region 根据卡券模板ID查询

        /// <summary>
        /// 根据卡券模板ID查询
        /// </summary>
        /// <param name="idList">模板ID集合</param>
        /// <returns></returns>
        public Task<List<CardVoucherRule>> GetListByIDList(List<long> idList)
        {
            return cvrRepAsync.GetListByIDList(idList);
        }

        /// <summary>
        /// 根据卡券模板ID查询
        /// </summary>
        /// <param name="id">卡券模板ID</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByID(long id)
        {
            return cvrRepAsync.GetAsync(id);
        }

        #endregion 

        #region 获取卡券模板信息

        /// <summary>
        /// 获取卡券模板信息
        /// </summary>
        /// <param name="cvrID">卡券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<Result<CardVoucherRule>> GetByCVRIDAndMallID(long cvrID, long mallID, long groupID = 0, long shopID = 0)
        {
            if (cvrID < 1 || (mallID < 1 && groupID < 1))
            {
                return new Result<CardVoucherRule>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            var data = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID, groupID, shopID);

            if (data == null)
            {
                return new Result<CardVoucherRule>() { Code = Enum.Code.DataEmpty, Message = Enum.Code.DataEmpty.Description() };
            }

            return new Result<CardVoucherRule>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Data = data };
        }
        #endregion

        #region 每日可用时段归一化与校验

        /// <summary>
        /// 每日可用时段的统一归一化与入参校验（供新增/编辑复用）。
        /// 归一化：开始时间秒位归零、结束时间秒位归 59；
        /// 校验：每条时段的结束时间必须大于开始时间，禁止出现如 22:00-00:00 这样的跨天时段。
        /// </summary>
        /// <param name="dptList">每日可用时段集合（原地归一化回写）</param>
        /// <param name="errorMsg">返回错误信息</param>
        /// <returns>校验通过返回 true，否则返回 false</returns>
        private static bool VerifyDailyPartTime(List<Mc.CardVoucher.Entity.DailyPartTime> dptList, out string errorMsg)
        {
            errorMsg = string.Empty;
            if (dptList == null || dptList.Count == 0)
            {
                return true;
            }

            for (int i = 0; i < dptList.Count; i++)
            {
                var dpt = dptList[i];
                //归一化
                dpt.TimeBegin = new TimeSpan(dpt.TimeBegin.Hours, dpt.TimeBegin.Minutes, 0);
                dpt.TimeEnd = new TimeSpan(dpt.TimeEnd.Hours, dpt.TimeEnd.Minutes, 59);
                //校验：结束时间必须大于开始时间（禁止跨天时段）
                if (dpt.TimeEnd <= dpt.TimeBegin)
                {
                    errorMsg = $"每日可用时段第{i + 1}条：结束时间必须大于开始时间（不能设置跨天时段）";
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region 新增卡券模板

        /// <summary>
        /// 新增卡券模板
        /// </summary>
        /// <param name="cvr">卡券模板</param>
        /// <param name="currentUserID">操作人ID</param>
        /// <param name="currentUserName">操作人名称</param>
        /// <param name="addType">新增类别（1：商场券，2：集团券，3：集团分配至商场券，4：商家券，5：商家券赠与商场）</param>
        /// <returns></returns>
        public async Task<Result> Add(CardVoucherRule cvr, int addType, long currentUserID, string currentUserName, mallServiceModel.SysfunctionResModel sysResInfo = null)
        {
            cvr.Deductible = cvr.Deductible == 0 ? null : cvr.Deductible;
            cvr.CreateID = currentUserID;
            cvr.CreateName = currentUserName;
            cvr.CreateTime = DateTime.Now;
            cvr.UpdateID = currentUserID;
            cvr.UpdateName = currentUserName;
            cvr.UpdateTime = cvr.CreateTime;
            cvr.State = State.Normal;
            //cvr.IsAllTime = false;
            cvr.Name = cvr.Name.Trim(' ');
            cvr.WXCheckState = CheckState.Success;

            cvr = Service.Common.FieldHandle.EntranceVoucherConvert(cvr);

            //每日可用时段：归一化 + 校验（结束时间必须大于开始时间，禁止跨天时段）
            if (!VerifyDailyPartTime(cvr.DPTList, out string dptErrorMsg))
            {
                return new Result() { Code = Code.ParameterError, Message = dptErrorMsg };
            }

            if (cvr.ShowType == CouponShowType.None
                || ((cvr.ShowType == CouponShowType.ThirdPartyBarCode || cvr.ShowType == CouponShowType.ThirdPartyQRCode)
                && cvr.IsThirdVCode == false)
                )
            {
                return new Result() { Code = Code.Failure, Message = "只有库存选择为自定义券码才能使用第三方 条形码/二维码" };
            }

            #region 数据验证

            if (cvr.Verification == VerificationType.None)
            {
                return new Result() { Code = Code.Failure, Message = Enum.Code.VerificationTypeCheckFail.Description() };
            }

            if (string.IsNullOrEmpty(cvr.Name))
            {
                return new Result() { Code = Enum.Code.VoucherNameNotEmpty, Message = Enum.Code.VoucherNameNotEmpty.Description() };
            }

            //if (cvr.Color == null)
            //{
            //    return new Result() { Code = Enum.Code.VoucherColorNotEmpty, Message = Enum.Code.VoucherColorNotEmpty.Description() };
            //}

            if (cvr.Type == CardVoucherType.Vouchers)
            {
                if (!cvr.ReduceMoney.HasValue)
                {
                    return new Result() { Code = Enum.Code.ReduceMoneyNotEmpty, Message = Enum.Code.ReduceMoneyNotEmpty.Description() };
                }
            }

            if (cvr.Type == CardVoucherType.DiscountCoupon)
            {
                if (!cvr.DiscountAmount.HasValue || cvr.DiscountAmount < 1 || cvr.DiscountAmount > 9.9)
                {
                    return new Result() { Code = Enum.Code.DiscountAmountError, Message = Enum.Code.DiscountAmountError.Description() };
                }
            }

            if (cvr.Type == CardVoucherType.ParkingTicket)
            {
                if (cvr.InsteadTime <= 0 && cvr.InsteadMoney <= 0)  //Double 转 long 失败
                {
                    return new Result() { Code = Enum.Code.InsteadTimeIsNotInt, Message = Enum.Code.InsteadTimeIsNotInt.Description() };
                }
                //废弃，对小数位数判断有问题
                //if (cvr.InsteadMoney != 0 && !Regex.IsMatch(cvr.InsteadMoney.ToString(), @"^(\+?)[0-9]+(.[0-9]{" + "2" + @"})?$"))
                //{
                //    return new Result() { Code = Enum.Code.InsteadMoneyOnly2DecimalDigits, Message = Enum.Code.InsteadMoneyOnly2DecimalDigits.Description() };
                //}
                if (cvr.InsteadMoney > 0 && !cvr.InsteadMoney.DecimalDigitsCheck(2))//小数位数检查
                {
                    return new Result() { Code = Enum.Code.InsteadMoneyOnly2DecimalDigits, Message = Enum.Code.InsteadMoneyOnly2DecimalDigits.Description() };
                }
                if (cvr.InsteadTime != 0 && !Regex.IsMatch(cvr.InsteadTime.ToString(), @"^[1-9]\d*$"))
                {
                    return new Result() { Code = Enum.Code.InsteadTimeIsNotInt, Message = Enum.Code.InsteadTimeIsNotInt.Description() };
                }
            }

            if (string.IsNullOrEmpty(cvr.UseDesc))
            {
                return new Result() { Code = Enum.Code.UseDescNotEmpty, Message = Enum.Code.UseDescNotEmpty.Description() };
            }
            if (cvr.JoinShopList != null && cvr.JoinShopList.Count > 1300)
            {
                return new Result() { Code = Enum.Code.DataError, Message = "核销商户数量不能超过1300个，请重新选择" };
            }

            if (cvr.IsDonation && cvr.DonationCount <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = "开启转赠后必须要填写可转赠次数" };
            }

            if (cvr.IsUseDist && cvr.DistKM <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = "开启券使用范围设置后必须要填写用户与商场的距离" };
            }

            if (cvr.StoreCount > 2100000000)
            {
                return new Result() { Code = Code.ParameterError, Message = "券库存最大不能超过21亿" };
            }

            #endregion

            //跳转按钮处理
            Result handleJBResult = HandleJumpButton(cvr, sysResInfo);
            if (handleJBResult.Code != Code.Success)
            {
                return new Result() { Code = handleJBResult.Code, Message = handleJBResult.Message };
            }

            #region 加锁，防止同一个主体同时新增导致券模板编号重复
            long mainBodyID = GetMainBodyIDByMaxRuleNo(cvr.MallID, cvr.GroupID, cvr.ShopID, addType);
            bool lockResult = await CardVoucherRule_Redis.GetInstance.LockeTake(mainBodyID);
            if (!lockResult)
            {
                //等待3秒后再去拿锁
                System.Threading.Thread.Sleep(3000);
                lockResult = await CardVoucherRule_Redis.GetInstance.LockeTake(mainBodyID);
                if (!lockResult)
                {
                    return new Result() { Code = Code.Failure, Message = "" };
                }
            }
            #endregion

            string ruleNo = await GetByMaxRuleNo(cvr.MallID, cvr.GroupID, cvr.ShopID, addType);
            if (ruleNo == "-1")
            {
                await CardVoucherRule_Redis.GetInstance.LockRelease(mainBodyID);
                return new Result() { Code = Code.Failure, Message = Enum.Code.Failure.Description() };
            }
            //获取卡券模板编号
            cvr.RuleNo = CouponBusiness.GetCouponRuleNo(ruleNo, cvr.MallID, cvr.GroupID, cvr.ShopID, addType);

            cvr.StoreCount = cvr.IsThirdVCode ? 0 : cvr.StoreCount;
            cvr.StoreOverCount = cvr.StoreCount;

            //券激活状态，没赋值的都当成已激活
            if (cvr.ActiveStatus == ActiveStatus.None)
            {
                cvr.ActiveStatus = ActiveStatus.Activated;
            }

            //新增卡券模板
            await cvrRepAsync.Add(cvr);
            await CardVoucherRule_Redis.GetInstance.LockRelease(mainBodyID);
            #region 新增集团券模板时，将生成券模板ID重新写入当前券的集团券模板上
            if (cvr.LevelType == LevelType.Group && cvr.CreateLevelType == CreateLevelType.OneSelf)
            {
                cvr.GroupRuleID = cvr.ID;
                cvr.GroupRuleNo = cvr.RuleNo;
                await cvrRepAsync.UpdateGroupRuleIDByAdd(cvr);
            }
            #endregion

            //新增券中心模板（冗余，部分线上业务还未改成使用新版投放接口）
            CouponRule ccRule = await SaveCCCouponRule(cvr);

            //非自建的券模板不用生成核销商户版本控制，跟其对应的券模板共用就行
            if (addType != 3 && addType != 5)
            {
                //保存券中心核销商户
                cvr.VerifiRuleVersionID = await SaveJoinShopRule(cvr.GroupID, cvr.MallID, cvr.ID, cvr.Verification, cvr.JoinShopList, cvr.JoinMallList, false);
            }

            //券模板新增/编辑 时新增附属信息表V2
            await AddCouponAffiliateV2(cvr, ccRule);

            return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
        }

        /// <summary>
        /// 券模板新增/编辑 时新增附属信息表V2
        /// </summary>
        /// <param name="cvr"></param>
        /// <param name="couponRule"></param>
        private async Task AddCouponAffiliateV2(CardVoucherRule cvr, CouponRule couponRule)
        {
            CouponAffiliate couponAffiliate = CouponBusiness.GetCAEntityForSend(cvr, couponRule, 0, DateTime.Now);
            string uniqueID = CouponBusiness.BuildUniqueId(couponAffiliate);
            //如果存在则不管，如果不存在则新增
            CouponAffiliateV2 couponAffiliateV2 = await ccCouponAffiliateV2RepAsync.GetByUniqueID(uniqueID);
            if (couponAffiliateV2 != null)
            {
                return;
            }

            couponAffiliateV2 = CouponBusiness.ConvertV1ToV2(couponAffiliate, uniqueID);
            couponAffiliateV2.ID = await ccCouponAffiliateV2RepAsync.CreateNewID();
            await ccCouponAffiliateV2RepAsync.Add(couponAffiliateV2);
        }

        /// <summary>
        /// 跳转按钮处理
        /// </summary>
        /// <param name="cvr"></param>
        /// <param name="sysResList"></param>
        /// <returns></returns>
        private static Result HandleJumpButton(CardVoucherRule cvr, mallServiceModel.SysfunctionResModel sysResInfo)
        {
            if (sysResInfo == null)
            {
                return new Result();
            }
            //考虑到券模板修改跳转按钮不能影响到已发出去的券，所以每次修改都是新增配置（新ID）
            sysResInfo.ID = 0;
            var sysResRequest = new mallServiceModel.UpdateSysfunctionResRequest() { UpdateList = new List<mallServiceModel.SysfunctionResModel>() { sysResInfo } };
            var sysResResponse = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysResRequest);
            if (sysResResponse.Code != (int)Code.Success)
            {
                return new Result() { Code = (Code)sysResResponse.Code, Message = sysResResponse.Message };
            }
            if (sysResResponse.Data == null || sysResResponse.Data.Count == 0)
            {
                return new Result() { Code = Code.Failure, Message = "未返回任何可用数据" };
            }

            cvr.JumpButton.SysResID = sysResResponse.Data.First();

            return new Result();
        }

        #region 新增券中心模板（冗余，部分线上业务还未改成使用新版投放接口）
        /// <summary>
        /// 新增券中心模板（冗余，部分线上业务还未改成使用新版投放接口）
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        private async Task<CouponRule> SaveCCCouponRule(CardVoucherRule cvr)
        {
            CouponRule ccRule = new CouponRule()
            {
                ID = cvr.ID,
                RuleNo = cvr.RuleNo,
                MallID = cvr.MallID,
                GroupID = cvr.GroupID,
                ShopID = cvr.ShopID,
                Name = cvr.Name,
                PlatformID = cvr.ID,
                PlatformRuleNo = cvr.RuleNo,
                PlatformType = CouponBusiness.PLATFORMTYPE_VALUE,
                LevelType = cvr.LevelType,
                CreateLevelType = cvr.CreateLevelType
            };

            await ccCouponRuleRepAsync.Add(ccRule);
            return ccRule;
        }

        /// <summary>
        /// 修改券中心模板中冗余的字段信息
        /// </summary>
        /// <param name="newRule">修改后的券模板实体</param>
        /// <returns></returns>
        private async Task<CouponRule> UpdateCCCouponRule(CardVoucherRule newRule)
        {
            return await ccCouponRuleRepAsync.UpdateRedundance(newRule.ID, newRule.Name);
        }
        #endregion

        #region 保存券中心核销商户
        /// <summary>
        /// 保存券中心核销商户
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">券规则ID</param>
        /// <param name="verificationType">核销方</param>
        /// <param name="joinShopList">核销商户集合</param>
        /// <param name="isApplyToAll">是否全部应用核销规则</param>
        /// <returns></returns>
        private async Task<long> SaveJoinShopRule(long groupID, long mallID, long cvrID, VerificationType verificationType
            , List<Entity.JoinShop> joinShopList, List<Entity.JoinMall> joinMallList, bool isApplyToAll)
        {
            if (joinMallList.Count == 0 && joinShopList.Count == 0) { return 0; }

            VerificationRule vr = new VerificationRule()
            {
                GroupID = groupID,
                MallID = mallID,
                PlatformID = cvrID,
                PlatformType = CouponBusiness.PLATFORMTYPE_VALUE,
                JoinShopList = joinShopList,
                JoinMallList = joinMallList
            };
            vr = await ccVerifiRuleRepAsync.SaveRule(vr, isApplyToAll);
            //是商户核销则处理版本变更，不是则将版本ID置为0
            await cvrRepAsync.UpdateVerifyVersionID(cvrID, vr.ID);

            return vr.ID;
        }
        #endregion

        #endregion 新增卡券模板



        #region 修改卡券模板信息[修改状态不能用此方法]

        /// <summary>
        /// 修改卡券模板信息[修改状态不能用此方法]
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="isApplyToAll">是否全部应用核销规则</param>
        /// <returns></returns>
        public async Task<Result> Modify(CardVoucherRule cvr, bool isApplyToAll, long currentUserID, string currentUserName
            , mallServiceModel.SysfunctionResModel sysResInfo = null)
        {
            #region 此处赋值代表修改数据时的日志使用

            cvr.CreateID = currentUserID;
            cvr.CreateName = currentUserName;

            #endregion

            cvr.UpdateID = currentUserID;
            cvr.UpdateName = currentUserName;
            cvr.UpdateTime = DateTime.Now;
            cvr.WXCheckState = CheckState.Pending;
            cvr.Name = cvr.Name.Trim(' ');

            cvr = Service.Common.FieldHandle.EntranceVoucherConvert(cvr);

            //每日可用时段：归一化 + 校验（结束时间必须大于开始时间，禁止跨天时段）
            if (!VerifyDailyPartTime(cvr.DPTList, out string dptErrorMsg))
            {
                return new Result() { Code = Code.ParameterError, Message = dptErrorMsg };
            }

            var entity = await GetByID(cvr.ID);

            #region 非自建券，不能走此方法进行修改
            if ((entity.LevelType == LevelType.Group || entity.LevelType == LevelType.Shop) && entity.CreateLevelType == CreateLevelType.Distribution)
            {
                return new Result() { Code = Code.Failure, Message = "分配的券禁止编辑" };
            }
            #endregion

            if (entity.IsThirdVCode == false
                && (cvr.ShowType == CouponShowType.ThirdPartyBarCode || cvr.ShowType == CouponShowType.ThirdPartyQRCode)
                )
            {
                return new Result() { Code = Code.Failure, Message = "只有库存选择为自定义券码才能使用第三方条形码" };
            }

            if (cvr.ID <= 0)
            {
                return new Result() { Code = Enum.Code.ModifyConditionNotEmpty, Message = Enum.Code.ModifyConditionNotEmpty.Description() };
            }

            if (string.IsNullOrEmpty(cvr.Name))
            {
                return new Result() { Code = Enum.Code.VoucherNameNotEmpty, Message = Enum.Code.VoucherNameNotEmpty.Description() };
            }

            //if (cvr.Color == null)
            //{
            //    return new Result() { Code = Enum.Code.VoucherColorNotEmpty, Message = Enum.Code.VoucherColorNotEmpty.Description() };
            //}

            if (cvr.Type == CardVoucherType.Vouchers && !cvr.ReduceMoney.HasValue)
            {
                return new Result() { Code = Enum.Code.ReduceMoneyNotEmpty, Message = Enum.Code.ReduceMoneyNotEmpty.Description() };
            }

            #region 如果有核销商户则自动剔除非正常状态的商户
            Result checkJoinShopResult = await CheckJoinShop(cvr);
            if (checkJoinShopResult.Code != Code.Success)
            {
                return checkJoinShopResult;
            }
            #endregion

            ////////增加一个新的逻辑：当此券类已经投放的之后，不在进行一些字段的修改 2017年5月31日15:11:57
            ////////bool isPutIn =
            //获取修改之前的数据
            CardVoucherRule contentAfter = await cvrRepAsync.GetAsync(p => p.ID == cvr.ID);
            bool isPutIn = false;
            if (!CheckCardVoucherRuleData(cvr, contentAfter, out isPutIn))
            {
                return new Result() { Code = Enum.Code.UpdateCommonFiledFailure, Message = Enum.Code.UpdateCommonFiledFailure.Description() };
            }
            cvr.RuleNo = contentAfter.RuleNo;

            //跳转按钮处理
            Result handleJBResult = HandleJumpButton(cvr, sysResInfo);
            if (handleJBResult.Code != Code.Success)
            {
                return new Result() { Code = handleJBResult.Code, Message = handleJBResult.Message };
            }

            //修改卡券模板
            CardVoucherRule newRule = await cvrRepAsync.Modify(cvr.ID, cvr, contentAfter, isPutIn);

            //修改券中心冗余的券模板信息
            CouponRule ccRule = await UpdateCCCouponRule(newRule);

            //更新商户表是否有优惠
            await cmsService.UpdateShopHasPromotion(cvr.MallID, cvr.ID, false);
            //更新商户表是否有团购
            await cmsService.UpdateShopHasGroupon(cvr.MallID, cvr.ID, false);
            //更新商户表是否有活动
            await cmsService.UpdateShopHasActivity(cvr.MallID, cvr.ID, false);

            //记录商户表是否有对应业务
            await UpdateShopHasBusiness(cvr);

            //获取微信卡券ID
            cvr.WXCardID = contentAfter.WXCardID;
            //}

            //保存券中心核销商户
            cvr.VerifiRuleVersionID = await SaveJoinShopRule(cvr.GroupID, cvr.MallID, cvr.ID, cvr.Verification, cvr.JoinShopList, cvr.JoinMallList, isApplyToAll);

            //券模板新增/编辑 时新增附属信息表V2
            await AddCouponAffiliateV2(cvr, ccRule);


            //保存券模板变更通知事件
            await ruleChangeNotifyTaskRep.Add(cvr.GroupID, cvr.MallID, cvr.ID, cvr.RuleNo);

            return new Result() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() };
        }

        /// <summary>
        /// 适用商户检查及过滤
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        private static async Task<Result> CheckJoinShop(CardVoucherRule cvr)
        {
            if (cvr.Verification != VerificationType.ShopVerification || cvr.JoinShopList == null || cvr.JoinShopList.Count == 0)
            {
                return new Result();
            }

            //根据ID获取所有状态正常的商户
            var shopIDs = cvr.JoinShopList.Select(x => x.ID).Distinct();
            List<Mall.Entity.Shop> shopList = await cmsService.GetShopBaseListByIDsNormal(shopIDs);
            //新的适用商户集合中只保留状态正常的商户
            List<Entity.JoinShop> newJoinShopList = new List<Entity.JoinShop>(cvr.JoinShopList.Count);
            foreach (Entity.JoinShop joinShop in cvr.JoinShopList)
            {
                bool isExists = shopList.Exists(x => x.ID == joinShop.ID);
                if (isExists)
                {
                    newJoinShopList.Add(joinShop);
                }
            }

            if (newJoinShopList.Count == 0)
            {
                return new Result() { Code = Enum.Code.ParameterError, Message = "所有适用的商户状态异常，请重新选择适用商户" };
            }
            cvr.JoinShopList = newJoinShopList;

            return new Result();
        }

        /// <summary>
        /// 修改商户对应的业务关系【异步任务】
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        private async Task UpdateShopHasBusiness(CardVoucherRule cvr)
        {
            if (cvr.Verification != VerificationType.ShopVerification || cvr.JoinShopList == null) { return; }

            //查询出当前商场下投放到所有业务的券模板数据（非删除的）
            var picmList = await picmRep.GetListAsync(x => x.MallID == cvr.MallID && x.CardVoucherRuleID == cvr.ID && x.PlatformType == 1 && x.State == State.Normal, y => new { y.ID, y.CardVoucherRuleID, y.CouponCenterRuleID, y.PutInChannelID, y.ThirdPartyID, y.State });
            if (picmList.Count == 0)
            {
                return;
            }

            var shopIDList = cvr.JoinShopList.Select(x => x.ID).ToList();
            if (shopIDList.Count < 1) { return; }

            foreach (PutInCouponManage picm in picmList)
            {
                await shopRelationTaskRep.Add(cvr.MallID, picm.CouponCenterRuleID, cvr.RuleNo, picm.ID, picm.ThirdPartyID, shopIDList, picm.PutInChannelID, 2);
            }
        }

        #endregion

        #region 集团券修改券模板方法
        /// <summary>
        /// 集团券修改券模板方法
        /// </summary>
        /// <param name="cvr">券模板实体</param>
        /// <param name="isApplyToAll">是否全部应用核销规则</param>
        /// <param name="currentUserID">修改人ID</param>
        /// <param name="currentUserName">修改人名称</param>
        /// <param name="maxJoinMallLimitCount">最大已发券数量限制</param>
        /// <returns></returns>
        public async Task<Result> GroupModify(CardVoucherRule cvr, bool isApplyToAll
            , long currentUserID, string currentUserName, int maxJoinMallLimitCount, mallServiceModel.SysfunctionResModel sysResInfo = null)
        {
            Result result = new Result();

            #region 适用商场校验
            var jmCheckResult = await JoinMallUpdateCheck(isApplyToAll, cvr, maxJoinMallLimitCount);
            if (jmCheckResult.Code != Code.Success)
            {
                result.Code = jmCheckResult.Code;
                result.Message = jmCheckResult.Message;
                return result;
            }
            #endregion

            #region 修改当前券模板信息
            result = await Modify(cvr, isApplyToAll, currentUserID, currentUserName, sysResInfo);
            if (result.Code != Code.Success || cvr.ID <= 0) { return result; }
            #endregion

            #region 券表上的适用商场ID集合修改
            if (jmCheckResult.Data != null && jmCheckResult.Data.Count > 0)    //适用商场有修改且要求全部变更时才需要批量变更对应券上的数据
            {
                await GroupRuleService.GetInstance.AddJoinUpdateTask(cvr.GroupID, cvr.ID, jmCheckResult.Data);
            }
            #endregion

            //集团券模板分配出去的券模板做同步修改
            result = await DistribModify(cvr);

            return result;
        }

        #region 适用商场验证
        /// <summary>
        /// 适用商场验证
        /// </summary>
        /// <param name="isApplyToAll">是否全部应用核销规则</param>
        /// <param name="groupRule">集团券模板实体</param>
        /// <param name="maxJoinMallLimitCount">最大已发券数量限制</param>
        /// <returns>Result.Data表示是否需要刷数据的券模板ID集合（有值：需要刷数据，无值：不需要刷）</returns>
        private async Task<Result<List<long>>> JoinMallUpdateCheck(bool isApplyToAll, CardVoucherRule groupRule, int maxJoinMallLimitCount)
        {
            Result<List<long>> result = new Result<List<long>>();

            //如果不需要全部变更时，则仅变更券模板自身
            if (!isApplyToAll) { return result; }

            //判断适用商场是否重复
            var groupRuleRaw = await GetByID(groupRule.ID);
            var isJoinMallRepeat = ccVerifiRuleRepAsync.JoinMallRepeat(groupRuleRaw.JoinMallList, groupRule.JoinMallList);

            #region 如果适用商场不重复，则表示有改动，需要验证是否可变动
            if (!isJoinMallRepeat)
            {
                var isJMUpdateResult = await GroupRuleService.GetInstance.IsJoinMallCanUpdate(groupRule.GroupID, groupRule.ID, maxJoinMallLimitCount);
                if (!isJMUpdateResult.Data.IsCanUpdate)
                {
                    result.Code = Code.Failure;
                    result.Message = string.Format("已发券数量超出限制（{0}），无法变更适用商场", maxJoinMallLimitCount);
                    return result;
                }

                //需要刷券数据
                result.Data = isJMUpdateResult.Data.CVRIDList;
            }
            #endregion

            return result;
        }
        #endregion

        #region 集团券模板分配出去的券模板做同步修改
        /// <summary>
        /// 集团券模板分配出去的券模板做同步修改
        /// </summary>
        /// <param name="groupRule">集团券模板实体</param>
        /// <returns></returns>
        private async Task<Result> DistribModify(CardVoucherRule groupRule)
        {
            Result result = new Result();

            #region 获取其分配出去的所有券模板信息
            List<CardVoucherRule> distribCVRList = await cvrRepAsync.GetAllDistribByGroupRuleID(groupRule.GroupID, groupRule.ID);
            if (distribCVRList == null || distribCVRList.Count == 0)
            {
                //表示没有分配到商场去过
                return result;
            }
            #endregion

            #region 循环修改
            foreach (CardVoucherRule distribRule in distribCVRList)
            {
                groupRule.ID = distribRule.ID;
                groupRule.MallID = distribRule.MallID;

                //获取对应商场信息（支持编辑券模板时重新获取最新的商场相关信息）
                var mallBaseInfo = await cmsService.GetMallByID(distribRule.MallID);
                if (mallBaseInfo != null)
                {
                    groupRule.MallLogo = mallBaseInfo.Logo;
                }


                //获取修改之前的数据
                CardVoucherRule contentAfter = await cvrRepAsync.GetAsync(p => p.ID == groupRule.ID);
                //修改卡券模板
                bool isPutIn = IsPutIn(distribRule);
                await cvrRepAsync.Modify(groupRule.ID, groupRule, contentAfter, isPutIn);

                #region 核销规则版本ID处理
                var update = CardVoucherRuleRepositoryAsync.Update.Set(x => x.VerifiRuleVersionID, groupRule.VerifiRuleVersionID);
                await cvrRepAsync.UpdateOneAsync(x => x.ID == groupRule.ID, update);
                #endregion
            }
            #endregion

            return result;
        }
        #endregion

        #endregion

        /// <summary>
        /// 进行优惠券模板修改的时候，对个别的字段进行校验 2017年5月31日15:11:52
        /// </summary>
        /// <param name="newRule"></param>
        /// <returns></returns>
        private bool CheckCardVoucherRuleData(CardVoucherRule newRule, CardVoucherRule oldRule, out bool isPutIn)
        {
            isPutIn = this.IsPutIn(oldRule);
            if (isPutIn)
            {
                //CardVoucherRule oldRule = await cvrRepAsync.GetByCVRIDAndMallID(newRule.ID, newRule.MallID);
                List<bool> checkBooleanValue = new List<bool>();
                checkBooleanValue.Add(oldRule.Name == newRule.Name);//NameChanged
                checkBooleanValue.Add(oldRule.StoreCount == newRule.StoreCount || newRule.IsThirdVCode);//storeCountChanged
                //checkBooleanValue.Add(oldRule.DiscountAmount == newRule.DiscountAmount);//DiscountAmount_changed

                checkBooleanValue.Add(newRule.Verification == VerificationType.None || oldRule.Verification == newRule.Verification);//Verification_changed

                #region 适用商场验证（集团券）
                //已投放的集团券，不能变更适用商场
                if (newRule.LevelType == LevelType.Group)
                {
                    checkBooleanValue.Add(newRule.JoinMallList.Count != oldRule.JoinMallList.Count);
                    List<long> newJoinMallIDList = newRule.JoinMallList.Select(x => x.ID).Distinct().ToList();
                    List<long> oldJoinMallIDList = oldRule.JoinMallList.Select(x => x.ID).Distinct().ToList();
                    checkBooleanValue.Add(oldJoinMallIDList.All(newJoinMallIDList.Contains) && oldJoinMallIDList.Count == newJoinMallIDList.Count);
                }
                #endregion

                return checkBooleanValue.All(c => c);
            }
            return true;
        }

        /// <summary>
        /// 判断卡券是否已投放
        /// </summary>
        /// <param name="newRule"></param>
        /// <returns>true:已投放;false:未投放</returns>
        private bool IsPutIn(CardVoucherRule oldRule)
        {
            //CardVoucherRule oldRule = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID);
            //此处的逻辑是：当总库存和可用库存相等的时候，显示为未投放
            return oldRule.StoreCount != oldRule.StoreOverCount;

        }

        #region 删除券模板

        #region 删除集团券模板
        /// <summary>
        /// 删除集团券模板
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public async Task<Result> DeleteGroupCouponRule(long id, long updateID, string updateName, long groupID)
        {
            Result result = new Result();

            #region 基础入参校验
            if (id < 1 || groupID < 1)
            {
                result.Code = Code.ParameterError;
                result.Message = Code.ParameterError.Description();
                return result;
            }
            #endregion

            #region 判断该集团券是否已进行过分配
            List<CardVoucherRule> distribRuleList = await cvrRepAsync.GetAllDistribIDByGroupRuleID(groupID, id);
            if (distribRuleList.Any())
            {
                result.Code = Code.DeleteCommonFiledFailure;
                result.Message = "券已分配，不能再对券模板进行删除";
                return result;
            }
            #endregion

            #region 判断是否已进行投放
            var checkDeletePutInResult = await CheckDeleteCVRPutIn(groupID, 0, id);
            if (checkDeletePutInResult.Code != Code.Success)
            {
                result.Code = checkDeletePutInResult.Code;
                result.Message = checkDeletePutInResult.Message;
                return result;
            }
            var cvr = checkDeletePutInResult.Data;  //券模板实体
            #endregion

            #region 进行数据修改
            result = await RuleDataDelete(groupID, 0, cvr, updateID, updateName);
            #endregion

            return result;
        }
        #endregion

        #region 删除商场券模板
        /// <summary>
        /// 删除商场券模板
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Result> DeleteCouponRule(long id, long updateID, string updateName, long mallID)
        {
            Result result = new Result();

            #region 基础入参校验
            if (id < 1 || mallID < 1)
            {
                result.Code = Code.ParameterError;
                result.Message = Code.ParameterError.Description();
                return result;
            }
            #endregion

            #region 判断是否已进行投放
            var checkDeletePutInResult = await CheckDeleteCVRPutIn(0, mallID, id);
            if (checkDeletePutInResult.Code != Code.Success)
            {
                result.Code = checkDeletePutInResult.Code;
                result.Message = checkDeletePutInResult.Message;
                return result;
            }
            var cvr = checkDeletePutInResult.Data;
            #endregion

            #region 进行数据修改
            result = await RuleDataDelete(0, mallID, cvr, updateID, updateName);
            #endregion

            return result;
        }
        #endregion

        #region 判断要删除的券模板是否已经投放
        /// <summary>
        /// 判断要删除的券模板是否已经投放
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">券模板ID</param>
        /// <returns></returns>
        private async Task<Result<CardVoucherRule>> CheckDeleteCVRPutIn(long groupID, long mallID, long id)
        {
            Result<CardVoucherRule> result = new Result<CardVoucherRule>();

            var cvr = await cvrRepAsync.GetStoreByID(groupID, mallID, id);
            //判断当前的券模板的状态
            if (cvr.State == State.Deleted)
            {
                result.Code = Code.CouponDelete;
                result.Message = Code.CouponDelete.Description();
                return result;
            }
            //是否已进行投放
            if (cvr.StoreCount != cvr.StoreOverCount || (await picmRep.IsPutIn(groupID, mallID, id)))
            {
                result.Code = Code.DeleteCommonFiledFailure;
                result.Message = Code.DeleteCommonFiledFailure.Description();
                return result;
            }

            result.Data = cvr;
            return result;
        }
        #endregion

        #region 删除券模板数据
        /// <summary>
        /// 删除券模板数据
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvr">要删除的券模板实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        private async Task<Result> RuleDataDelete(long groupID, long mallID, CardVoucherRule cvr, long updateID, string updateName)
        {
            Result result = new Result();

            #region 如果是第三方的券先删除第三方券，然后在将券模板逻辑删除
            if (cvr.IsThirdVCode && cvr.StoreCount > 0)
            {
                //只有商场券才支持第三方券码（cvr.IsThirdVCode is true）
                var filterForThirdPart = ThirdPartyVCodeRepositoryAsync.Filter.Where(x => x.MallID == mallID && x.CardVoucherRuleID == cvr.ID);
                bool deleteFlag = await tpvcRepAsync.LogicalDelete(cvr.ID, updateID, updateName, mallID);
                if (!deleteFlag)//如果删除成功
                {
                    result.Code = Code.Failure;
                    result.Message = Code.Failure.Description();
                    return result;
                }
            }
            #endregion

            #region 将券模板状态置为删除
            await cvrRepAsync.DeleteByID(groupID, mallID, cvr.ID, cvr.StoreCount, cvr.StoreOverCount, updateID, updateName);
            #endregion

            #region 删除CouponRule表中的对应数据
            await ccCouponRuleRepAsync.DeleteByPlatformID(cvr.ID);
            #endregion

            #region 新增日志
            await olra.Add(new OperatingLog()
            {
                ContentAfter = cvr.State.Description(),
                ContentBefore = State.Deleted.Description(),
                GroupID = groupID,
                MallID = mallID,
                OperatingID = updateID,
                OperatingName = updateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(CardVoucherRule),
                Type = Enum.LogType.Update
            });
            #endregion

            result.Code = Code.Success;
            result.Message = Code.Success.Description();
            return result;
        }
        #endregion

        #endregion

        #region 修改库存

        /// <summary>
        /// 修改库存
        /// </summary>
        /// <param name="cvrid">卡券模板ID</param>
        /// <param name="storeCount">库存(正数加，负数减)</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <returns></returns>
        public async Task<CardVoucherRule> OperatingStoreCount(long cvrid, int storeCount, long mallID, long groupID
            , long userID, string userName)
        {
            if (cvrid < 1 || (mallID < 1 && groupID < 1) || userID < 1 || storeCount == 0)
            {
                return null;
            }

            return await cvrRepAsync.OperatingStoreCount(cvrid, storeCount, mallID, groupID, userID, userName);
        }

        #endregion

        #region 减少库存[减少第三方VCode的库存专用方法]

        /// <summary>
        /// 减少库存[减少第三方VCode的库存专用方法]
        /// </summary>
        /// <param name="cvrid">卡券模板ID</param>
        /// <param name="count">减少的数量</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="updateID">操作人ID</param>
        /// <param name="updateName">操作人姓名</param>
        public async Task<Result<int>> LessenStoreCount(long cvrid, int count, long mallID, long updateID, string updateName)
        {
            if (cvrid < 1 || mallID < 1 || updateID < 1 || count < 1)
            {
                return new Result<int>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            //校验要修改的券模板是否有充足库存
            CardVoucherRule storeRule = await cvrRepAsync.GetByCVRIDAndMallID(cvrid, mallID);
            if (storeRule == null)
            {
                return new Result<int>() { Code = Code.DataEmpty, Message = "未找到对应券模板" };
            }
            if (storeRule.StoreOverCount < count)
            {
                return new Result<int>() { Code = Code.StockNotEnough, Message = "库存不足，扣减失败" };
            }

            ThirdPartyVCode tpvc = new ThirdPartyVCode();
            tpvc.CardVoucherRuleID = cvrid;
            tpvc.MallID = mallID;
            tpvc.State = State.Normal;
            tpvc.UseState = UseCouponState.Normal;
            //查询出当前满足条件的数据及其数量
            var data = await tpvcService.GetPageList(tpvc, null, null, count, 1);
            //判断现有数据的数量是否小于需要被删除的数量
            if (data.Item2 < count)
            {
                return new Result<int>() { Code = Code.DataIsLessThanTheNumberOfDeleted, Message = Code.DataIsLessThanTheNumberOfDeleted.Description() };
            }
            //删除数据,并获取删除失败的数据
            var FailureList = await tpvcService.LogicalDelete(data.Item1, updateID, updateName);
            //取得实际删除的数量
            int SuccessCount = count - FailureList.Count;
            //减少券模板的库存
            var cvr = await cvrRepAsync.OperatingStoreCount(cvrid, -SuccessCount, mallID, 0, updateID, updateName);

            //#region 调用微信接口操作库存

            //if (cvr != null && cvr.WXCardID != null && SuccessCount > 0)
            //{
            //    var bsspr = new BeSameStockPostRequest();
            //    bsspr.cardId = cvr.WXCardID;
            //    bsspr.MallID = mallID;
            //    bsspr.cardRuleNo = cvr.RuleNo;
            //    //bsspr.stock_value = cvr.StoreOverCount;
            //    bsspr.stock_value = cvr.StoreCount;
            //    var returnData = Mc.OPService.Client.APIClient.GetInstance.BeSameStock(bsspr);

            //    if (returnData.Code != OPCodeEnum.Success)
            //    {
            //        await cvrRepAsync.UpdateWXCheckState(mallID, cvr.WXCardID, CheckState.InventoryWXSyncFailure);
            //        var result = new Result<int>();
            //        result.Code = Code.WXCardUpdateFailed;
            //        result.Message = result.Code.Description() + "；" + returnData.Message;
            //        return result;
            //    }
            //}

            //#endregion

            return new Result<int>() { Code = Code.Success, Message = Code.Success.Description(), Data = SuccessCount };
        }

        #endregion

        //#region 修改可用库存[投放专用]

        ///// <summary>
        ///// 修改可用库存[投放专用]
        ///// </summary>
        ///// <param name="id">卡券模板ID</param>
        ///// <param name="storeOverCount">库存(正数加，负数减)</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="userName">用户姓名</param>
        ///// <returns></returns>
        //public Task<CardVoucherRule> OperatingStoreOverGount(long id, int storeOverCount, long mallID, long userID, string userName)
        //{
        //    if (id < 1 || mallID < 1 || userID < 1 || storeOverCount == 0)
        //    {
        //        return null;
        //    }
        //    return cvrRepAsync.OperatingStoreOverGount(id, storeOverCount, mallID, 0, userID, userName);
        //}

        //#endregion


        #region 重置投放的库存
        /// <summary>
        /// 重置投发的库存 -- 对接API - PutinCouponBatch接口
        /// </summary>
        /// <returns></returns>
        public async Task<Response> ResettingPutInStockNew(long mallID, long thirdPartyID, string thirdPartyName, List<long> ids, long userID, string userName)
        {
            if (ids.Count < 1 || mallID < 1 || userID < 1)
            {
                return new Response() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            var opeParamList = new List<PutInCouponEntity>();

            #region 获取券投放信息

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mallID,
                PICMIDList = ids
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);


            #endregion

            foreach (var putManage in PutInCouponManageList.Data)
            {
                PutInCouponEntity opeParam = new PutInCouponEntity();
                opeParam.CardVoucherRuleID = putManage.CardVoucherRuleID;
                opeParam.EPMaxGet = putManage.EPMaxGet;
                opeParam.EDMaxGet = putManage.EDMaxGet;
                opeParam.ID = putManage.ID;
                opeParam.IsEDMaxGetInfinite = putManage.IsEDMaxGetInfinite;
                opeParam.IsEPMaxGetInfinite = putManage.IsEPMaxGetInfinite;
                opeParam.PutInChannelID = putManage.PutInChannelID;
                //opeParam.StoreCount = putManage.StoreOverGount;//删除的时候不需要传入
                opeParam.ThirdPartyID = thirdPartyID;
                opeParam.ThirdPartyName = thirdPartyName;
                opeParam.ThirdPartyItemID = Guid.NewGuid().ToString();
                opeParam.Type = putManage.Type;
                opeParamList.Add(opeParam);
            }

            if (opeParamList.Count <= 0)
            {
                return new Response() { Code = Code.Success, Message = Code.Success.Description() };
            }

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                MallID = mallID,
                UserID = userID,
                UserName = userName,
                DeletePutInCoupon = opeParamList
            };

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);

            return new Response() { Code = Code.Success, Message = Code.Success.Description() };
        }


        #endregion

        #region 通过商场ID+商户ID集合查询券模板【接口】

        /// <summary>
        /// 通过商场ID+商户ID集合查询券模板
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<List<CouponCardVoucherRuleModel>>> GetCVRByMallIDAndShopIDList(CouponCardVoucherRuleSearchParam param)
        {
            if (param.MallID < 1)
            {
                return new Response<List<CouponCardVoucherRuleModel>>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            var data = param.JoinShopIDList == null || param.JoinShopIDList.Count == 0 ? await cvrRepAsync.GetCVRByMallIDAndShopIDList(param.MallID, null) : await cvrRepAsync.GetCVRByMallIDAndShopIDList(param.MallID, param.JoinShopIDList);

            var data2 = Util.ModelConverter.ConvertObject<List<CardVoucherRule>, List<CouponCardVoucherRuleModel>>(data);

            if (data == null)
            {
                return new Response<List<CouponCardVoucherRuleModel>>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };

            }
            return new Response<List<CouponCardVoucherRuleModel>>() { Code = Code.Success, Message = Code.Success.Description(), Data = data2 };
        }

        #endregion

        #region 得到卡券模板的状态

        /// <summary>
        /// 得到卡券模板的状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<int>> GetCouponRuleState(GetCouponRuleStateParam param)
        {
            MPResponse<int> result = new MPResponse<int>();
            var filter = CardVoucherRuleRepositoryAsync.Filter.Eq(nameof(CardVoucherRule.ID), param.CardVoucherRuleID)
                     & CardVoucherRuleRepositoryAsync.Filter.Eq(nameof(CardVoucherRule.MallID), param.MallID);

            var projection = CardVoucherRuleRepositoryAsync.Projection.Include(nameof(CardVoucherRule.State));
            var cvr = await cvrRepAsync.GetAsync(filter, projection);
            if (cvr == null)
            {
                result.Code = Code.DataEmpty;
                result.Message = Code.DataEmpty.Description();
                result.Data = -1;
                return result;
            }
            result.Code = Code.Success;
            result.Message = Code.Success.Description();
            result.Data = (int)cvr.State;
            return result;
        }

        #endregion

        #region 根据券模板编号查询对应ID
        /// <summary>
        /// 根据券模板编号查询对应ID【商场】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ruleNo"></param>
        /// <returns></returns>
        public async Task<long> GetIDByRuleNo(long mallID, string ruleNo)
        {
            CardVoucherRule rule = await cvrRepAsync.GetByRuleNo(mallID, 0, ruleNo);
            return rule != null ? rule.ID : 0;
        }
        /// <summary>
        /// 根据券模板编号查询对应ID【集团】
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="ruleNo"></param>
        /// <returns></returns>
        public async Task<long> GetIDByGroupRuleNo(long groupID, string ruleNo)
        {
            CardVoucherRule rule = await cvrRepAsync.GetByRuleNo(0, groupID, ruleNo);
            return rule != null ? rule.ID : 0;
        }
        #endregion

    }

    #endregion
}
