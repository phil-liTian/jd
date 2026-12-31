using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Model;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Incentive.Business;
using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.Enum.Other;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.ContractModel.MP;
using Mc.Incentive.MP.Repository;
using Mc.Incentive.MP.Service.RPCClient;
using MongoDB.Repository;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 高级规则
    /// </summary>
    public class IncentiveAdvancedRuleService
    {
        #region 仓储
        /// <summary>
        /// 满赠活动高级规则表-异步仓储
        /// </summary>
        private IncentiveAdvancedRuleRepositoryAsync IncentiveRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠活动基础规则表-异步仓储
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync baseRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>(); }
        }

        #endregion

        #region 删除某一项信息
        /// <summary>
        /// 删除投放的抽奖或奖项
        /// </summary>
        /// <param name="id">高级规则ID</param>
        /// <param name="putID">投放ID货抽奖ID</param>
        /// <param name="updateID">更新人ID</param>
        /// <param name="updateName">更新人姓名</param>
        /// <param name="isLotteryOrCoupon">是抽奖还是奖券</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> DelByPutID(long id, long putID, long updateID, string updateName, bool isLotteryOrCoupon)
        {
            return await IncentiveRepAsync.DelByPutID(id: id, putID: putID, updateID: updateID, updateName: updateName, isLotteryOrCoupon: isLotteryOrCoupon);
        }

        #endregion

        #region 修改状态
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> ModifyStatus(long id, StateType statu)
        {
            return await IncentiveRepAsync.ModifyStatus(id: id, statu: statu);
        }

        #endregion 

        #region 根据商场ID与基础规则ID查询
        ///// <summary>
        ///// 根据商场ID与基础规则ID查询
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="ibrId">基础规则ID</param>
        ///// <returns></returns>
        //public async Task<List<IncentiveAdvancedRule>> GetList_Async(long mallID, long ibrId)
        //{
        //    return await IncentiveRepAsync.GetList_Async(mallID: mallID, ibrId: ibrId);
        //}
        #endregion

        /// <summary>
        /// 返回规则内容
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveRuleResponse>> GetRuleContentList(long mallID, long ibrId)
        {
            var ruleList = await IncentiveRepAsync.GetList_Async(mallID: mallID, ibrId: ibrId);
            return await GetRuleContentList(ruleList, ibrId);
        }
        /// <summary>
        /// 返回规则内容
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveRuleResponse>> GetRuleContentListForGroup(long groupID, long ibrId)
        {
            var ruleList = await IncentiveRepAsync.GetListForGroup_Async(groupID: groupID, ibrId: ibrId);
            return await GetRuleContentList(ruleList, ibrId);
        }

        /// <summary>
        /// 返回规则内容
        /// </summary>
        /// <param name="ruleList"></param>
        /// <param name="ibrId"></param>
        /// <returns></returns>
        private async Task<List<IncentiveRuleResponse>> GetRuleContentList(List<IncentiveAdvancedRule> ruleList, long ibrId)
        {
            var list = new List<IncentiveRuleResponse>();
            var baseEn = await baseRepAsync.GetAsync(ibrId);
            if (baseEn != null && ruleList.Count > 0)
            {
                foreach (var item in ruleList)
                {
                    var ruleEn = new IncentiveRuleResponse();
                    if (item.IsSendCoupon)
                    {
                        if (item.JoinCouponList != null && item.JoinCouponList.Count > 0)
                        {
                            ruleEn.CouponContentList = item.JoinCouponList.Select(o => o.Name).ToList();
                        }
                    }
                    if (item.IsSendLottery)
                    {
                        if (item.JoinLotteryList != null && item.JoinLotteryList.Count > 0)
                        {
                            ruleEn.LotteryContentList = item.JoinLotteryList.Select(o => o.Name).ToList();
                        }
                    }
                    ruleEn.ID = item.ID;
                    ruleEn.IncentiveAsk = RuleBusiness.GetConsumeDetailDesc(baseEn, item);
                    ruleEn.IsDraft = RuleBusiness.AdvanceRuleIsDraft(baseEn, item);
                    ruleEn.ConsumeMoney = item.ConsumeMoney;
                    ruleEn.ConsumeMoneyMax = item.ConsumeMoneyMax;
                    ruleEn.ConsumeScore = item.ConsumeScore;
                    ruleEn.ConsumeScoreMax = item.ConsumeScoreMax;
                    ruleEn.ConsumeNumber = item.ConsumeNumber;
                    ruleEn.ConsumeNumberMax = item.ConsumeNumberMax;

                    if (item.IsSendLottery)
                    {
                        if (item.JoinLotteryList != null && item.JoinLotteryList.Count > 0)
                        {
                            ruleEn.LotteryContentList = item.JoinLotteryList.Select(o => o.Name).ToList();
                        }
                    }
                    ruleEn.Name = item.Name;
                    ruleEn.StateDesc = item.State.Description();
                    if (item.IsSendScore)
                    {
                        ruleEn.ScoreContent = item.SendScore + "积分";
                    }
                    ruleEn.Rank = item.Rank;
                    list.Add(ruleEn);
                }
            }
            return list;
        }

        /// <summary>
        /// 返回规则内容
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveRuleResponse>> GetCopyRuleContentList(long mallID, long ibrId)
        {
            var ruleList = await IncentiveRepAsync.GetList_Async(mallID: mallID, ibrId: ibrId);
            return await GetCopyRuleContentList(ruleList, ibrId);
        }

        /// <summary>
        /// 返回规则内容（集团版）
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveRuleResponse>> GetCopyRuleContentListForGroup(long groupID, long ibrId)
        {
            var ruleList = await IncentiveRepAsync.GetListForGroup_Async(groupID: groupID, ibrId: ibrId);
            return await GetCopyRuleContentList(ruleList, ibrId);
        }

        /// <summary>
        /// 返回规则内容 (TODO: 与GetRuleContentList有何区别?)
        /// </summary>
        /// <param name="ruleList"></param>
        /// <param name="ibrId"></param>
        /// <returns></returns>
        public async Task<List<IncentiveRuleResponse>> GetCopyRuleContentList(List<IncentiveAdvancedRule> ruleList, long ibrId)
        {
            var list = new List<IncentiveRuleResponse>();
            var baseEn = await baseRepAsync.GetAsync(ibrId);
            if (baseEn != null && ruleList.Count > 0)
            {
                foreach (var item in ruleList)
                {
                    var ruleEn = new IncentiveRuleResponse();
                    if (item.IsSendCoupon)
                    {
                        if (item.JoinCouponList != null && item.JoinCouponList.Count > 0)
                        {
                            ruleEn.CouponContentList = item.JoinCouponList.Select(o => o.Name).ToList();
                        }
                    }
                    if (item.IsSendLottery)
                    {
                        if (item.JoinLotteryList != null && item.JoinLotteryList.Count > 0)
                        {
                            ruleEn.LotteryContentList = item.JoinLotteryList.Select(o => o.Name).ToList();
                        }
                    }
                    ruleEn.ID = item.ID;
                    ruleEn.IncentiveAsk = RuleBusiness.GetConsumeDetailDesc(baseEn, item);
                    ruleEn.IsDraft = RuleBusiness.AdvanceRuleIsDraft(baseEn, item);

                    if (item.IsSendLottery)
                    {
                        if (item.JoinLotteryList != null && item.JoinLotteryList.Count > 0)
                        {
                            ruleEn.LotteryContentList = item.JoinLotteryList.Select(o => o.Name).ToList();
                        }
                    }
                    ruleEn.Name = item.Name;
                    if ((item.IsSendScore && item.SendScore < 1) || item.IsSendLottery || item.IsSendCoupon)
                    {
                        ruleEn.StateDesc = "草稿";
                    }
                    else
                    {
                        ruleEn.StateDesc = item.State.Description();
                    }
                    if (item.IsSendScore)
                    {
                        ruleEn.ScoreContent = item.SendScore + "积分";
                    }
                    ruleEn.Rank = item.Rank;
                    list.Add(ruleEn);
                }
            }
            return list;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(IncentiveAdvancedRule entity)
        {
            await IncentiveRepAsync.InsertAsync(entity);
        }

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entitys"></param>
        /// <returns></returns>
        public async Task InsertBatch_Async(List<IncentiveAdvancedRule> entitys)
        {
            await IncentiveRepAsync.InsertBatchAsync(entities: entitys);
        }

        /// <summary>
        /// 删除高级规则
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="ruleId">基础规则ID</param>
        /// <returns></returns>
        public async Task DelSenior(long mallId, long ruleId)
        {
            await IncentiveRepAsync.DelSenior(mallId: mallId, ruleId: ruleId);
        }

        #region 根据商场ID与基础规则ID查询

        /// <summary>
        /// 根据商场ID与基础规则ID查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetList_Async(long mallID, long ibrId)
        {
            return await IncentiveRepAsync.GetList_Async(mallID: mallID, ibrId: ibrId);
        }

        #endregion

        #region { 根据集团ID与基础规则ID查询 }

        /// <summary>
        /// 根据集团ID与基础规则ID查询
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetListForGroup_Async(long groupID, long ibrId)
        {
            return await IncentiveRepAsync.GetListForGroup_Async(groupID: groupID, ibrId: ibrId);
        }

        #endregion


        /// <summary>
        /// 修改库存初始投放信息
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="couponList">卡券</param>
        /// <returns></returns>
        public async Task ModifyByID(long id, List<JoinCoupon> couponList)
        {
            await IncentiveRepAsync.ModifyByID(id: id, couponList: couponList);
        }

        /// <summary>
        /// 修改参与名额
        /// </summary>
        /// <param name="id">高级规则ID</param>
        /// <param name="addJoinCount">修改数量</param>
        /// <param name="hideJoinCount">隐藏参与名额（传值则修改，不传值不做修改）</param>
        /// <returns></returns>
        public async Task<bool> ModifyJoinCount(long id, int addJoinCount, bool? hideJoinCount = null)
        {
            return await IncentiveRepAsync.ModifyJoinCount(id: id, addJoinCount: addJoinCount, hideJoinCount);
        }

        /// <summary>
        /// 修改 是否隐藏参与名额 配置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="hideJoin"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task ModifyHideJoin(long id, bool hideJoin, long updateId, string updateName)
        {
            await IncentiveRepAsync.ModifyHideJoin(id, hideJoin, updateId, updateName);
        }

        /// <summary>
        /// 根据ID删除（逻辑）
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> FindAndDel(long id)
        {
            return await IncentiveRepAsync.ModifyStatus(id: id, statu: StateType.Deleted);
        }

        /// <summary>
        /// 根据ID删除（物理）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> DelAdvanceRule(long id)
        {
            return await IncentiveRepAsync.FindOneAndDeleteAsync(x => x.ID == id);
        }


        /// <summary>
        /// 根据商场ID与基础规则ID查询高级规则信息
        /// </summary>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<long> GetCountByBaseRuleID(long ibrId)
        {
            return await IncentiveRepAsync.GetCountByBaseRuleID(ibrId: ibrId);
        }

        /// <summary>
        /// 根据基础规则ID查询高级规则信息
        /// </summary>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetByBaseRuleID(long ibrId)
        {
            return await IncentiveRepAsync.GetByBaseRuleID(ibrId: ibrId);
        }

        /// <summary>
        /// 根据Id查询
        /// </summary>
        /// <param name="ruleId">高级规则ID</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> GetById(long ruleId)
        {
            return await IncentiveRepAsync.GetAsync(x => x.ID == ruleId);
        }

        /// <summary>
        /// 根据ID修改抽奖不选中或券不选中
        /// </summary>
        /// <param name="id">高级规则ID</param>
        /// <param name="isLottery">是否是抽奖</param>
        /// <returns></returns>
        public async Task ModifyIsCheck(long id, bool isLottery = true)
        {
            await IncentiveRepAsync.ModifyIsCheck(id: id, isLottery: isLottery);
        }

        /// <summary>
        /// 修改值
        /// </summary>
        /// <param name="entity">修改值</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> ModifyAdvancedRule(IncentiveAdvancedRule entity)
        {
            return await IncentiveRepAsync.ModifyAdvancedRule(entity: entity);
        }

        /// <summary>
        /// 回滚投放的库存
        /// </summary>
        /// <param name="baseRuleID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="specifiedPICMDic">key为Guid值，Value为对应PICM值</param>
        /// <returns></returns>
        public async Task<APIResponse> ResettingPutInStock(long baseRuleID, long userID, string userName, Dictionary<string, long> specifiedPICMDic)
        {
            #region 基本参数验证

            if (baseRuleID <= 0 || userID < 1 || specifiedPICMDic.Count <= 0)
            {
                return new APIResponse() { Code = APIClientCode.ParamError, Message = APIClientCode.ParamError.GetDesc() };
            }

            var baseRule = await baseRepAsync.GetAsync(x => x.ID == baseRuleID);

            if (baseRule == null)
            {
                return new APIResponse() { Code = APIClientCode.DataIsNull, Message = APIClientCode.DataIsNull.GetDesc() };
            }

            #endregion

            #region 获取券投放信息

            List<long> ids = specifiedPICMDic.Select(x => x.Value).Distinct().ToList();

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                GroupID = baseRule.GroupID,
                MallID = baseRule.MallID,
                PICMIDList = ids
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            #endregion

            #region 构建回滚接口入参

            var opeParamList = new List<PutInCouponEntity>();

            foreach (var item in specifiedPICMDic)
            {
                PutInCouponEntity opeParam = new PutInCouponEntity();
                var putManage = PutInCouponManageList.Data.Where(x => x.ID == item.Value).FirstOrDefault();

                opeParam.CardVoucherRuleID = putManage.CardVoucherRuleID;
                opeParam.EPMaxGet = putManage.EPMaxGet;
                opeParam.EDMaxGet = putManage.EDMaxGet;
                opeParam.ID = putManage.ID;
                opeParam.IsEDMaxGetInfinite = putManage.IsEDMaxGetInfinite;
                opeParam.IsEPMaxGetInfinite = putManage.IsEPMaxGetInfinite;
                opeParam.PutInChannelID = putManage.PutInChannelID;
                //opeParam.StoreCount = putManage.StoreOverGount;//删除的时候不需要传入
                opeParam.ThirdPartyID = baseRule.ID;
                opeParam.ThirdPartyName = baseRule.Name;
                opeParam.ThirdPartyItemID = item.Key;
                //opeParam.Type = putManage.Type;
                opeParamList.Add(opeParam);
            }

            #endregion

            if (opeParamList.Count <= 0)
            {
                return new APIResponse() { Code = APIClientCode.Success, Message = APIClientCode.Success.GetDesc() };
            }

            #region 回滚库存

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                GroupID = baseRule.GroupID,
                MallID = baseRule.MallID,
                UserID = userID,
                UserName = userName,
                DeletePutInCoupon = opeParamList
            };

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);

            #endregion

            return new APIResponse() { Code = APIClientCode.Success, Message = APIClientCode.Success.GetDesc() };
        }

        /// <summary>
        /// 修改库存，调用PutInCouponBatch接口，给UpdatePutInCoupon赋值
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="putInCouponList"></param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponBatchModel>> OperatingPutInStoreCount(long groupID, long mallID, long userID, string userName, List<PutInCouponEntity> putInCouponList)
        {
            var result = new APIResponse<PutInCouponBatchModel>();

            #region 参数验证

            if (mallID <= 0 && groupID <= 0)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.Description();
                return result;
            }

            if (putInCouponList != null && putInCouponList.Count <= 0)
            {
                result.Code = APIClientCode.Success;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            var putInCouponsParam = new PutInCouponsParam()
            {
                GroupID = groupID,
                MallID = groupID > 0 ? 0 : mallID,
                UserID = userID,
                UserName = userName,
                UpdatePutInCoupon = putInCouponList
            };

            return await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);
        }

        /// <summary>
        /// 新增投放
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="putInCouponList"></param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponBatchModel>> InitPutInV2(long groupID, long mallID, long userID, string userName, List<PutInCouponEntity> putInCouponList)
        {
            var result = new APIResponse<PutInCouponBatchModel>();

            #region 参数验证

            if (putInCouponList.Count <= 0 || (mallID <= 0 && groupID <= 0))
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            var putInCouponsParam = new PutInCouponsParam()
            {
                GroupID = groupID,
                MallID = groupID > 0 ? 0 : mallID,
                UserID = userID,
                UserName = userName,
                AddPutInCoupon = putInCouponList
            };

            // 调用批量投发接口
            return await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);
        }


        /// <summary>
        /// 修改权重排序
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateRank(IaRuleUpdateRankParam request, long updateID, string updateName)
        {
            //基础入参校验
            if (request == null || (request.MallID <= 0 && request.MGroupID <= 0) || request.IARID <= 0 || request.Rank < 0)
            {
                return new MPResponse() { Code = Code.CodeEnum.ParamsError, Message = Code.CodeEnum.ParamsError.Description() };
            }

            IncentiveAdvancedRule iaRule = await IncentiveRepAsync.ModifyRank(request, updateID, updateName);
            //避免在新增子规则后直接修改时页面上提示message（此时还未将该子规则保存到数据库中）
            //if (iaRule == null)
            //{
            //    return new MPResponse() { Code = Code.CodeEnum.DataIsNull, Message = "未找到对应高级规则，修改失败" };
            //}

            return new MPResponse();
        }


        #region 获取配置的游戏活动数据

        /// <summary>
        /// 获取配置的游戏活动数据
        /// </summary>
        /// <param name="biidList"></param>
        /// <param name="lotteryVersion">抽奖版本</param>
        /// <returns></returns>
        public async Task<APIResult<List<Mc.Lottery.ContractModel.DTO.BasicInformationModel>>> GetLotteryList(List<JoinLottery> joinLotteryList, long mallID)
        {
            //老版抽奖(V1，旧域名 lottery.service.mallcoo.cn)已下线，统一走V2查询
            if (joinLotteryList == null || joinLotteryList.Count == 0)
            {
                return new APIResult<List<Lottery.ContractModel.DTO.BasicInformationModel>>()
                {
                    Code = (int)Code.CodeEnum.Success,
                    Data = new List<Lottery.ContractModel.DTO.BasicInformationModel>()
                };
            }

            return await GetV2LotteryList(joinLotteryList, mallID);
        }

        /// <summary>
        /// 调用V2的查询指定游戏活动接口
        /// </summary>
        /// <param name="joinLotteryList"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private static async Task<APIResult<List<Lottery.ContractModel.DTO.BasicInformationModel>>> GetV2LotteryList(List<JoinLottery> joinLotteryList, long mallID)
        {
            //拼接接口入参
            var request = new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.LotteryParam()
            {
                mallID = mallID,
                TypeIDsList = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.TypeIDs>()
            };
            var lotteryLookup = joinLotteryList.ToLookup(x => x.LotteryType);
            foreach (var group in lotteryLookup)
            {
                Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.TypeIDs typeIds = new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.TypeIDs()
                {
                    lotteryType = group.Key,
                    BIIDList = group.Select(x => x.BIID).ToList()
                };
                request.TypeIDsList.Add(typeIds);
            }

            //调用接口
            Mallcoo.Fun.Service.ContractModel.APIResponse<List<LotteryInfoModel>> rawResponse = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.GetLotteryInfoByIDList(request);
            //拼接结果集
            APIResult<List<Mc.Lottery.ContractModel.DTO.BasicInformationModel>> lotteryResult = new APIResult<List<Lottery.ContractModel.DTO.BasicInformationModel>>();
            lotteryResult.Code = rawResponse.Code;
            lotteryResult.Message = rawResponse.Message;
            lotteryResult.Data = new List<Lottery.ContractModel.DTO.BasicInformationModel>();
            foreach (var infoModel in rawResponse.Data)
            {
                Lottery.ContractModel.DTO.BasicInformationModel basicModel = new Lottery.ContractModel.DTO.BasicInformationModel()
                {
                    ID = infoModel.LotteryID,
                    DisplayTimeBegin = infoModel.LotteryStartTime,
                    DisplayTimeEnd = infoModel.LotteryEndTime,
                    Name = infoModel.LotteryName,
                    Type = (Lottery.Enum.LotteryType)infoModel.LotteryType,
                    TypeStr = infoModel.LotteryTypeName,
                    StatusStr = "正常",
                    Url = infoModel.Url
                };
                lotteryResult.Data.Add(basicModel);
            }

            return lotteryResult;
        }
        #endregion

    }
}
