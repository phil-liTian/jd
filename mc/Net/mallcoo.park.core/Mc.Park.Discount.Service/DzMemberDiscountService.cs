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
using Mc.Park.Discount.Service.Util;
using Mc.OPService.ContractModel;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 定制会员权益  支持假日区分
    /// </summary>
    [ParameterCheck]
    public class DzMemberDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightSetRepo dzMemberRightSetRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public DzMemberDiscountService(long mallID)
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

            if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
            if (rightsSet == null || rightsSet.MemberConfigSet == null || rightsSet.MemberConfigSet.CardSetList == null || rightsSet.MemberConfigSet.CardSetList?.Count == 0)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "未配置优惠规则";
                return result;
            }
   
            DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.UID == request.UID);
            if (memberRights != null)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }
            var cardType = await ValidateDate();
            var memberRightConfig = rightsSet.MemberConfigSet.CardSetList.Find(x => x.CardID == request.CardTypeID && x.CardType == cardType);
            if (memberRightConfig == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.FreeAmount == 0)
                || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.FreeTime == 0))
            {
                result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                return result;
            }
            memberRightConfig.FreeAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.FreeAmount;
            memberRightConfig.FreeTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.FreeTime;

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.IsIntellegent = rightsSet.MemberConfigSet.IsIntellegent;
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = Guid.NewGuid().ToString("N");
            m.RightsType = (int)memberRightConfig.RightType;
            m.Amount = (int)memberRightConfig.FreeAmount;
            m.Minutes = (int)memberRightConfig.FreeTime;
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

        private async Task<int> ValidateDate()
        {
            int result = 1;

            ValidateDateRange validateDateRange = new ValidateDateRange();

            bool isHoliday = await validateDateRange.IsHolidayByCommon();
            if (isHoliday)
            {
                result = 0;
            }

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
                    var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
                    if (rightsSet == null || rightsSet.MemberConfigSet == null || rightsSet.MemberConfigSet.CardSetList == null || rightsSet.MemberConfigSet.CardSetList?.Count == 0)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + ":定制权益配置为空";
                        return result;
                    }

                    DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.UID == request.UID);
                    if (memberRights != null)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = "该权益已被使用";//Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }

                    var cardType = await ValidateDate();
                    var memberRightModel = rightsSet.MemberConfigSet.CardSetList.Find(x => x.CardID == request.CardTypeID && x.CardType == cardType);

                    // 检查金额
                    if ((memberRightModel.RightType == Enum.MallAllowanceType.Cash && memberRightModel.FreeAmount != amount)
                       || (memberRightModel.RightType == Enum.MallAllowanceType.Time && memberRightModel.FreeTime != minutes))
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
                    await dzMemberRightUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);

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

