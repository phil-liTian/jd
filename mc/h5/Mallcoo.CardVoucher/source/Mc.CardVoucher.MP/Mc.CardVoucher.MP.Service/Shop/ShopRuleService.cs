using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Service.Audit;
using Mc.CardVoucher.MP.Service.Common;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Shop
{
    /// <summary>
    /// 商户券模板service
    /// </summary>
    public class ShopRuleService
    {
        #region GetInstance
        private static Lazy<ShopRuleService> _lazy = new Lazy<ShopRuleService>(() => { return new ShopRuleService(); });
        public static ShopRuleService GetInstance => _lazy.Value;
        private ShopRuleService() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static readonly CardVoucherRuleService cvrService = new CardVoucherRuleService();

        private static readonly CMSService cmsService = new CMSService();

        private readonly CouponConfigService couponConfigService = new CouponConfigService();

        /// <summary>
        /// 券模板审核表仓储
        /// </summary>
        private AuditRuleRecordRepositoryAsync AuditRuleRecordRep => RepositoryContainer.Resolve<AuditRuleRecordRepositoryAsync>();

        /// <summary>
        /// 券模板仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync RuleRep => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 券模板审核更正记录表 仓储
        /// </summary>
        private RuleAuditModifyRecordRepositoryAsync RuleAuditModifyRecordRep = RepositoryContainer.Resolve<RuleAuditModifyRecordRepositoryAsync>();
        #endregion


        #region 模板分页查询
        /// <summary>
        /// 模板分页查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result<List<ShopCardVoucherPageModel>>> CardVoucherPage(GetRulePageRequest request)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return new Result<List<ShopCardVoucherPageModel>>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            CardVoucherRule cvr = new CardVoucherRule()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                State = State.Normal,
                Name = request.Name
            };
            Result<List<CardVoucherPageModel>> rawResult = await cvrService.GetPageList3(cvr, DateTime.MinValue, DateTime.MinValue, pageSize: request.PageSize, pageIndex: request.PageIndex, isPWDVer: false, isThirdVCode: false, isStock: request.IsStock, blevelType: BlevelType.Shop);

            #region 结果集拼接
            Result<List<ShopCardVoucherPageModel>> result = new Result<List<ShopCardVoucherPageModel>>()
            {
                Code = rawResult.Code,
                Message = rawResult.Message
            };
            if (rawResult.Data != null)
            {
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<CardVoucherPageModel>, List<ShopCardVoucherPageModel>>(rawResult.Data);
            }
            #endregion

            //判断每个券模板是否能支持修改
            PageRuleCanEdit(result.Data);

            return result;
        }

        /// <summary>
        /// 处理本页券模板能否修改
        /// </summary>
        /// <param name="data">结果集</param>
        /// <returns></returns>
        private void PageRuleCanEdit(List<ShopCardVoucherPageModel> data)
        {
            if (data == null || data.Count == 0)
            {
                return;
            }

            foreach (var shopRule in data)
            {
                Result ruleCanEditResult = AuditRuleService.GetInstance.RuleCanEdit(shopRule.ActiveStatus);
                shopRule.RuleCanEdit = ruleCanEditResult.Code == Code.Success;
            }
        }
        #endregion

        #region 获取券模板详情
        /// <summary>
        /// 获取券模板详情
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<Result<GetRuleDetailModel>> GetRuleDetail(GetRuleDetailRequest request)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return new Result<GetRuleDetailModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            var rs = await cvrService.GetByCVRIDAndMallID(request.CVRID, request.MallID, 0, request.ShopID);

            Result<GetRuleDetailModel> result = new Result<GetRuleDetailModel>()
            {
                Code = rs.Code,
                Message = rs.Message,
                Data = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, GetRuleDetailModel>(rs.Data)
            };
            if (rs.Data != null)
            {
                //是否已做过投放
                result.Data.IsPutIn = RuleHandle.IsPutIn(rs.Data);

                #region 审核相关信息处理
                Result ruleCanEditResult = await AuditRuleService.GetInstance.RuleCanEdit(request.MallID, request.CVRID);
                result.Data.RuleCanEdit = ruleCanEditResult.Code == Code.Success;
                //驳回或停用时，查询其对应的审核说明
                if (result.Data.ActiveStatus == ActiveStatus.Reject || result.Data.ActiveStatus == ActiveStatus.Disabled)
                {
                    AuditRuleRecord auditRecord = await AuditRuleRecordRep.GetNewest(request.MallID, request.CVRID);
                    result.Data.Opinion = auditRecord?.Opinion;
                }
                #endregion
            }

            return result;
        }
        #endregion


        #region 券模板新增
        /// <summary>
        /// 券模板新增
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        public async Task<Result<AddRuleModel>> AddRule(RuleModifyRequest request, long cmsUserID, string cmsUserName)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return new Result<AddRuleModel> { Code = Code.ParameterError, Message = "商场和商户ID必填" };
            }

            CardVoucherRule cvr = Mc.Util.ModelConverter.ConvertObject<RuleModifyRequest, CardVoucherRule>(request);

            //入参处理
            await HandleAddRuleParam(cvr);

            Result addResult = await cvrService.Add(cvr, 4, cmsUserID, cmsUserName);

            Result<AddRuleModel> result = new Result<AddRuleModel>();
            result.Code = addResult.Code;
            result.Message = addResult.Message;
            result.Data = new AddRuleModel()
            {
                RuleID = cvr.ID,
                RuleNo = cvr.RuleNo
            };

            return result;
        }

        #region 新增券模板入参处理
        /// <summary>
        /// 新增券模板入参处理
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        private async Task HandleAddRuleParam(CardVoucherRule cvr)
        {
            #region 适用商场赋值
            Mall.Entity.Mall mall = await cmsService.GetMallByID(cvr.MallID);
            cvr.JoinMallList = new List<Entity.JoinMall>();
            cvr.JoinMallList.Add(new Entity.JoinMall()
            {
                ID = cvr.MallID,
                Name = mall.Name,
                Logo = mall.Logo
            });
            #endregion

            #region 适用商户赋值
            Mall.Entity.Shop shop = await cmsService.GetShopByID(cvr.ShopID);
            cvr.JoinShopList = new List<Entity.JoinShop>();
            cvr.JoinShopList.Add(new Entity.JoinShop()
            {
                ID = cvr.ShopID,
                MallID = cvr.MallID,
                Name = shop.Name,
                Logo = shop.Logo
            });
            #endregion

            cvr.MallName = mall.Name;
            cvr.MallLogo = mall.Logo;
            cvr.Verification = VerificationType.ShopVerification;
            cvr.LevelType = LevelType.Shop;
            cvr.CreateLevelType = CreateLevelType.OneSelf;

            cvr.Color = "#63b359";

            #region 激活状态
            //需要审核则是草稿状态，不需要则直接是已激活状态
            bool isAuditShopRule = await couponConfigService.IsAuditShopRule(cvr.MallID);
            cvr.ActiveStatus = isAuditShopRule ? ActiveStatus.Draft : ActiveStatus.Activated;
            #endregion
        }
        #endregion

        #endregion

        #region 操作券模板库存
        /// <summary>
        /// 操作券模板库存
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人</param>
        /// <returns></returns>
        public async Task<Result> OperatingRuleStore(OperatingRuleStoreRequest request, long updateID, string updateName)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            if (request.StoreCount > 0 && request.StoreCount > 1000000)
            {
                return new Result() { Code = Code.ParameterError, Message = "单次增加库存数量不能超过100万！" };
            }

            //获取修改前的券模板信息，用作记录
            CardVoucherRule ruleBefore = await RuleRep.GetByCVRIDAndMallID(request.ID, request.MallID);

            //判断券模板是否可以修改
            Result ruleCanEditResult = AuditRuleService.GetInstance.RuleCanEdit(ruleBefore.ActiveStatus);
            if (ruleCanEditResult.Code != Code.Success)
            {
                return ruleCanEditResult;
            }

            var cvr = await cvrService.OperatingStoreCount(request.ID, request.StoreCount, request.MallID, 0, updateID, updateName);
            if (cvr != null)
            {
                //处理对应审核信息
                await AuditProcess(cvr, ruleBefore, updateID, updateName);
            }
            Result result = new Result
            {
                Code = cvr == null ? Code.Failure : Code.Success
            };
            result.Message = result.Code.Description();
            return result;
        }
        #endregion


        #region 券模板编辑
        /// <summary>
        /// 券模板编辑
        /// </summary>
        /// <param name="request">请求入参</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人</param>
        /// <returns></returns>
        public async Task<Result> ModifyRule(RuleModifyRequest request, long updateID, string updateName)
        {
            CardVoucherRule cvr = Mc.Util.ModelConverter.ConvertObject<RuleModifyRequest, CardVoucherRule>(request);

            if (cvr.ID <= 0 || cvr.MallID <= 0 || cvr.ShopID <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            #region XSS验证
            if (!RuleHandle.XSSValidate(cvr))
            {
                return new Result() { Code = Code.Failure, Message = "提交失败，请勿输入html标签或JS脚本！" };
            }
            #endregion

            //判断券模板是否可以修改
            Result ruleCanEditResult = await AuditRuleService.GetInstance.RuleCanEdit(cvr.MallID, cvr.ID);
            if (ruleCanEditResult.Code != Code.Success)
            {
                return ruleCanEditResult;
            }

            //获取修改前的券模板信息，用作记录
            CardVoucherRule ruleBefore = await RuleRep.GetByCVRIDAndMallID(cvr.ID, cvr.MallID);

            //修改券模板信息
            Result result = await cvrService.Modify(cvr, true, updateID, updateName);
            if (result.Code == Code.Success)
            {
                //处理对应审核信息
                await AuditProcess(cvr, ruleBefore, updateID, updateName);
            }

            return result;
        }

        #region 处理审核信息
        /// <summary>
        /// 处理审核信息
        /// </summary>
        /// <param name="cvr">修改后的券模板实体</param>
        /// <param name="ruleBefore">修改前的券模板实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        private async Task AuditProcess(CardVoucherRule cvr, CardVoucherRule ruleBefore, long updateID, string updateName)
        {
            AuditRuleRecord auditRecord = await AuditRuleRecordRep.GetPending(cvr.MallID, cvr.ShopID, cvr.ID);
            //若没有对应未处理的审核，则后续流程无需再处理
            if (auditRecord != null)
            {
                //将对应审核驳回置为已处理
                await AuditRuleRecordRep.Process(auditRecord.ID, updateID, updateName);
            }

            CouponConfig couponConfig = await couponConfigService.GetByMallID(cvr.MallID);
            if (couponConfig.IsAuditShopRule)
            {
                //将指定券模板重新变为草稿状态
                await RuleRep.UpdateToDraft(cvr.MallID, cvr.ID, updateID, updateName);
            }

            //记录修改前的券模板信息
            await AddAuditModifyRecord(auditRecord?.ID, ruleBefore);
        }
        #endregion

        #region 记录修改前的券模板信息
        /// <summary>
        /// 记录修改前的券模板信息
        /// </summary>
        /// <param name="id">审核ID</param>
        /// <param name="ruleBefore">修改前的券模板实体</param>
        /// <returns></returns>
        private async Task AddAuditModifyRecord(string id, CardVoucherRule ruleBefore)
        {
            DateTime nowTime = DateTime.Now;
            RuleAuditModifyRecord record = new RuleAuditModifyRecord()
            {
                AuditRecordID = id,
                RuleID = ruleBefore.ID,
                RuleInfo = ruleBefore,
                CreateTime = nowTime,
                UpdateTime = nowTime
            };

            await RuleAuditModifyRecordRep.Add(record);
        }
        #endregion

        #endregion
    }
}
