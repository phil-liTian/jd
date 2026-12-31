using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// IBC Mall 会员权益
    /// </summary>
    [ParameterCheck(false)]
    public class IBCMMemberDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightUseInfoRepo dzMemberRightsUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public IBCMMemberDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc())
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                result.Data.RightsList.Add(rm);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }

            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
            if (rightsSet == null || rightsSet.IBCMConfigSet == null || rightsSet.IBCMConfigSet.MemberRights?.Count == 0)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "未配置优惠规则";
                return result;
            }

            var memberRightConfig = rightsSet.IBCMConfigSet.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
            if (memberRightConfig == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            if ((memberRightConfig.RightType == 0 && memberRightConfig.MemberAmount == 0)
               )
            {
                result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                return result;
            }
            // 此优惠使用RightType为时长的时候表示全免情况
            memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? request.NeedPayAmount : memberRightConfig.MemberAmount;

            DZMemberRightUseInfo memberRights = null;

            // 不限制全免次数，只限制输入金额抵扣次数
            if (memberRightConfig.RightType == Enum.MallAllowanceType.Cash)
            {
                DZMemberRightUseInfo memberRightsC = await dzMemberRightsUseInfoRepo.GetAsync(x => x.MallID == request.MallID && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date)
         && x.UID == request.UID);
                if (memberRightsC != null && memberRightsC.Status == Park.Enum.Status.Freezed)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
                memberRights = memberRightsC;
            }
            else if (memberRightConfig.RightType == Enum.MallAllowanceType.Time)
            {
                memberRights = await dzMemberRightsUseInfoRepo.GetAsync(x => x.MallID == request.MallID && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date)
          && x.UID == request.UID && x.Status == Park.Enum.Status.Normal);
            }

            if (memberRights == null)
            {
                memberRights = new DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, "", "", "");
                memberRights.Right.CardTypeID = request.CardTypeID;
                memberRights.Right.MemberAmount = (int)memberRightConfig.MemberAmount;
                memberRights.Right.MemberTime = 0;
                memberRights.Right.RightType = memberRightConfig.RightType;
                memberRights.RightsID = Guid.NewGuid().ToString("N");
                await dzMemberRightsUseInfoRepo.InsertAsync(memberRights, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                if(memberRightConfig.RightType == Enum.MallAllowanceType.Time && request.NeedPayAmount != memberRights.Right.MemberAmount)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "应付金额有变更，请刷新后重试";

                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRights.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                    return result;
                }
                if (memberRights.Right.GetKey() != memberRightConfig.GetKey())
                {
                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRights.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                }
            }

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.IsIntellegent = rightsSet.IBCMConfigSet.IsIntellegent;
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = memberRights.ID;
            m.RightsType = 0;
            m.Amount = (int)memberRightConfig.MemberAmount;
            m.Minutes = 0;
            if (memberRightConfig.RightType == 0)
            {
                m.RightsName = $"{request.CardTitle}会员停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
            }
            else if ((int)memberRightConfig.RightType == 1)
            {
                m.RightsName = $"{request.CardTitle}会员停车享受免停车费，本次优惠{(request.NeedPayAmount / (double)100.0).ToString("0.##")}元";
            }
            result.Data.RightsList.Add(m);

            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (rightsSet == null || rightsSet.IBCMConfigSet == null || rightsSet.IBCMConfigSet.MemberRights?.Count == 0)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":定制权益配置为空";
                        return result;
                    }
                    DZMemberRightUseInfo memberRights = await dzMemberRightsUseInfoRepo.GetAsync(x => x.ID == rightID && x.UID == order.UID);
                    if(memberRights == null)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":权益记录为空";
                        return result;
                    }
                    if (memberRights != null && memberRights.Status == Park.Enum.Status.Freezed)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }
                    var ibcmConfigSet = rightsSet.IBCMConfigSet.MemberRights.FirstOrDefault(x => x.CardTypeID == memberRights.Right.CardTypeID);
                    if (ibcmConfigSet.RightType == Enum.MallAllowanceType.Cash && ibcmConfigSet.MemberAmount != amount
                        || ibcmConfigSet.RightType == Enum.MallAllowanceType.Time && memberRights.Right.MemberAmount != amount)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":优惠金额有变更";
                        return result;
                    }

                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRights.ID, x => x
                        .Set(u => u.Status, Park.Enum.Status.Freezed)
                        .Set(u => u.UpdateTime, DateTime.Now));

                    result.Data = new DeductRightsModel();
                    result.Data.RightsID = rightID;
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await dzMemberRightsUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightModel.RightsID, x => x
                        .Set(u => u.Status, Park.Enum.Status.Normal)
                        .Set(u => u.UpdateTime, DateTime.Now));
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
    }
}


