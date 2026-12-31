using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.CouponSettlement;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Custom;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Repository.CouponSettlement;
using Mc.Coupon.API.Repository.TaskR;
using Mc.Coupon.API.Service.Core;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Operating
{
    /// <summary>
    /// 券核销 service
    /// </summary>
    public class UseCouponService
    {
        #region GetInstance
        private static Lazy<UseCouponService> _lazy = new Lazy<UseCouponService>(() => { return new UseCouponService(); });
        public static UseCouponService GetInstance => _lazy.Value;
        private UseCouponService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券系统配置-异步仓储
        /// </summary>
        private CouponConfigRepositoryAsync ccRepAsync => RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();

        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券附属模板信息 - 异步仓储
        /// </summary>
        //private CouponAffiliateRepositoryAsync CouponAffiliateV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();
        private CouponAffiliateV2RepositoryAsync CouponAffiliateV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券附属模板信息V1 - 异步仓储（用于半岛酒店备注字段写入）
        /// </summary>
        //private CouponAffiliateRepositoryAsync CouponAffiliateV1RepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        /// <summary>
        /// 核销规则表 - 异步仓储
        /// </summary>
        private VerificationRuleRepositoryAsync VerifiRuleRepAsync => RepositoryContainer.Resolve<VerificationRuleRepositoryAsync>();

        /// <summary>
        /// 券操作记录-异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync coRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        /// <summary>
        /// 卡券用户信息补全任务 - 异步仓储
        /// </summary>
        private CouponUserComplementTaskRepositoryAsync cuctRepAsync => RepositoryContainer.Resolve<CouponUserComplementTaskRepositoryAsync>();

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRepAsync => RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();

        /// <summary>
        /// 商场配置-异步仓储
        /// </summary>
        private MallConfigRepositoryReaderAsync mcRepAsync => RepositoryContainer.Resolve<MallConfigRepositoryReaderAsync>();

        /// <summary>
        /// 商户配置-异步仓储
        /// </summary>
        private ShopConfigRepositoryAsync scRepAsync => RepositoryContainer.Resolve<ShopConfigRepositoryAsync>();

        /// <summary>
        /// 核销接口后续流程补全任务 - 异步仓储
        /// </summary>
        private ChangeCouponFollowUpTaskRepositoryAsync ccfutRepAsync => RepositoryContainer.Resolve<ChangeCouponFollowUpTaskRepositoryAsync>();

        /// <summary>
        /// 券明细结算信息补全任务表 - 异步仓储
        /// </summary>
        private CouponInfoCompleteTaskRepository couponInfoCompleteTaskRepAsync => RepositoryContainer.Resolve<CouponInfoCompleteTaskRepository>();
        #endregion

        #region 券核销

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<UseCouponModel>> UseCoupon(UseCouponParam param)
        {
            #region 参数验证
            var result = new APIResponse<UseCouponModel>();
            if (param.MallID < 0 || string.IsNullOrWhiteSpace(param.MallName) || param.ChangeChannel == CouponChangeChannelV2.None || param.OperatorID < 0
                || string.IsNullOrWhiteSpace(param.OperatorName) || param.UseInfoList == null || param.UseInfoList.Count == 0 || param.ChangePlatform == CouponChangePlatformV2.None
                || (param.OrderAmount.HasValue && param.OrderAmount < 0))
            {
                return result.SetResponse(APIClientCode.ParamError);
            }
            #endregion

            #region 通过券码获取券相关数据
            var cviList = await cviRepAsync.GetListForUse(param.MallID, param.UseInfoList.Select(x => x.VCode));
            if (cviList == null || cviList.Count != param.UseInfoList.Count)
            {
                return result.SetResponse(APIClientCode.ParamError_Use);
            }
            //获取券对应的券附属规则数据
            //IEnumerable<long> couponIDs = cviList.Select(x => x.ID);
            //List<CouponAffiliate> affiliateList = await CouponAffiliateV2RepAsync.GetListForUse(couponIDs);
            IEnumerable<long> cav2IDs = cviList.Select(x => x.CAV2ID).Distinct();
            List<CouponAffiliateV2> affiliateList = await CouponAffiliateV2RepAsync.GetListForUse(cav2IDs);
            //if (affiliateList.Count != couponIDs.Count())
            if (affiliateList.Count != cav2IDs.Count())
            {
                return result.SetResponse(APIClientCode.DataError, APIClientCode.DataError.GetDesc() + "【券附属模板数据有问题】");
            }
            //获取券对应的核销规则数据
            List<VerificationRule> vrList = await VerifiRuleRepAsync.GetListByVersionIDs(cviList.Select(x => x.VerifiRuleVersionID).Distinct());
            #endregion

            #region 获取要核销的券上的用户
            APIResponse<Dictionary<string, UserBatchCModel>> batchUserResult = await GetUsersByUseCoupons(cviList);
            if (batchUserResult.Code != APIClientCode.Success)
            {
                return result.SetResponse(batchUserResult);
            }
            if (batchUserResult.Data == null || batchUserResult.Data.Count == 0)
            {
                return result.SetResponse(APIClientCode.UseUserStatusError, "用户状态异常，无法核销");
            }
            #endregion

            #region 循环核销

            //存储核销成功的
            var successList = new List<UseCoupon_Out>();
            //存储核销失败的
            var failureList = new List<UseCoupon_Out>();
            //已经核销成功的券信息
            var cviList_success = new List<CardVoucherInfo>();
            var nowTime = DateTime.Now;
            foreach (var item in param.UseInfoList)
            {
                #region 判断是否还需要继续执行
                if (param.IsAllSuccess && failureList.Count > 0)
                {
                    break;
                }
                #endregion

                #region 获取当前券码对应的券相关信息
                var cvi = cviList.FirstOrDefault(x => x.VCode == item.VCode);
                if (cvi == null)
                {
                    failureList.Add(new UseCoupon_Out() { VCode = item.VCode, Code = APIClientCode.ParamError, CodeMsg = APIClientCode.ParamError.GetDesc() + "【此券码没有对应的券数据】" });
                    continue;
                }
                var affiliate = affiliateList.FirstOrDefault(x => x.ID == cvi.CAV2ID);
                if (affiliate == null)
                {
                    failureList.Add(new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.DataError, CodeMsg = APIClientCode.DataError.GetDesc() + "【券模板数据不存在或者状态异常】" });
                    continue;
                }
                VerificationRule vr = vrList.FirstOrDefault(x => x.ID == cvi.VerifiRuleVersionID);
                #endregion

                //获取券对应的用户信息
                batchUserResult.Data.TryGetValue(cvi.UserID.ToString(), out UserBatchCModel user);

                #region 核销前的数据验证
                var checkUseRestrictModel = CheckUseRestrict(param.OrderAmount, param.ChangeChannel, param.UseShopID, cvi, affiliate, vr, user);
                if (checkUseRestrictModel.Code != APIClientCode.Success)
                {
                    failureList.Add(checkUseRestrictModel);
                    continue;
                }
                #endregion

                #region 核销
                //赋值核销数据
                cvi = GetUseCouponOperatorInfo(cvi, vr, param);
                //核销
                var useResult = await cviRepAsync.Use(cvi);
                //判断是否核销成功
                if (useResult == null)
                {
                    failureList.Add(new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.UseFailure, CodeMsg = APIClientCode.UseFailure.GetDesc() });
                    continue;
                }
                cvi.UseState = UseCouponState.Used;
                cviList_success.Add(cvi);
                //将特殊字段值保存到附属信息的备注字段中
                await SaveBanDaoHotelRemarkNode(cvi, affiliate, param);

                //将定制的 支付方式 字段值记录到备注字段中
                #endregion

                #region 组装核销成功结果
                var successModel = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, UseCoupon_Out>(cvi);
                successModel.UseShopID = cvi.OperatorShopID;
                successModel.UseShopName = cvi.OperatorShopName;
                successModel.OperatorTime = nowTime;
                successModel.Code = APIClientCode.Success;
                successModel.CodeMsg = successModel.Code.GetDesc();
                successModel.CVRID = cvi.CardVoucherRuleID;
                successModel.CVRNo = affiliate.CouponCenterRuleNo;
                successModel.VCode = item.VCode;
                successList.Add(successModel);
                #endregion
            }

            #endregion

            #region 判断是否需要进行回滚核销
            if (param.IsAllSuccess && failureList.Count > 0)
            {
                /**
                 * 需要撤销核销
                 */
                //获取所有成功的券ID
                var cviIDList = cviList_success.Select(x => x.ID).ToList();
                //撤销已经核销掉的券
                await cviRepAsync.CancelUse(cviIDList);
                //回滚保存的备注字段值
                //await CancelSaveBanDaoHotelRemarkNode(cviIDList, param);
                await CancelSaveBanDaoHotelRemarkNode(cviList_success, param);

                result.Code = APIClientCode.PartOfTheSuccessOfTheFailure;
                result.Message = $"整体核销失败（{failureList.First().CodeMsg}）";
                result.Data = new UseCouponModel();
                result.Data.MallID = param.MallID;
                result.Data.UseInfoList = new List<UseCoupon_Out>();
                result.Data.UseInfoList.AddRange(failureList);
                return result;
            }
            #endregion

            //核销成功后续流程补全任务保存
            await SavenUseFollowUp(cviList_success, param.ChangeChannel, param.ChangePlatform, param.OperatorID, param.OperatorName);

            //核销成功结算信息补全任务保存
            await SaveCouponInfoCompleteTask(cviList_success);

            #region 组装成功返回结果
            result.Code = APIClientCode.Success;
            result.Message = result.Code.GetDesc();
            result.Data = new UseCouponModel();
            result.Data.UseInfoList = new List<UseCoupon_Out>();
            result.Data.MallID = param.MallID;
            result.Data.UseInfoList.AddRange(successList);
            if (!param.IsAllSuccess && failureList.Count > 0)
            {
                result.Data.UseInfoList.AddRange(failureList);
            }
            return result;
            #endregion
        }

        #region 特殊字段值存到券附属信息的备注字段处理
        /// <summary>
        /// 将特殊字段值保存到附属信息的备注字段中（定制需求）
        /// V2：克隆现有的CouponAffiliateV2记录，写入备注字段后插入新记录，再更新券的CAV2ID指向新记录
        /// </summary>
        /// <param name="cvi">当前券实体（会更新其CAV2ID）</param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task SaveBanDaoHotelRemarkNode(CardVoucherInfo cvi, CouponAffiliateV2 originalAffiliate, UseCouponParam request)
        {
            //如果支付方式没有值，则不需要记录
            if (!IsSaveBanDaoHotelRemarkNode(request))
            {
                return;
            }

            //记录支付方式字段
            RemarkNode rn1 = new RemarkNode()
            {
                OriginalName = BanDaoHotelConstant.PayWayName,
                OriginalValue = request.PayWay + ""
            };
            //记录支付币种字段
            RemarkNode rn2 = new RemarkNode()
            {
                OriginalName = BanDaoHotelConstant.PayCurrencyName,
                OriginalValue = request.PayCurrency + ""
            };
            //记录支付的港币金额、以及对应的人名币金额（港币和人名币互相转换）
            RemarkNode rn3 = null;
            RemarkNode rn4 = null;
            if (request.PayCurrency == (int)PayCurrenType.RMB)
            {
                //人名币
                rn3 = new RemarkNode()
                {
                    OriginalName = BanDaoHotelConstant.PayRMBName,
                    OriginalValue = request.OrderAmount + ""
                };
                //港币
                rn4 = new RemarkNode()
                {
                    OriginalName = BanDaoHotelConstant.PayHKDName,
                    OriginalValue = ConvertRMBToHKD(request.OrderAmount) + ""
                };
            }
            else if (request.PayCurrency == (int)PayCurrenType.HKD)
            {
                //人名币
                rn3 = new RemarkNode()
                {
                    OriginalName = BanDaoHotelConstant.PayRMBName,
                    OriginalValue = ConvertHKDToRMB(request.OrderAmount) + ""
                };
                //港币
                rn4 = new RemarkNode()
                {
                    OriginalName = BanDaoHotelConstant.PayHKDName,
                    OriginalValue = request.OrderAmount + ""
                };
            }

            //V1：直接更新CouponAffiliate表中对应券的备注字段
            //await CouponAffiliateV1RepAsync.SetRemarkNode(cvi.ID, rn1, rn2, rn3, rn4);

            if (originalAffiliate == null)
            {
                return;
            }
            //克隆现有的CouponAffiliateV2记录，写入备注字段后插入新记录
            var newAffiliate = Mc.Util.ModelConverter.ConvertObject<CouponAffiliateV2, CouponAffiliateV2>(originalAffiliate);
            newAffiliate.ID = await CouponAffiliateV2RepAsync.CreateNewID();
            //以券ID（CouponAffiliate.ID）生成MD5作为新记录的UniqueID
            newAffiliate.UniqueID = CouponBusiness.ComputeMD5(cvi.ID.ToString());
            newAffiliate.Remark1 = rn1;
            newAffiliate.Remark2 = rn2;
            newAffiliate.Remark3 = rn3;
            newAffiliate.Remark4 = rn4;
            newAffiliate.CreateTime = DateTime.Now;
            newAffiliate.UpdateTime = DateTime.Now;
            await CouponAffiliateV2RepAsync.Add(newAffiliate);

            //更新券的CAV2ID指向新记录
            if (cvi.CAV2IDHis == null)
            {
                cvi.CAV2IDHis = new List<long>();
            }
            cvi.CAV2IDHis.Add(cvi.CAV2ID);
            cvi.CAV2ID = newAffiliate.ID;
            await cviRepAsync.UpdateCAV2ID(cvi.ID, cvi.CAV2ID, cvi.CAV2IDHis);
        }

        /// <summary>
        /// 回滚保存的备注字段值（定制需求）
        /// V2：仅清除回滚券对应的那些新克隆记录上的备注字段
        /// </summary>
        /// <param name="cviList">需要回滚的券实体列表（其CAV2ID已更新为新克隆记录的ID）</param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task CancelSaveBanDaoHotelRemarkNode(IEnumerable<CardVoucherInfo> cviList, UseCouponParam request)
        {
            //如果支付方式没有值，则不需要回滚
            if (!IsSaveBanDaoHotelRemarkNode(request))
            {
                return;
            }
            var cav2IDs = cviList.Select(x => x.CAV2ID).Distinct();
            //var cviIDs = cviList.Select(x => x.ID).Distinct();
            //await CouponAffiliateV1RepAsync.CancelSetRemarkNode(cviIDs);
            await CouponAffiliateV2RepAsync.CancelSetRemarkNode(cav2IDs);
        }

        /// <summary>
        /// 是否需要保存半岛酒店的备注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private bool IsSaveBanDaoHotelRemarkNode(UseCouponParam request)
        {
            //如果支付方式没有值，则不需要记录
            if (!request.PayWay.HasValue || request.PayWay <= 0
                || !request.PayCurrency.HasValue || request.PayCurrency <= 0
                || !request.OrderAmount.HasValue || request.OrderAmount <= 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 将人名币转换为港币
        /// </summary>
        /// <param name="orderAmount">订单金额</param>
        /// <returns></returns>
        private decimal ConvertRMBToHKD(double? orderAmount)
        {
            decimal rate = decimal.Parse(System.Configuration.ConfigurationManager.AppSettings["RMBTOHKDRate"]);
            decimal hkdAmount = (decimal)orderAmount.Value * rate;
            return Math.Round(hkdAmount, 2);
        }

        /// <summary>
        /// 将港币转换为人名币
        /// </summary>
        /// <param name="orderAmount">订单金额</param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private decimal ConvertHKDToRMB(double? orderAmount)
        {
            decimal rate = decimal.Parse(System.Configuration.ConfigurationManager.AppSettings["HKDToRMBRate"]);
            decimal rmbAmount = (decimal)orderAmount.Value * rate;
            return Math.Round(rmbAmount, 2);
        }
        #endregion

        /// <summary>
        /// 核销成功结算信息补全任务保存
        /// </summary>
        /// <param name="cviList_success"></param>
        /// <returns></returns>
        private async Task SaveCouponInfoCompleteTask(List<CardVoucherInfo> cviList_success)
        {
            if (cviList_success == null || cviList_success.Count == 0) { return; }

            List<CouponInfoCompleteTask> taskList = new List<CouponInfoCompleteTask>(cviList_success.Count);
            foreach (CardVoucherInfo coupon in cviList_success)
            {
                CouponInfoCompleteTask task = new CouponInfoCompleteTask()
                {
                    //核销
                    SettlementStatus = 1,
                    TaskStatus = 1,
                    Count = 0,
                    NextExecTime = DateTime.Now,
                    MallID = coupon.MallID,
                    CouponID = coupon.ID,
                    OperatorTime = DateTime.Now,
                    OperatorName = coupon.OperatorName,
                    OperatorMallID = coupon.OperatorMallID,
                    OperatorMallName = coupon.OperatorMallName,
                    OperatorShopID = coupon.OperatorShopID,
                    OperatorShopName = coupon.OperatorShopName,
                    Desc = "核销创建任务",
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                taskList.Add(task);
            }

            await couponInfoCompleteTaskRepAsync.AddBatch(taskList);
        }

        #region 获取要核销的券对应的用户信息
        /// <summary>
        /// 获取要核销的券对应的用户信息
        /// </summary>
        /// <param name="couponList"></param>
        /// <returns></returns>
        private async Task<APIResponse<Dictionary<string, UserBatchCModel>>> GetUsersByUseCoupons(List<CardVoucherInfo> couponList)
        {
            #region 券核销是否校验用户，当关闭时（false），将不会再依赖用户中心服务去查询用户并做对应用户校验
            if (!ApolloApplicationConfig.Coupon_Use_CheckUser_Switch)
            {
                Dictionary<string, UserBatchCModel> userDic = new Dictionary<string, UserBatchCModel>();
                foreach (CardVoucherInfo coupon in couponList)
                {
                    if (userDic.ContainsKey(coupon.UserID.ToString()))
                    {
                        continue;
                    }

                    userDic.Add(coupon.UserID.ToString(), new UserBatchCModel() { UserID = coupon.UserID, MallID = coupon.MallID });
                }
                return new APIResponse<Dictionary<string, UserBatchCModel>>() { Data = userDic };
            }
            #endregion

            var getUserBatchRequest = new GetUserBatchRequest()
            {
                GetList = new List<GetUserBatchModel>()
            };
            foreach (CardVoucherInfo coupon in couponList)
            {
                //避免重复添加
                bool userExists = getUserBatchRequest.GetList.Exists(x => x.RefID == coupon.UserID.ToString());
                if (userExists)
                {
                    continue;
                }

                getUserBatchRequest.GetList.Add(new GetUserBatchModel()
                {
                    MallID = coupon.MallID,
                    ParaType = 1, //1|用户ID
                    ParaValue = coupon.UserID.ToString(),
                    RefID = coupon.UserID.ToString()
                });
            }

            //获取对应用户信息
            var getUserBatchResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(getUserBatchRequest);
            if (getUserBatchResponse.Data == null)
            {
                getUserBatchResponse.Data = new UserBatchDicCModel();
            }
            if (getUserBatchResponse.Data.UserBatchDic == null)
            {
                getUserBatchResponse.Data.UserBatchDic = new Dictionary<string, UserBatchCModel>();
            }
            return new APIResponse<Dictionary<string, UserBatchCModel>>()
            {
                Code = (APIClientCode)getUserBatchResponse.Code,
                Message = getUserBatchResponse.Message,
                Data = getUserBatchResponse.Data.UserBatchDic
            };
        }
        #endregion

        #region 核销信息拼接
        /// <summary>
        /// 核销信息拼接
        /// </summary>
        /// <param name="cvi">要核销的券实体</param>
        /// <param name="vr">核销规则表</param>
        /// <param name="param">核销接口入参</param>
        /// <returns></returns>
        private CardVoucherInfo GetUseCouponOperatorInfo(CardVoucherInfo cvi, VerificationRule vr, UseCouponParam param)
        {
            //赋值核销数据
            cvi.OperatorMallID = param.MallID;
            cvi.OperatorMallName = param.MallName;
            cvi.OperatorShopID = param.UseShopID;
            cvi.OperatorShopName = param.UseShopName;
            cvi.OperatorID = param.OperatorID;
            cvi.OperatorName = param.OperatorName;
            cvi.VerificationSource = param.ChangeChannel;
            cvi.POSID = param.POSID;
            cvi.TradeSerialNo = param.TradeSerialNo;
            cvi.OrderNo = param.OrderNo;
            cvi.ThirdOperator = param.ThirdOperator;
            cvi.OrderAmount = param.OrderAmount;

            //设置商户优惠金额补差
            SetUseCouponShopCompenScale(cvi, vr);

            return cvi;
        }

        /// <summary>
        /// 设置商户优惠金额补差
        /// </summary>
        /// <param name="cvi"></param>
        /// <param name="vr"></param>
        private void SetUseCouponShopCompenScale(CardVoucherInfo cvi, VerificationRule vr)
        {
            //默认是0，未设置→按Subsidy补贴
            cvi.ShopCompenScale = 0;
            cvi.IsShopCompenScaleSet = false;

            //如果是商户核销且开启了商户按比例补差，则需要记录使用的商户对应的补差比例
            if (cvi.Verification == VerificationType.ShopVerification && cvi.IsCompensation && cvi.IsCompenScale)
            {
                if (vr.JoinShopList != null && vr.JoinShopList.Count > 0)
                {
                    JoinShop useJoinShop = vr.JoinShopList.FirstOrDefault(x => x.ID == cvi.OperatorShopID);
                    if (useJoinShop != null)
                    {
                        cvi.ShopCompenScale = useJoinShop.CompenScale;
                        //兼容老数据：IsCompenScaleSet 缺失时，CompenScale > 0 也视为已设置
                        cvi.IsShopCompenScaleSet = useJoinShop.IsCompenScaleSet || useJoinShop.CompenScale > 0;
                    }
                }
            }
        }
        #endregion

        #endregion

        #region 口令核销

        /// <summary>
        /// 口令核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<PasswordUseModel>> PasswordUse(PasswordUseParam param)
        {
            #region 参数验证
            var result = new APIResponse<PasswordUseModel>();
            if (param.ChangeChannel == CouponChangeChannelV2.None || param.MallID < 1 || string.IsNullOrWhiteSpace(param.MallName) || string.IsNullOrWhiteSpace(param.Password) || param.UserID < 1 || string.IsNullOrWhiteSpace(param.VCode))
            {
                return result.SetResponse(APIClientCode.ParamError);
            }
            #endregion

            var nowTime = DateTime.Now;

            #region 通过券码获取券相关数据
            var cvi = (await cviRepAsync.GetListForUse(param.MallID, new List<string>() { param.VCode.Trim() })).FirstOrDefault();
            if (cvi == null || cvi.UserID != param.UserID)
            {
                return result.SetResponse(APIClientCode.ParamError_Use);
            }
            //CouponAffiliate affiliate = (await CouponAffiliateV2RepAsync.GetListForUse(new List<long>() { cvi.ID })).FirstOrDefault();
            CouponAffiliateV2 affiliate = (await CouponAffiliateV2RepAsync.GetListForUse(new List<long>() { cvi.CAV2ID })).FirstOrDefault();
            if (affiliate == null)
            {
                return result.SetResponse(APIClientCode.DataError, APIClientCode.DataError.GetDesc() + "【券附属模板数据异常】");
            }
            VerificationRule vr = await VerifiRuleRepAsync.GetByVerisionID(cvi.VerifiRuleVersionID);
            #endregion

            #region 商场核销检查
            var checkMallUseResult = await CheckMallUse(param, affiliate);
            if (checkMallUseResult.Code != APIClientCode.Success)
            {
                return result.SetResponse(checkMallUseResult);
            }
            #endregion

            #region 商户核销检查
            var checkShopUseResult = await CheckShopUse(param, affiliate, cvi, vr);
            if (checkShopUseResult.Code != APIClientCode.Success)
            {
                return result.SetResponse(checkShopUseResult);
            }
            Shop shop = checkShopUseResult.Data ?? new Shop(); //核销商户
            #endregion

            #region 核销前的数据验证
            var checkUseResponse = await CheckPasswordUseRestrict(param.MallID, param.ChangeChannel, shop.ID, cvi, affiliate, vr);
            if (checkUseResponse.Code != APIClientCode.Success)
            {
                return result.SetResponse(checkUseResponse);
            }
            #endregion

            var operatorName = cvi.NickName;

            #region 核销

            #region 赋值核销数据
            cvi.OperatorMallID = param.MallID;
            cvi.OperatorMallName = param.MallName;
            cvi.OperatorShopID = shop.ID;
            cvi.OperatorShopName = shop.Name;
            cvi.OperatorID = cvi.UserID;
            cvi.OperatorName = operatorName;
            cvi.VerificationSource = param.ChangeChannel;

            //设置商户优惠金额补差
            SetUseCouponShopCompenScale(cvi, vr);
            #endregion

            //核销
            var useResult = await cviRepAsync.Use(cvi);
            //判断是否核销成功
            if (useResult == null)
            {
                return result.SetResponse(APIClientCode.UseFailure);
            }
            cvi.UseState = useResult.UseState;
            cvi.OperatorTime = useResult.OperatorTime;
            #endregion

            //核销成功后续流程补全任务保存
            await SavenUseFollowUp(new List<CardVoucherInfo>() { cvi }, param.ChangeChannel, param.ChangePlatform, cvi.UserID, operatorName);

            #region 组装返回结果
            result.Code = APIClientCode.Success;
            result.Message = result.Code.Description();
            result.Data = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, PasswordUseModel>(cvi);
            return result;
            #endregion
        }

        #region 口令核销 - 商场核销校验
        /// <summary>
        /// 口令核销 - 商场核销校验
        /// </summary>
        /// <param name="param">口令核销接口入参</param>
        /// <param name="affiliate">券附属信息实体</param>
        /// <returns></returns>
        private async Task<APIResponse> CheckMallUse(PasswordUseParam param, CouponAffiliateV2 affiliate)
        {
            APIResponse response = new APIResponse();
            //判断是否为商场核销
            if (affiliate.Verification != VerificationType.MallVerification)
            {
                return response;
            }

            //查询商场核销口令
            var mc = await mcRepAsync.GetForPasswordUse(param.MallID);
            if (mc == null || string.IsNullOrWhiteSpace(mc.PasswordForVerify))
            {
                return response.SetResponse(APIClientCode.VerifyPasswordDisable, APIClientCode.VerifyPasswordDisable.GetDesc() + ".3");
            }
            //验证核销口令
            if (param.Password != mc.PasswordForVerify)
            {
                return response.SetResponse(APIClientCode.VerifyPasswordError, APIClientCode.VerifyPasswordError.GetDesc() + ".1");
            }

            return response;
        }
        #endregion

        #region 口令核销 - 商户核销校验
        /// <summary>
        /// 口令核销 - 商户核销校验
        /// </summary>
        /// <param name="param">口令核销接口入参</param>
        /// <param name="affiliate">券附属信息实体</param>
        /// <param name="cvi">券实体</param>
        /// <param name="vr">券核销信息实体</param>
        /// <returns></returns>
        private async Task<APIResponse<Shop>> CheckShopUse(PasswordUseParam param, CouponAffiliateV2 affiliate, CardVoucherInfo cvi
            , VerificationRule vr)
        {
            APIResponse<Shop> response = new APIResponse<Shop>();
            //判断是否为商户核销
            if (affiliate.Verification != VerificationType.ShopVerification)
            {
                return response;
            }

            var sc = await scRepAsync.GetForPasswordUse(param.MallID, param.Password);
            if (sc == null)
            {
                return response.SetResponse(APIClientCode.VerifyPasswordError, APIClientCode.VerifyPasswordError.GetDesc() + ".2");
            }

            if (vr == null || !vr.JoinShopList.Select(x => x.ID).Contains(sc.ShopID))
            {
                return response.SetResponse(APIClientCode.VerifyPasswordError, APIClientCode.VerifyPasswordError.GetDesc() + ".3");
            }

            //获取商户信息
            response.Data = await shopRepAsync.GetByID(sc.ShopID);
            if (response.Data == null)
            {
                return response.SetResponse(APIClientCode.UseShopError, APIClientCode.UseShopError.GetDesc());
            }

            return response;
        }
        #endregion

        #region 口令核销前数据检查
        /// <summary>
        /// 口令核销前数据检查
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="changeChannel">操作渠道</param>
        /// <param name="useShopID">核销商户ID</param>
        /// <param name="cvi">要核销的券信息实体</param>
        /// <param name="affiliate">券对应附属信息实体</param>
        /// <param name="vr">券核销方信息实体</param>
        /// <returns></returns>
        private async Task<APIResponse> CheckPasswordUseRestrict(long mallID, CouponChangeChannelV2 changeChannel, long useShopID
            , CardVoucherInfo cvi, CouponAffiliateV2 affiliate, VerificationRule vr)
        {
            APIResponse response = new APIResponse();

            #region 获取要核销的券上的用户
            APIResponse<Dictionary<string, UserBatchCModel>> batchUserResult = await GetUsersByUseCoupons(new List<CardVoucherInfo>() { cvi });
            if (batchUserResult.Code != APIClientCode.Success)
            {
                return response.SetResponse(batchUserResult);
            }
            if (batchUserResult.Data == null || batchUserResult.Data.Count == 0)
            {
                return response.SetResponse(APIClientCode.UseUserStatusError, "用户状态异常，无法核销");
            }
            #endregion

            #region 判断当前券模板是否启用啦口令核销
            if (!affiliate.IsPwdForVerify)
            {
                return response.SetResponse(APIClientCode.VerifyPasswordDisable, APIClientCode.VerifyPasswordDisable.GetDesc() + ".1");
            }
            #endregion

            #region 获取券系统对当前商场的配置信息
            var cc = await ccRepAsync.Get(mallID);
            //判断当前券类型是否启用啦口令核销
            if (cc == null || cc.TypeList == null || cc.TypeList.Count == 0 || !cc.TypeList.Contains((int)affiliate.Type))
            {
                return response.SetResponse(APIClientCode.VerifyPasswordDisable, APIClientCode.VerifyPasswordDisable.GetDesc() + ".2");
            }
            #endregion

            //获取券对应的用户信息
            batchUserResult.Data.TryGetValue(cvi.UserID.ToString(), out UserBatchCModel user);

            #region 核销前的数据验证
            var checkUseRestrictModel = CheckUseRestrict(null, changeChannel, useShopID, cvi, affiliate, vr, user);
            if (checkUseRestrictModel.Code != APIClientCode.Success)
            {
                response.Code = checkUseRestrictModel.Code;
                response.Message = checkUseRestrictModel.CodeMsg;
                return response;
            }
            #endregion

            return response;
        }
        #endregion

        #endregion

        #region 券核销限制验证
        /// <summary>
        /// 券核销限制验证
        /// </summary>
        /// <param name="orderAmount">订单门槛金额</param>
        /// <param name="changeChannel">核销渠道</param>
        /// <param name="useShopID">核销商户ID</param>
        /// <param name="cvi">核销券实体</param>
        /// <param name="affiliate">券对应附属信息实体</param>
        /// <param name="vr">券核销方实体</param>
        /// <param name="user">核销券上的用户信息</param>
        /// <returns></returns>
        private UseCoupon_Out CheckUseRestrict(double? orderAmount, CouponChangeChannelV2 changeChannel, long useShopID, CardVoucherInfo cvi
            , CouponAffiliateV2 affiliate, VerificationRule vr, UserBatchCModel user)
        {
            #region 核销用户校验
            if (user == null || user.UserID <= 0)
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.UseUserStatusError, CodeMsg = APIClientCode.UseUserStatusError.GetDesc() };
            }
            #endregion

            #region 订单门槛金额
            //有传入订单门槛金额时，才会做相关校验
            if (orderAmount.HasValue && orderAmount > 0)
            {
                //目前只有代金券才有门槛金额
                if ((cvi.Type == CardVoucherType.Vouchers || cvi.Type == CardVoucherType.DiscountCoupon) && affiliate.Deductible.HasValue && orderAmount < affiliate.Deductible)
                {
                    return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.UseOrderAmountError, CodeMsg = APIClientCode.UseOrderAmountError.GetDesc() };
                }
            }
            #endregion

            #region 核销渠道限制
            if (!affiliate.IsAllApplyBusiness && !affiliate.ApplyChannelList.Contains(changeChannel))
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.UseChangeChannelError, CodeMsg = APIClientCode.UseChangeChannelError.GetDesc() };
            }
            #endregion

            #region 验证是否为商户核销，且当前传入的核销商户是否在可以核销的商户列表中
            if (affiliate.Verification == VerificationType.ShopVerification
                && (useShopID == 0 || vr == null || vr.JoinShopList == null || vr.JoinShopList.Where(x => x.ID == useShopID).ToList().Count == 0))
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.UseShopError, CodeMsg = APIClientCode.UseShopError.GetDesc() };
            }
            #endregion

            #region 券当前状态验证
            if (cvi.State == State.Deleted)
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.CouponDelete, CodeMsg = APIClientCode.CouponDelete.GetDesc() };
            }
            if (cvi.State == State.Freezed)
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.CouponFreezed, CodeMsg = APIClientCode.CouponFreezed.GetDesc() };
            }
            #endregion

            #region 验证券的领券状态
            if (cvi.ReceiveState != ReceiveState.Receive)
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.NotReceive, CodeMsg = APIClientCode.NotReceive.GetDesc() };
            }
            #endregion

            #region 验证券是否已经被核销过
            if (cvi.UseState == UseCouponState.Used)
            {
                var model = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, UseCoupon_Out>(cvi);
                model.UseShopID = cvi.OperatorShopID;
                model.UseShopName = cvi.OperatorShopName;
                model.CVRID = cvi.CardVoucherRuleID;
                model.CVRNo = affiliate.CouponCenterRuleNo;

                model.Code = APIClientCode.Used;
                model.CodeMsg = model.Code.GetDesc();
                return model;
            }
            #endregion

            #region 验证券是否已经过期
            if (cvi.UseState == UseCouponState.Expire)
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.Expire, CodeMsg = APIClientCode.Expire.GetDesc() };
            }
            #endregion

            #region 验证券的使用状态是否为正常
            if (cvi.UseState != UseCouponState.Normal)
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.UseStateException, CodeMsg = APIClientCode.UseStateException.GetDesc() };
            }
            #endregion

            #region 验证券是否在使用时间范围之内
            if ((affiliate.PartTimeList.Count > 0 && !affiliate.PartTimeList.Contains(CouponBusiness.GetDayOfWeek()))
                || (cvi.EnableTime > DateTime.Now) || (cvi.OverdueTime < DateTime.Now))
            {
                return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.NotWithinTheTimeOfUse, CodeMsg = APIClientCode.NotWithinTheTimeOfUse.GetDesc() };
            }
            #endregion

            #region 验证每日可用时段
            if (affiliate.DPTList != null && affiliate.DPTList.Count > 0)
            {
                var msg = string.Empty;
                if (CouponBusiness.VerifyPartTime(affiliate.DPTList, out msg))
                {
                    return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.NotWithinTheTimeOfUse, CodeMsg = APIClientCode.NotWithinTheTimeOfUse.GetDesc() + "，此券只能在" + msg + "时间范围内核销" };
                }
            }
            #endregion

            return new UseCoupon_Out() { VCode = cvi.VCode, Code = APIClientCode.Success, CodeMsg = APIClientCode.Success.GetDesc() };
        }
        #endregion

        #region 核销成功后续流程补全任务保存
        /// <summary>
        /// 核销成功后续流程补全任务保存
        /// </summary>
        /// <param name="cviList_success">核销成功成功的券信息</param>
        /// <param name="changeChannel">核销渠道</param>
        /// <param name="changePlatform">核销平台</param>
        /// <param name="changePeopleID">核销人ID</param>
        /// <param name="changePeople">核销人</param>
        /// <returns></returns>
        private async Task SavenUseFollowUp(List<CardVoucherInfo> cviList_success, CouponChangeChannelV2 changeChannel, CouponChangePlatformV2 changePlatform
            , long changePeopleID, string changePeople)
        {
            if (cviList_success == null || cviList_success.Count == 0) { return; }

            List<long> couponIDList = cviList_success.Select(x => x.ID).ToList();

            ChangeCouponFollowUpTask task = new ChangeCouponFollowUpTask()
            {
                ChangeChannel = changeChannel,
                ChangePlatform = changePlatform,
                ChangePeople = changePeople,
                ChangePeopleID = changePeopleID,
                CouponIDList = couponIDList,
                ChangeType = CouponChangeType.Use
            };

            await ccfutRepAsync.Add(task);
        }
        #endregion
    }
}
