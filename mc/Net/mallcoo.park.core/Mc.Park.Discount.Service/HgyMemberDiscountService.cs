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
using Mc.OPService.ContractModel;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 花果园 会员权益
    /// </summary>
    [ParameterCheck]
    public class HgyMemberDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightSetRepo dzMemberRightSetRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();
        DZMemberRightUseInfoRepo dzMemberRightsUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public HgyMemberDiscountService(long mallID)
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
            //result.Data.Checked = true;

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
            if (rightsSet == null || rightsSet.HgyConfigSet == null || rightsSet.HgyConfigSet.MemberRights?.Count == 0)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "未配置优惠规则";
                return result;
            }
            var now = DateTime.Now;
            //测试代码
            if (DateTime.Now.ToString("yyyyMMdd") == "20200610")
            {
                if(!string.IsNullOrEmpty(request.ExtendFields))
                {
                    var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                    if(!string.IsNullOrEmpty((string)extend["now"]))
                        DateTime.TryParse((string)extend["now"], out now);
                }
            }
            DateTime? startTime = null;
            DateTime? endTime = null;
            if(rightsSet.HgyConfigSet.ByDay == 0)
            {
                startTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveStartTime);
                endTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime);
            }
            else if (rightsSet.HgyConfigSet.ByDay == 1)
            {
                if(now>= DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime))
                {
                    startTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveStartTime);
                    endTime = DateTime.Parse(now.AddDays(1).ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime);
                }
                else
                {
                    startTime = DateTime.Parse(now.AddDays(-1).ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveStartTime);
                    endTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime);
                }
            }
            if (!(now >= startTime && now < endTime))
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc() + ":不在可使用时段范围内";
                return result;
            }
            DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.UID == request.UID);
            if (memberRights != null)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }
            var memberRightConfig = rightsSet.HgyConfigSet.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
            if (memberRightConfig == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.MemberAmount == 0)
                || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.MemberTime == 0))
            {
                result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                return result;
            }
            memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
            memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.IsIntellegent = rightsSet.MemberIsIntellegent;
            result.Data.IsZeroLimit = rightsSet.MemberZeroLimit;
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = Guid.NewGuid().ToString("N");
            m.RightsType = (int)memberRightConfig.RightType;
            m.Amount = (int)memberRightConfig.MemberAmount;
            m.Minutes = (int)memberRightConfig.MemberTime;
            if (m.RightsType == 0)
            {
                m.RightsName = $"{request.CardTitle}会员停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
            }
            else if (m.RightsType == 1)
            {
                m.RightsName = $"{request.CardTitle}会员停车享受{Revert(m.Minutes)}优惠";
            }
            result.Data.RightsList.Add(m);

            //result.Data.Status = false;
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
                    if (rightsSet == null || rightsSet.HgyConfigSet == null || rightsSet.HgyConfigSet.MemberRights?.Count == 0)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":定制权益配置为空";
                        return result;
                    }
                    var now = DateTime.Now;
                    DateTime? startTime = null;
                    DateTime? endTime = null;
                    if (rightsSet.HgyConfigSet.ByDay == 0)
                    {
                        startTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveStartTime);
                        endTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime);
                    }
                    else if (rightsSet.HgyConfigSet.ByDay == 1)
                    {
                        if (now >= DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime))
                        {
                            startTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveStartTime);
                            endTime = DateTime.Parse(now.AddDays(1).ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime);
                        }
                        else
                        {
                            startTime = DateTime.Parse(now.AddDays(-1).ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveStartTime);
                            endTime = DateTime.Parse(now.ToShortDateString() + " " + rightsSet.HgyConfigSet.EffectiveEndTime);
                        }
                    }
                    if (!(now >= startTime && now < endTime))
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":不在可使用时段范围内";
                        return result;
                    }
                    DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.UID == request.UID);
                    if (memberRights != null)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }

                    var memberRightConfig = rightsSet.HgyConfigSet.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
                    if (memberRightConfig == null)
                    {
                        result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                        return result;
                    }
                    // 检查金额
                    if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.MemberAmount != amount)
                       || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.MemberTime != minutes))
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    var memberRight = new DZMemberRightUseInfo(order.MallID, order.UID, order.MemberInfo.Mobile, "", "", "");
                    memberRight.Right.CardTypeID = request.CardTypeID;
                    memberRight.Right.MemberAmount = amount;
                    memberRight.Right.MemberTime = minutes;
                    //memberRight.Status = Park.Enum.Status.Freezed;//回滚直接删除
                    memberRight.RightsID = rightID;
                    await dzMemberRightsUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);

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
                    //await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.RightsID == request.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    await dzMemberRightUseInfoRepo.DeleteOneAsync(x => x.MallID == request.MallID && x.RightsID == request.RightsID);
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

